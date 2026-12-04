using System;
using System.Data;
using TravelPlans.Data;

namespace TravelPlans.Pages.Destinations
{
    public partial class Destinations : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDestinations();
            }
        }

        private void LoadDestinations()
        {
            try
            {
                string sql = @"
                    SELECT d.DestinationId, d.Name, d.Country, d.Region, d.ShortDesc,
                           ISNULL(MIN(p.BasePrice), 50000) AS MinPrice
                    FROM Destinations d
                    LEFT JOIN TourPackages p ON d.DestinationId = p.DestinationId AND p.IsActive = 1
                    WHERE d.IsActive = 1
                    GROUP BY d.DestinationId, d.Name, d.Country, d.Region, d.ShortDesc
                    ORDER BY d.DestinationId ASC";

                DataTable dt = DbHelper.ExecuteQuery(sql);
                rptDestinations.DataSource = dt;
                rptDestinations.DataBind();
            }
            catch
            {
                // Fallback
            }
        }

        protected string GetHeroImage(string name)
        {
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

        protected string GetCountryWithFlag(string country)
        {
            switch (country.ToLower())
            {
                case "maldives": return "🌏 Indian Ocean";
                case "france": return "🇫🇷 France";
                case "greece": return "🇬🇷 Greece";
                case "indonesia": return "🇮🇩 Indonesia";
                case "japan": return "🇯🇵 Japan";
                case "uae": return "🇦🇪 UAE";
                case "switzerland": return "🇨🇭 Europe";
                case "usa":
                case "united states": return "🇺🇸 United States";
                default: return "📍 " + country;
            }
        }
    }
}
