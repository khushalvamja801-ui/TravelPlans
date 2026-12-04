using System;
using System.Data;
using TravelPlans.Data;

namespace TravelPlans
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStats();
                LoadFeaturedTours();
                LoadPopularDestinations();
            }
        }

        private void LoadStats()
        {
            try
            {
                object pkgCount = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM TourPackages WHERE IsActive = 1");
                litHomePkgCount.Text = (pkgCount != null ? pkgCount.ToString() : "7") + "+";

                object destCount = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Destinations WHERE IsActive = 1");
                litHomeDestCount.Text = destCount != null ? destCount.ToString() : "8";

                object userCount = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Users");
                litHomeTravellerCount.Text = (userCount != null ? userCount.ToString() : "10") + "+";

                object avgRating = DbHelper.ExecuteScalar("SELECT ISNULL(CAST(AVG(CAST(Rating AS DECIMAL(3,1))) AS DECIMAL(3,1)), 4.8) FROM Reviews");
                litHomeAvgRating.Text = (avgRating != null ? Convert.ToDecimal(avgRating).ToString("0.0") : "4.8") + "★";
            }
            catch
            {
                litHomePkgCount.Text = "12+";
                litHomeDestCount.Text = "8";
                litHomeTravellerCount.Text = "10+";
                litHomeAvgRating.Text = "4.8★";
            }
        }

        private void LoadFeaturedTours()
        {
            try
            {
                string sql = @"
                    SELECT TOP 6 p.PackageId, p.Title, p.DurationDays, p.DurationNights, p.BasePrice, 
                           p.DiscountPercent, p.BadgeLabel, p.HeroImagePath,
                           d.Name AS DestinationName, c.Name AS CategoryName, ISNULL(c.Icon, '✈') AS CategoryIcon
                    FROM TourPackages p
                    INNER JOIN Destinations d ON p.DestinationId = d.DestinationId
                    INNER JOIN TourCategories c ON p.CategoryId = c.CategoryId
                    WHERE p.IsActive = 1
                    ORDER BY p.PackageId ASC";

                DataTable dt = DbHelper.ExecuteQuery(sql);
                rptFeaturedTours.DataSource = dt;
                rptFeaturedTours.DataBind();
            }
            catch
            {
                // Fallback
            }
        }

        private void LoadPopularDestinations()
        {
            try
            {
                string sql = @"
                    SELECT TOP 4 d.DestinationId, d.Name, d.Country, d.HeroImagePath,
                           ISNULL(MIN(p.BasePrice), 45000) AS MinPrice
                    FROM Destinations d
                    LEFT JOIN TourPackages p ON p.DestinationId = d.DestinationId AND p.IsActive = 1
                    WHERE d.IsActive = 1
                    GROUP BY d.DestinationId, d.Name, d.Country, d.HeroImagePath
                    ORDER BY d.DestinationId ASC";

                DataTable dt = DbHelper.ExecuteQuery(sql);
                rptPopularDestinations.DataSource = dt;
                rptPopularDestinations.DataBind();
            }
            catch
            {
                // Fallback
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

        protected string GetDestinationImage(object heroImagePath, string name)
        {
            if (heroImagePath != null && heroImagePath != DBNull.Value && !string.IsNullOrEmpty(heroImagePath.ToString()))
            {
                return heroImagePath.ToString();
            }

            switch (name.ToLower())
            {
                case "maldives": return "~/Assets/Images/image16.png";
                case "paris": return "~/Assets/Images/image18.png";
                case "santorini": return "~/Assets/Images/image21.png";
                case "bali": return "~/Assets/Images/image19.png";
                case "tokyo": return "~/Assets/Images/image8.png";
                case "dubai": return "~/Assets/Images/image24.png";
                case "switzerland": return "~/Assets/Images/image30.png";
                case "new york": return "~/Assets/Images/image47.png";
                default: return "~/Assets/Images/image16.png";
            }
        }
    }
}
