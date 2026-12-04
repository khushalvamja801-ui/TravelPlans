using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using TravelPlans.Data;

namespace TravelPlans.Pages.User
{
    public partial class MyBookings : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int userId = GetCurrentUserId();
                LoadUserData(userId);
                LoadUserBookings(userId);
            }
        }

        private int GetCurrentUserId()
        {
            if (Session["UserId"] != null)
                return Convert.ToInt32(Session["UserId"]);

            if (Session["UserEmail"] != null)
            {
                DataRow r = DbHelper.GetDataRow("SELECT UserId FROM Users WHERE Email = @Email",
                    new SqlParameter("@Email", Session["UserEmail"].ToString()));
                if (r != null) return Convert.ToInt32(r["UserId"]);
            }

            DataRow defaultUser = DbHelper.GetDataRow("SELECT TOP 1 UserId FROM Users WHERE Email = 'vamja801@gmail.com'");
            return defaultUser != null ? Convert.ToInt32(defaultUser["UserId"]) : 1;
        }

        private void LoadUserData(int userId)
        {
            try
            {
                DataRow row = DbHelper.GetDataRow("SELECT * FROM Users WHERE UserId = @Id", new SqlParameter("@Id", userId));
                if (row != null)
                {
                    string fullName = row["FirstName"].ToString() + " " + row["LastName"].ToString();
                    litSidebarName.Text = System.Web.HttpUtility.HtmlEncode(fullName);
                    litSidebarEmail.Text = System.Web.HttpUtility.HtmlEncode(row["Email"].ToString());
                }
            }
            catch
            {
                // Fallback
            }
        }

        private void LoadUserBookings(int userId)
        {
            try
            {
                string sql = @"
                    SELECT b.BookingId, b.BookingRef, b.TravelDate, b.ReturnDate, b.TotalAmount, b.Status,
                           (b.NumAdults + b.NumChildren) AS Pax,
                           p.PackageId, p.Title, p.HeroImagePath, d.Name AS DestinationName
                    FROM Bookings b
                    INNER JOIN TourPackages p ON b.PackageId = p.PackageId
                    INNER JOIN Destinations d ON p.DestinationId = d.DestinationId
                    WHERE b.UserId = @UserId
                    ORDER BY b.BookingId DESC";

                DataTable dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@UserId", userId));
                rptUserBookings.DataSource = dt;
                rptUserBookings.DataBind();
                litBookingCount.Text = dt.Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading bookings: " + ex.Message, false);
            }
        }

        protected void rptUserBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "CancelBooking")
            {
                int bookingId = Convert.ToInt32(e.CommandArgument);
                int userId = GetCurrentUserId();

                try
                {
                    string sql = @"
                        UPDATE Bookings 
                        SET Status = 'Cancelled', UpdatedAt = GETUTCDATE()
                        WHERE BookingId = @Id AND UserId = @UserId";

                    int affected = DbHelper.ExecuteNonQuery(sql,
                        new SqlParameter("@Id", bookingId),
                        new SqlParameter("@UserId", userId));

                    if (affected > 0)
                    {
                        ShowMessage("Booking has been successfully cancelled.", true);
                    }
                    else
                    {
                        ShowMessage("Booking could not be cancelled.", false);
                    }

                    LoadUserBookings(userId);
                }
                catch (Exception ex)
                {
                    ShowMessage("Cancellation error: " + ex.Message, false);
                }
            }
        }

        protected string GetStatusBadge(string status)
        {
            switch (status.ToLower())
            {
                case "confirmed": return "✓ Confirmed";
                case "pending": return "⏳ Pending";
                case "completed": return "✓ Completed";
                case "cancelled": return "✕ Cancelled";
                default: return status;
            }
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            phMessage.Visible = true;
            litMessage.Text = (isSuccess ? "✓ " : "✕ ") + System.Web.HttpUtility.HtmlEncode(message);
            pnlAlert.Attributes["class"] = isSuccess ? "alert alert-success" : "alert alert-error";
        }
    }
}
