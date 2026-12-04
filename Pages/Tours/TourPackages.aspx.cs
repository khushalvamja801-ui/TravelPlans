using System;
using System.Data;
using TravelPlans.Data;

namespace TravelPlans.Pages.Tours
{
    public partial class TourPackages : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPackages();
            }
        }

        private void LoadPackages()
        {
            try
            {
                string sql = @"
                    SELECT p.PackageId, p.Title, p.DurationDays, p.DurationNights, p.BasePrice, 
                           p.DiscountPercent, p.BadgeLabel, p.HeroImagePath,
                           d.Name AS DestinationName, c.Name AS CategoryName, ISNULL(c.Icon, '✈') AS CategoryIcon
                    FROM TourPackages p
                    INNER JOIN Destinations d ON p.DestinationId = d.DestinationId
                    INNER JOIN TourCategories c ON p.CategoryId = c.CategoryId
                    WHERE p.IsActive = 1
                    ORDER BY p.PackageId ASC";

                DataTable dt = DbHelper.ExecuteQuery(sql);
                rptTourPackages.DataSource = dt;
                rptTourPackages.DataBind();
                litShowingCount.Text = dt.Rows.Count.ToString();
            }
            catch
            {
                litShowingCount.Text = "0";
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

        protected string GetBadgeDisplay(string badgeLabel, string category)
        {
            if (!string.IsNullOrEmpty(badgeLabel))
            {
                string bl = badgeLabel.ToUpper();
                if (bl.Contains("BESTSELLER")) return "⭐ BESTSELLER";
                if (bl.Contains("TOP RATED")) return "🏆 TOP RATED";
                if (bl.Contains("LUXURY")) return "💎 LUXURY";
                if (bl.Contains("POPULAR")) return "🔥 POPULAR";
                if (bl.Contains("CULTURE")) return "🏯 CULTURE";
                if (bl.Contains("DEAL")) return "🏷 DEAL";
                if (bl.Contains("ADVENTURE")) return "🏔 ADVENTURE";
                return bl;
            }
            return category.ToUpper();
        }
    }
}
