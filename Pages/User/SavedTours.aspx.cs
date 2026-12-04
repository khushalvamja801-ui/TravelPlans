using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using TravelPlans.Data;

namespace TravelPlans.Pages.User
{
    public partial class SavedTours : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int userId = GetCurrentUserId();

            if (!IsPostBack)
            {
                // Check if tour should be added from query param
                if (!string.IsNullOrEmpty(Request.QueryString["add"]))
                {
                    int addPackageId;
                    if (int.TryParse(Request.QueryString["add"], out addPackageId))
                    {
                        AddTourToWishlist(userId, addPackageId);
                    }
                }

                LoadUserData(userId);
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

        private void AddTourToWishlist(int userId, int packageId)
        {
            try
            {
                // Check if already in wishlist
                DataRow existing = DbHelper.GetDataRow(
                    "SELECT SavedId FROM SavedTours WHERE UserId = @UserId AND PackageId = @PackageId",
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@PackageId", packageId));

                if (existing == null)
                {
                    DbHelper.ExecuteNonQuery(
                        "INSERT INTO SavedTours (UserId, PackageId, SavedAt) VALUES (@UserId, @PackageId, GETUTCDATE())",
                        new SqlParameter("@UserId", userId),
                        new SqlParameter("@PackageId", packageId));

                    ShowMessage("Tour added to your saved wishlist!", true);
                }
                else
                {
                    ShowMessage("This tour is already in your wishlist.", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error adding to wishlist: " + ex.Message, false);
            }
        }

        private void LoadSavedTours(int userId)
        {
            try
            {
                string sql = @"
                    SELECT s.SavedId, s.PackageId, s.SavedAt,
                           p.Title, p.BasePrice, p.DiscountPercent, p.DurationDays, p.DurationNights, p.HeroImagePath,
                           d.Name AS DestinationName, d.Country
                    FROM SavedTours s
                    INNER JOIN TourPackages p ON s.PackageId = p.PackageId
                    INNER JOIN Destinations d ON p.DestinationId = d.DestinationId
                    WHERE s.UserId = @UserId
                    ORDER BY s.SavedAt DESC";

                DataTable dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@UserId", userId));
                rptSavedTours.DataSource = dt;
                rptSavedTours.DataBind();
                litSavedCount.Text = dt.Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading saved tours: " + ex.Message, false);
            }
        }

        protected void rptSavedTours_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "RemoveSaved")
            {
                int savedId = Convert.ToInt32(e.CommandArgument);
                int userId = GetCurrentUserId();

                try
                {
                    DbHelper.ExecuteNonQuery(
                        "DELETE FROM SavedTours WHERE SavedId = @Id AND UserId = @UserId",
                        new SqlParameter("@Id", savedId),
                        new SqlParameter("@UserId", userId));

                    ShowMessage("Tour removed from your saved list.", true);
                    LoadSavedTours(userId);
                }
                catch (Exception ex)
                {
                    ShowMessage("Error removing tour: " + ex.Message, false);
                }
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
