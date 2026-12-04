using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using TravelPlans.Data;

namespace TravelPlans.Pages.Admin
{
    public partial class Bookings : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDropdowns();
                LoadSummaryStats();
                LoadBookings();
            }
        }

        private void BindDropdowns()
        {
            // Users
            DataTable dtUsers = DbHelper.ExecuteQuery("SELECT UserId, FirstName + ' ' + LastName + ' (' + Email + ')' AS FullName FROM Users ORDER BY FirstName");
            ddlAddUser.DataSource = dtUsers;
            ddlAddUser.DataTextField = "FullName";
            ddlAddUser.DataValueField = "UserId";
            ddlAddUser.DataBind();

            // Packages
            DataTable dtPackages = DbHelper.ExecuteQuery("SELECT PackageId, Title + ' (₹' + CAST(CAST(BasePrice AS INT) AS NVARCHAR(20)) + ')' AS TitlePrice FROM TourPackages WHERE IsActive = 1 ORDER BY Title");
            ddlAddPackage.DataSource = dtPackages;
            ddlAddPackage.DataTextField = "TitlePrice";
            ddlAddPackage.DataValueField = "PackageId";
            ddlAddPackage.DataBind();

            // Default dates
            txtAddTravelDate.Text = DateTime.Today.AddDays(14).ToString("yyyy-MM-dd");
            txtAddReturnDate.Text = DateTime.Today.AddDays(20).ToString("yyyy-MM-dd");
        }

        private void LoadSummaryStats()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteQuery(@"
                    SELECT 
                        ISNULL(SUM(CASE WHEN Status = 'Confirmed' THEN 1 ELSE 0 END), 0) AS Confirmed,
                        ISNULL(SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END), 0) AS Pending,
                        ISNULL(SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END), 0) AS Completed,
                        ISNULL(SUM(CASE WHEN Status = 'Cancelled' THEN 1 ELSE 0 END), 0) AS Cancelled
                    FROM Bookings");

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    litConfirmedCount.Text = r["Confirmed"].ToString();
                    litPendingCount.Text = r["Pending"].ToString();
                    litCompletedCount.Text = r["Completed"].ToString();
                    litCancelledCount.Text = r["Cancelled"].ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error calculating booking summary: " + ex.Message, false);
            }
        }

        private void LoadBookings()
        {
            try
            {
                string statusFilter = ddlStatusFilter.SelectedValue;
                string sql = @"
                    SELECT b.BookingId, b.BookingRef, b.TravelDate, b.ReturnDate,
                           (b.NumAdults + b.NumChildren) AS Pax, b.TotalAmount, b.Status,
                           u.FirstName + ' ' + u.LastName AS GuestName, u.Email,
                           p.Title AS TourTitle
                    FROM Bookings b
                    INNER JOIN Users u ON b.UserId = u.UserId
                    INNER JOIN TourPackages p ON b.PackageId = p.PackageId
                    WHERE (@Status = '' OR b.Status = @Status)
                    ORDER BY b.BookingId DESC";

                DataTable dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@Status", statusFilter));
                rptBookings.DataSource = dt;
                rptBookings.DataBind();
                litTotalBookings.Text = dt.Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading bookings: " + ex.Message, false);
            }
        }

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBookings();
        }

        protected string GetStatusBadgeText(string status)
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

        protected void rptBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int bookingId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditBooking")
            {
                LoadBookingForEdit(bookingId);
            }
            else if (e.CommandName == "DeleteBooking")
            {
                DeleteBooking(bookingId);
            }
        }

        private void LoadBookingForEdit(int bookingId)
        {
            try
            {
                string sql = @"
                    SELECT b.BookingId, b.BookingRef, b.Status, b.TravelDate,
                           u.FirstName + ' ' + u.LastName AS GuestName, p.Title AS TourTitle
                    FROM Bookings b
                    INNER JOIN Users u ON b.UserId = u.UserId
                    INNER JOIN TourPackages p ON b.PackageId = p.PackageId
                    WHERE b.BookingId = @Id";

                DataRow row = DbHelper.GetDataRow(sql, new SqlParameter("@Id", bookingId));
                if (row != null)
                {
                    hfEditBookingId.Value = bookingId.ToString();
                    lblEditRef.Text = "#" + row["BookingRef"].ToString();
                    litEditGuestAndTour.Text = row["GuestName"].ToString() + " — " + row["TourTitle"].ToString();
                    ddlEditStatus.SelectedValue = row["Status"].ToString();
                    if (row["TravelDate"] != DBNull.Value)
                    {
                        txtEditTravelDate.Text = Convert.ToDateTime(row["TravelDate"]).ToString("yyyy-MM-dd");
                    }

                    ScriptManager.RegisterStartupScript(this, GetType(), "OpenEditBkModal",
                        "document.getElementById('editBookingModal').classList.add('open');", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error retrieving booking: " + ex.Message, false);
            }
        }

        protected void btnUpdateBooking_Click(object sender, EventArgs e)
        {
            try
            {
                int bookingId = Convert.ToInt32(hfEditBookingId.Value);
                string newStatus = ddlEditStatus.SelectedValue;
                DateTime travelDate;
                bool hasDate = DateTime.TryParse(txtEditTravelDate.Text, out travelDate);

                string sql = @"
                    UPDATE Bookings 
                    SET Status = @Status,
                        TravelDate = CASE WHEN @HasDate = 1 THEN @TravelDate ELSE TravelDate END,
                        UpdatedAt = GETUTCDATE()
                    WHERE BookingId = @Id";

                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@Id", bookingId),
                    new SqlParameter("@Status", newStatus),
                    new SqlParameter("@HasDate", hasDate ? 1 : 0),
                    new SqlParameter("@TravelDate", hasDate ? (object)travelDate : DBNull.Value)
                );

                ShowMessage("Booking #" + lblEditRef.Text + " status updated to " + newStatus + "!", true);
                LoadSummaryStats();
                LoadBookings();
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating booking: " + ex.Message, false);
            }
        }

        protected void btnSaveBooking_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int userId = Convert.ToInt32(ddlAddUser.SelectedValue);
                int packageId = Convert.ToInt32(ddlAddPackage.SelectedValue);
                DateTime travelDate = DateTime.Parse(txtAddTravelDate.Text);
                DateTime returnDate = DateTime.Parse(txtAddReturnDate.Text);
                int roomTypeId = Convert.ToInt32(ddlAddRoomType.SelectedValue);
                int adults = Convert.ToInt32(txtAddAdults.Text.Trim());
                int children = 0;
                int.TryParse(txtAddChildren.Text.Trim(), out children);
                string status = ddlAddStatus.SelectedValue;
                string specialRequests = txtAddSpecialRequests.Text.Trim();

                if (returnDate <= travelDate)
                {
                    ShowMessage("Return date must be after travel date.", false);
                    return;
                }

                // Get package price & room addon
                DataRow pkgRow = DbHelper.GetDataRow("SELECT BasePrice FROM TourPackages WHERE PackageId = @Id", new SqlParameter("@Id", packageId));
                decimal basePrice = pkgRow != null ? Convert.ToDecimal(pkgRow["BasePrice"]) : 50000m;

                DataRow roomRow = DbHelper.GetDataRow("SELECT PriceAddon FROM RoomTypes WHERE RoomTypeId = @Id", new SqlParameter("@Id", roomTypeId));
                decimal roomAddon = roomRow != null ? Convert.ToDecimal(roomRow["PriceAddon"]) : 0m;

                int pax = Math.Max(1, adults + children);
                decimal baseAmount = (basePrice * pax) + roomAddon;
                decimal gstAmount = Math.Round(baseAmount * 0.05m, 2);
                decimal totalAmount = baseAmount + gstAmount;

                string bookingRef = "BK" + DateTime.Now.ToString("yyMMdd") + new Random().Next(100, 999);

                string sql = @"
                    INSERT INTO Bookings (BookingRef, UserId, PackageId, RoomTypeId, TravelDate, ReturnDate, NumAdults, NumChildren, BaseAmount, GSTAmount, TotalAmount, Status, SpecialRequests, CreatedAt, UpdatedAt)
                    VALUES (@Ref, @UserId, @PkgId, @RoomId, @TravelDate, @ReturnDate, @Adults, @Children, @BaseAmount, @GSTAmount, @TotalAmount, @Status, @Requests, GETUTCDATE(), GETUTCDATE());
                    SELECT SCOPE_IDENTITY();";

                object newId = DbHelper.ExecuteScalar(sql,
                    new SqlParameter("@Ref", bookingRef),
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@PkgId", packageId),
                    new SqlParameter("@RoomId", roomTypeId),
                    new SqlParameter("@TravelDate", travelDate),
                    new SqlParameter("@ReturnDate", returnDate),
                    new SqlParameter("@Adults", adults),
                    new SqlParameter("@Children", children),
                    new SqlParameter("@BaseAmount", baseAmount),
                    new SqlParameter("@GSTAmount", gstAmount),
                    new SqlParameter("@TotalAmount", totalAmount),
                    new SqlParameter("@Status", status),
                    new SqlParameter("@Requests", string.IsNullOrEmpty(specialRequests) ? (object)DBNull.Value : specialRequests)
                );

                ShowMessage("Booking #" + bookingRef + " created successfully!", true);
                LoadSummaryStats();
                LoadBookings();
            }
            catch (Exception ex)
            {
                ShowMessage("Error creating booking: " + ex.Message, false);
            }
        }

        private void DeleteBooking(int bookingId)
        {
            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM BookingGuests WHERE BookingId = @Id", new SqlParameter("@Id", bookingId));
                DbHelper.ExecuteNonQuery("DELETE FROM Payments WHERE BookingId = @Id", new SqlParameter("@Id", bookingId));
                DbHelper.ExecuteNonQuery("DELETE FROM Bookings WHERE BookingId = @Id", new SqlParameter("@Id", bookingId));

                ShowMessage("Booking deleted successfully!", true);
                LoadSummaryStats();
                LoadBookings();
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting booking: " + ex.Message, false);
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
