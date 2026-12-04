using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TravelPlans.Data;

namespace TravelPlans.Pages.Tours
{
    public partial class TourDetail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int tourId = 1;
                int.TryParse(Request.QueryString["id"], out tourId);
                if (tourId <= 0) tourId = 1;

                LoadTourData(tourId);
            }
        }

        private void LoadTourData(int tourId)
        {
            try
            {
                string sql = @"
                    SELECT p.PackageId, p.Title, p.ShortDesc, p.LongDesc, p.DurationDays, p.DurationNights,
                           p.BasePrice, p.DiscountPercent, p.BadgeLabel, p.HeroImagePath,
                           d.Name AS DestinationName, d.Country AS DestinationCountry,
                           c.Name AS CategoryName, ISNULL(c.Icon, '✈') AS CategoryIcon
                    FROM TourPackages p
                    INNER JOIN Destinations d ON p.DestinationId = d.DestinationId
                    INNER JOIN TourCategories c ON p.CategoryId = c.CategoryId
                    WHERE p.PackageId = @Id";

                DataRow row = DbHelper.GetDataRow(sql, new SqlParameter("@Id", tourId));

                // If not found, try first package
                if (row == null)
                {
                    row = DbHelper.GetDataRow(@"
                        SELECT TOP 1 p.PackageId, p.Title, p.ShortDesc, p.LongDesc, p.DurationDays, p.DurationNights,
                               p.BasePrice, p.DiscountPercent, p.BadgeLabel, p.HeroImagePath,
                               d.Name AS DestinationName, d.Country AS DestinationCountry,
                               c.Name AS CategoryName, ISNULL(c.Icon, '✈') AS CategoryIcon
                        FROM TourPackages p
                        INNER JOIN Destinations d ON p.DestinationId = d.DestinationId
                        INNER JOIN TourCategories c ON p.CategoryId = c.CategoryId
                        ORDER BY p.PackageId ASC");
                }

                if (row != null)
                {
                    int pkgId = Convert.ToInt32(row["PackageId"]);
                    string title = row["Title"].ToString();
                    decimal price = Convert.ToDecimal(row["BasePrice"]);
                    decimal discount = Convert.ToDecimal(row["DiscountPercent"]);
                    string dest = row["DestinationName"].ToString() + (row["DestinationCountry"] != DBNull.Value ? ", " + row["DestinationCountry"].ToString() : "");
                    string cat = row["CategoryIcon"].ToString() + " " + row["CategoryName"].ToString();
                    string duration = row["DurationDays"].ToString() + " D / " + row["DurationNights"].ToString() + " N";
                    string desc = row["ShortDesc"] != DBNull.Value ? row["ShortDesc"].ToString() : "An unforgettable journey handcrafted for extraordinary travel memories.";
                    string img = row["HeroImagePath"] != DBNull.Value && !string.IsNullOrEmpty(row["HeroImagePath"].ToString())
                        ? row["HeroImagePath"].ToString()
                        : "~/Assets/Images/image16.png";

                    hdnTourId.Value = pkgId.ToString();
                    hdnBasePrice.Value = price.ToString("0");

                    litPageTitle.Text = System.Web.HttpUtility.HtmlEncode(title);
                    litBreadcrumb.Text = System.Web.HttpUtility.HtmlEncode(title);
                    litTourTitle.Text = System.Web.HttpUtility.HtmlEncode(title);
                    litDestination.Text = System.Web.HttpUtility.HtmlEncode(dest);
                    litCategory.Text = cat;
                    litDuration.Text = duration;
                    litRating.Text = "4.9 (248 reviews)";
                    litWidgetPrice.Text = price.ToString("N0");
                    litDiscount.Text = discount > 0 ? discount.ToString("0") + "% OFF" : "BEST DEAL";
                    litOverview.Text = "<p>" + System.Web.HttpUtility.HtmlEncode(desc) + "</p>";

                    imgTourMain.ImageUrl = ResolveUrl(img);
                    imgTourMain.AlternateText = title;

                    // Load Itineraries
                    DataTable dtItin = DbHelper.ExecuteQuery(
                        "SELECT DayNumber AS Day, Title, Description FROM TourItineraries WHERE PackageId = @Id ORDER BY DayNumber ASC",
                        new SqlParameter("@Id", pkgId));

                    if (dtItin.Rows.Count > 0)
                    {
                        rptItinerary.DataSource = dtItin;
                        rptItinerary.DataBind();
                    }
                    else
                    {
                        // Default itinerary items
                        var defaultItin = new List<object>
                        {
                            new { Day="1", Title="Arrival & Welcome", Description="Arrival at destination airport. Private transfer to your hotel. Welcome dinner and orientation." },
                            new { Day="2", Title="Guided City & Cultural Tour", Description="Full-day guided exploration covering key landmarks, historic highlights, and authentic local cuisine." },
                            new { Day="3", Title="Nature & Adventure Excursion", Description="Scenic sightseeing tour, wildlife or landscape photo stop, followed by sunset experiences." },
                            new { Day="4", Title="Leisure & Shopping", Description="Free morning for leisure, spa, or local shopping. Evening farewell dinner." },
                            new { Day="5", Title="Departure", Description="Breakfast at resort. Transfer to airport for your onward journey." }
                        };
                        rptItinerary.DataSource = defaultItin;
                        rptItinerary.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                litTourTitle.Text = "Tour Details: " + ex.Message;
            }
        }
    }
}
