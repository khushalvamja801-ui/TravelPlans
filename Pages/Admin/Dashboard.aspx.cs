using System;
using System.Data;
using TravelPlans.Data;

namespace TravelPlans.Pages.Admin
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                litCurrentDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
                LoadDashboardStats();
                LoadRecentBookings();
            }
        }

        private void LoadDashboardStats()
        {
            try
            {
                // Revenue & Confirmed
                DataTable dtRev = DbHelper.ExecuteQuery(@"
                    SELECT 
                        ISNULL(SUM(CASE WHEN Status != 'Cancelled' THEN TotalAmount ELSE 0 END), 0) AS Revenue,
                        ISNULL(SUM(CASE WHEN Status = 'Confirmed' THEN 1 ELSE 0 END), 0) AS Confirmed
                    FROM Bookings");

                if (dtRev.Rows.Count > 0)
                {
                    decimal rev = Convert.ToDecimal(dtRev.Rows[0]["Revenue"]);
                    if (rev >= 100000)
                    {
                        litRevenue.Text = "₹" + (rev / 100000m).ToString("0.1") + "L";
                    }
                    else
                    {
                        litRevenue.Text = "₹" + rev.ToString("N0");
                    }
                    litConfirmed.Text = dtRev.Rows[0]["Confirmed"].ToString();
                }

                // Packages count
                object pkgCount = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM TourPackages WHERE IsActive = 1");
                litPackages.Text = pkgCount != null ? pkgCount.ToString() : "0";

                // Users count
                object userCount = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Users");
                litUsers.Text = userCount != null ? userCount.ToString() : "0";
            }
            catch
            {
                litRevenue.Text = "₹0";
                litConfirmed.Text = "0";
                litPackages.Text = "0";
                litUsers.Text = "0";
            }
        }

        private void LoadRecentBookings()
        {
            try
            {
                string sql = @"
                    SELECT TOP 5 b.BookingId, b.BookingRef, b.TravelDate, b.TotalAmount, b.Status,
                           u.FirstName + ' ' + u.LastName AS GuestName, p.Title AS TourTitle
                    FROM Bookings b
                    INNER JOIN Users u ON b.UserId = u.UserId
                    INNER JOIN TourPackages p ON b.PackageId = p.PackageId
                    ORDER BY b.BookingId DESC";

                DataTable dt = DbHelper.ExecuteQuery(sql);
                rptRecentBookings.DataSource = dt;
                rptRecentBookings.DataBind();
            }
            catch
            {
                // Ignore load error
            }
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
    }
}
