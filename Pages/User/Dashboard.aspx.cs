using System;
using System.Data;
using System.Data.SqlClient;
using TravelPlans.Data;

namespace TravelPlans.Pages.User
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int userId = GetCurrentUserId();
                LoadUserData(userId);
                LoadStats(userId);
                LoadUpcomingTrips(userId);
                LoadSavedTours(userId);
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

            // Default demo user Khushal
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
                    litWelcomeName.Text = System.Web.HttpUtility.HtmlEncode(row["FirstName"].ToString());
                }
            }
            catch
            {
                // Fallback
            }
        }

        private void LoadStats(int userId)
        {
            try
            {
                // Trips & spent
                string sql = @"
                    SELECT 
                        COUNT(*) AS TotalTrips,
                        ISNULL(SUM(CASE WHEN Status != 'Cancelled' THEN TotalAmount ELSE 0 END), 0) AS TotalSpent,
                        ISNULL(SUM(CASE WHEN TravelDate >= CAST(GETUTCDATE() AS DATE) AND Status != 'Cancelled' THEN 1 ELSE 0 END), 0) AS Upcoming
                    FROM Bookings
                    WHERE UserId = @UserId";

                DataRow row = DbHelper.GetDataRow(sql, new SqlParameter("@UserId", userId));
                if (row != null)
                {
                    litUserTrips.Text = row["TotalTrips"].ToString();
                    decimal spent = Convert.ToDecimal(row["TotalSpent"]);
                    if (spent >= 100000)
                    {
                        litUserSpent.Text = "₹" + (spent / 100000m).ToString("0.1") + "L";
                    }
                    else
                    {
                        litUserSpent.Text = "₹" + spent.ToString("N0");
                    }
                    litUserUpcoming.Text = row["Upcoming"].ToString();
                }

                // Saved count
                object savedCount = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM SavedTours WHERE UserId = @UserId",
                    new SqlParameter("@UserId", userId));

                litUserSaved.Text = savedCount != null ? savedCount.ToString() : "0";
            }
            catch
            {
                litUserTrips.Text = "0";
                litUserSpent.Text = "₹0";
                litUserSaved.Text = "0";
                litUserUpcoming.Text = "0";
            }
        }

        private void LoadUpcomingTrips(int userId)
        {
            try
            {
                string sql = @"
                    SELECT TOP 3 b.BookingId, b.BookingRef, b.TravelDate, b.TotalAmount, b.Status,
                           (b.NumAdults + b.NumChildren) AS Pax,
                           p.Title, p.HeroImagePath
                    FROM Bookings b
                    INNER JOIN TourPackages p ON b.PackageId = p.PackageId
                    WHERE b.UserId = @UserId
                    ORDER BY b.TravelDate DESC";

                DataTable dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@UserId", userId));
                rptUpcomingTrips.DataSource = dt;
                rptUpcomingTrips.DataBind();
            }
            catch
            {
                // Fallback
            }
        }

        private void LoadSavedTours(int userId)
        {
            try
            {
                string sql = @"
                    SELECT TOP 3 p.PackageId, p.Title, p.BasePrice, p.HeroImagePath
                    FROM SavedTours s
                    INNER JOIN TourPackages p ON s.PackageId = p.PackageId
                    WHERE s.UserId = @UserId
                    ORDER BY s.SavedAt DESC";

                DataTable dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@UserId", userId));
                rptSavedPreview.DataSource = dt;
                rptSavedPreview.DataBind();
            }
            catch
            {
                // Fallback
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
    }
}
