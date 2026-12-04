using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using TravelPlans.Data;

namespace TravelPlans.Pages.Admin
{
    public partial class Packages : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDropdowns();
                LoadPackages();
            }
        }

        private void BindDropdowns()
        {
            // Destinations
            DataTable dtDest = DbHelper.ExecuteQuery("SELECT DestinationId, Name FROM Destinations ORDER BY Name");
            ddlAddDestination.DataSource = dtDest;
            ddlAddDestination.DataTextField = "Name";
            ddlAddDestination.DataValueField = "DestinationId";
            ddlAddDestination.DataBind();

            ddlEditDestination.DataSource = dtDest;
            ddlEditDestination.DataTextField = "Name";
            ddlEditDestination.DataValueField = "DestinationId";
            ddlEditDestination.DataBind();

            // Categories
            DataTable dtCat = DbHelper.ExecuteQuery("SELECT CategoryId, Name FROM TourCategories ORDER BY Name");
            ddlAddCategory.DataSource = dtCat;
            ddlAddCategory.DataTextField = "Name";
            ddlAddCategory.DataValueField = "CategoryId";
            ddlAddCategory.DataBind();

            ddlEditCategory.DataSource = dtCat;
            ddlEditCategory.DataTextField = "Name";
            ddlEditCategory.DataValueField = "CategoryId";
            ddlEditCategory.DataBind();
        }

        private void LoadPackages()
        {
            try
            {
                string sql = @"
                    SELECT p.PackageId, p.Title, p.DurationDays, p.DurationNights, p.BasePrice, 
                           p.DiscountPercent, p.BadgeLabel, p.HeroImagePath,
                           d.Name AS DestinationName, c.Name AS CategoryName
                    FROM TourPackages p
                    INNER JOIN Destinations d ON p.DestinationId = d.DestinationId
                    INNER JOIN TourCategories c ON p.CategoryId = c.CategoryId
                    ORDER BY p.PackageId DESC";

                DataTable dt = DbHelper.ExecuteQuery(sql);
                rptPackages.DataSource = dt;
                rptPackages.DataBind();
                litPackageCount.Text = dt.Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading packages: " + ex.Message, false);
            }
        }

        protected string GetCategoryBadgeClass(string category, string badgeLabel)
        {
            if (!string.IsNullOrEmpty(badgeLabel))
            {
                string bl = badgeLabel.ToLower();
                if (bl.Contains("bestseller")) return "badge-bestseller";
                if (bl.Contains("luxury")) return "badge-luxury";
                if (bl.Contains("featured")) return "badge-featured";
                if (bl.Contains("hot") || bl.Contains("deal")) return "badge-hot";
                if (bl.Contains("top")) return "badge-top-rated";
                if (bl.Contains("popular") || bl.Contains("trending")) return "badge-trending";
            }

            switch (category.ToLower())
            {
                case "beach": return "badge-bestseller";
                case "city": return "badge-featured";
                case "adventure": return "badge-trending";
                case "honeymoon": return "badge-luxury";
                case "culture": return "badge-featured";
                case "luxury": return "badge-hot";
                default: return "badge-featured";
            }
        }

        protected void rptPackages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int packageId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditPackage")
            {
                LoadPackageForEdit(packageId);
            }
            else if (e.CommandName == "DeletePackage")
            {
                DeletePackage(packageId);
            }
        }

        private void LoadPackageForEdit(int packageId)
        {
            try
            {
                string sql = "SELECT * FROM TourPackages WHERE PackageId = @Id";
                DataRow row = DbHelper.GetDataRow(sql, new SqlParameter("@Id", packageId));
                if (row != null)
                {
                    hfEditPackageId.Value = packageId.ToString();
                    txtEditTitle.Text = row["Title"].ToString();
                    ddlEditDestination.SelectedValue = row["DestinationId"].ToString();
                    ddlEditCategory.SelectedValue = row["CategoryId"].ToString();
                    txtEditDays.Text = row["DurationDays"].ToString();
                    txtEditNights.Text = row["DurationNights"].ToString();
                    txtEditPrice.Text = Convert.ToDecimal(row["BasePrice"]).ToString("0");
                    txtEditDiscount.Text = Convert.ToDecimal(row["DiscountPercent"]).ToString("0");
                    txtEditBadge.Text = row["BadgeLabel"] != DBNull.Value ? row["BadgeLabel"].ToString() : "";

                    ScriptManager.RegisterStartupScript(this, GetType(), "OpenEditModal",
                        "document.getElementById('editPackageModal').classList.add('open');", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error retrieving package: " + ex.Message, false);
            }
        }

        protected void btnSavePackage_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                string title = txtAddTitle.Text.Trim();
                int destId = Convert.ToInt32(ddlAddDestination.SelectedValue);
                int catId = Convert.ToInt32(ddlAddCategory.SelectedValue);
                int days = Convert.ToInt32(txtAddDays.Text.Trim());
                int nights = Convert.ToInt32(txtAddNights.Text.Trim());
                decimal price = Convert.ToDecimal(txtAddPrice.Text.Trim());
                decimal discount = 0;
                decimal.TryParse(txtAddDiscount.Text.Trim(), out discount);
                string badge = txtAddBadge.Text.Trim();
                string heroImage = ddlAddHeroImage.SelectedValue;
                string shortDesc = txtAddShortDesc.Text.Trim();

                string sql = @"
                    INSERT INTO TourPackages (DestinationId, CategoryId, Title, ShortDesc, DurationDays, DurationNights, BasePrice, DiscountPercent, BadgeLabel, HeroImagePath, IsActive, CreatedAt, UpdatedAt)
                    VALUES (@DestId, @CatId, @Title, @ShortDesc, @Days, @Nights, @Price, @Discount, @Badge, @HeroImage, 1, GETUTCDATE(), GETUTCDATE())";

                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@DestId", destId),
                    new SqlParameter("@CatId", catId),
                    new SqlParameter("@Title", title),
                    new SqlParameter("@ShortDesc", string.IsNullOrEmpty(shortDesc) ? (object)DBNull.Value : shortDesc),
                    new SqlParameter("@Days", days),
                    new SqlParameter("@Nights", nights),
                    new SqlParameter("@Price", price),
                    new SqlParameter("@Discount", discount),
                    new SqlParameter("@Badge", string.IsNullOrEmpty(badge) ? (object)DBNull.Value : badge),
                    new SqlParameter("@HeroImage", heroImage)
                );

                ShowMessage("Package \"" + title + "\" added successfully!", true);
                ClearAddForm();
                LoadPackages();
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving package: " + ex.Message, false);
            }
        }

        protected void btnUpdatePackage_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int packageId = Convert.ToInt32(hfEditPackageId.Value);
                string title = txtEditTitle.Text.Trim();
                int destId = Convert.ToInt32(ddlEditDestination.SelectedValue);
                int catId = Convert.ToInt32(ddlEditCategory.SelectedValue);
                int days = Convert.ToInt32(txtEditDays.Text.Trim());
                int nights = Convert.ToInt32(txtEditNights.Text.Trim());
                decimal price = Convert.ToDecimal(txtEditPrice.Text.Trim());
                decimal discount = 0;
                decimal.TryParse(txtEditDiscount.Text.Trim(), out discount);
                string badge = txtEditBadge.Text.Trim();

                string sql = @"
                    UPDATE TourPackages 
                    SET Title = @Title,
                        DestinationId = @DestId,
                        CategoryId = @CatId,
                        DurationDays = @Days,
                        DurationNights = @Nights,
                        BasePrice = @Price,
                        DiscountPercent = @Discount,
                        BadgeLabel = @Badge,
                        UpdatedAt = GETUTCDATE()
                    WHERE PackageId = @Id";

                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@Id", packageId),
                    new SqlParameter("@Title", title),
                    new SqlParameter("@DestId", destId),
                    new SqlParameter("@CatId", catId),
                    new SqlParameter("@Days", days),
                    new SqlParameter("@Nights", nights),
                    new SqlParameter("@Price", price),
                    new SqlParameter("@Discount", discount),
                    new SqlParameter("@Badge", string.IsNullOrEmpty(badge) ? (object)DBNull.Value : badge)
                );

                ShowMessage("Package \"" + title + "\" updated successfully!", true);
                LoadPackages();
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating package: " + ex.Message, false);
            }
        }

        private void DeletePackage(int packageId)
        {
            try
            {
                // Remove dependent rows first if any
                DbHelper.ExecuteNonQuery("DELETE FROM SavedTours WHERE PackageId = @Id", new SqlParameter("@Id", packageId));
                DbHelper.ExecuteNonQuery("DELETE FROM TourImages WHERE PackageId = @Id", new SqlParameter("@Id", packageId));
                DbHelper.ExecuteNonQuery("DELETE FROM TourItineraries WHERE PackageId = @Id", new SqlParameter("@Id", packageId));
                DbHelper.ExecuteNonQuery("DELETE FROM TourIncludes WHERE PackageId = @Id", new SqlParameter("@Id", packageId));
                DbHelper.ExecuteNonQuery("DELETE FROM Reviews WHERE PackageId = @Id", new SqlParameter("@Id", packageId));
                // Update any bookings to null or delete
                DbHelper.ExecuteNonQuery("DELETE FROM BookingGuests WHERE BookingId IN (SELECT BookingId FROM Bookings WHERE PackageId = @Id)", new SqlParameter("@Id", packageId));
                DbHelper.ExecuteNonQuery("DELETE FROM Payments WHERE BookingId IN (SELECT BookingId FROM Bookings WHERE PackageId = @Id)", new SqlParameter("@Id", packageId));
                DbHelper.ExecuteNonQuery("DELETE FROM Bookings WHERE PackageId = @Id", new SqlParameter("@Id", packageId));

                DbHelper.ExecuteNonQuery("DELETE FROM TourPackages WHERE PackageId = @Id", new SqlParameter("@Id", packageId));

                ShowMessage("Package deleted successfully!", true);
                LoadPackages();
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting package: " + ex.Message, false);
            }
        }

        private void ClearAddForm()
        {
            txtAddTitle.Text = "";
            txtAddDays.Text = "";
            txtAddNights.Text = "";
            txtAddPrice.Text = "";
            txtAddDiscount.Text = "0";
            txtAddBadge.Text = "";
            txtAddShortDesc.Text = "";
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            phMessage.Visible = true;
            litMessage.Text = (isSuccess ? "✓ " : "✕ ") + System.Web.HttpUtility.HtmlEncode(message);
            pnlAlert.Attributes["class"] = isSuccess ? "alert alert-success" : "alert alert-error";
        }
    }
}
