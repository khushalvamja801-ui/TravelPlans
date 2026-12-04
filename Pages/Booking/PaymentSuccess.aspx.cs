using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using TravelPlans.Data;

namespace TravelPlans.Pages.Booking
{
    public partial class PaymentSuccess : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var info = LoadBookingDetails();
                litBookingRef.Text      = HttpUtility.HtmlEncode(info.BookingRef);
                litGuestName.Text       = HttpUtility.HtmlEncode(info.GuestName);
                litConfirmTour.Text     = HttpUtility.HtmlEncode(info.TourTitle);
                litConfirmDest.Text     = HttpUtility.HtmlEncode(info.DestinationName);
                litConfirmDuration.Text = HttpUtility.HtmlEncode(info.Duration);
                litConfirmTotal.Text    = "₹" + info.TotalAmount.ToString("N0");
            }
        }

        protected void btnDownloadBill_Click(object sender, EventArgs e)
        {
            var info = LoadBookingDetails();
            string safeRef = string.IsNullOrEmpty(info.BookingRef) ? "Invoice" : info.BookingRef;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='en'><head><meta charset='utf-8' />");
            sb.AppendLine("<title>TravelPlans Invoice - " + HttpUtility.HtmlEncode(safeRef) + "</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body{font-family:Arial,Helvetica,sans-serif;background:#f8fafc;color:#0f172a;margin:0;padding:32px;}");
            sb.AppendLine(".invoice{max-width:760px;margin:0 auto;background:#fff;border:1px solid #e2e8f0;border-radius:12px;padding:32px;}");
            sb.AppendLine(".header{display:flex;justify-content:space-between;align-items:flex-start;border-bottom:2px solid #1a56db;padding-bottom:16px;margin-bottom:24px;}");
            sb.AppendLine(".brand{font-size:24px;font-weight:800;color:#1a56db;}");
            sb.AppendLine(".badge{background:#dcfce7;color:#166534;padding:4px 10px;border-radius:999px;font-size:12px;font-weight:700;}");
            sb.AppendLine(".grid{display:grid;grid-template-columns:1fr 1fr;gap:16px;margin-bottom:24px;}");
            sb.AppendLine(".box{background:#f8fafc;border:1px solid #e2e8f0;border-radius:8px;padding:14px;}");
            sb.AppendLine(".label{font-size:11px;text-transform:uppercase;color:#64748b;font-weight:700;margin-bottom:4px;}");
            sb.AppendLine("table{width:100%;border-collapse:collapse;margin-top:8px;}");
            sb.AppendLine("th,td{padding:12px;border-bottom:1px solid #e2e8f0;text-align:left;font-size:14px;}");
            sb.AppendLine("th{background:#f1f5f9;font-weight:700;color:#334155;}");
            sb.AppendLine(".right{text-align:right;}");
            sb.AppendLine(".total-row td{font-size:16px;font-weight:800;color:#1a56db;border-top:2px solid #cbd5e1;}");
            sb.AppendLine(".footer{margin-top:24px;font-size:12px;color:#64748b;text-align:center;}");
            sb.AppendLine("</style></head><body>");
            sb.AppendLine("<div class='invoice'>");
            sb.AppendLine("<div class='header'><div><div class='brand'>✈ TravelPlans</div><div>Official Booking Invoice / Bill</div></div>");
            sb.AppendLine("<div style='text-align:right;'><div class='badge'>PAID &amp; CONFIRMED</div><div style='margin-top:6px;font-size:13px;'>Ref: <strong>" + HttpUtility.HtmlEncode(safeRef) + "</strong></div><div style='font-size:12px;color:#64748b;'>Date: " + info.BookedDate + "</div></div></div>");
            sb.AppendLine("<div class='grid'>");
            sb.AppendLine("<div class='box'><div class='label'>Billed To</div><div><strong>" + HttpUtility.HtmlEncode(info.GuestName) + "</strong></div><div>" + HttpUtility.HtmlEncode(info.GuestEmail) + "</div><div>" + HttpUtility.HtmlEncode(info.GuestPhone) + "</div></div>");
            sb.AppendLine("<div class='box'><div class='label'>Trip Information</div><div><strong>" + HttpUtility.HtmlEncode(info.TourTitle) + "</strong></div><div>Destination: " + HttpUtility.HtmlEncode(info.DestinationName) + "</div><div>Duration: " + HttpUtility.HtmlEncode(info.Duration) + "</div><div>Travel Dates: " + HttpUtility.HtmlEncode(info.TravelDates) + "</div></div>");
            sb.AppendLine("</div>");
            sb.AppendLine("<table><thead><tr><th>Description</th><th class='right'>Details</th><th class='right'>Amount (INR)</th></tr></thead><tbody>");
            sb.AppendLine("<tr><td>Tour Package (" + HttpUtility.HtmlEncode(info.TourTitle) + ")</td><td class='right'>" + info.Adults + " Adult(s), " + info.Children + " Child(ren)</td><td class='right'>₹" + info.BaseAmount.ToString("N0") + "</td></tr>");
            sb.AppendLine("<tr><td>GST (5%)</td><td class='right'>Government Tax</td><td class='right'>₹" + info.GstAmount.ToString("N0") + "</td></tr>");
            sb.AppendLine("<tr class='total-row'><td colspan='2'>Total Paid</td><td class='right'>₹" + info.TotalAmount.ToString("N0") + "</td></tr>");
            sb.AppendLine("</tbody></table>");
            sb.AppendLine("<div class='footer'>Thank you for booking with TravelPlans! For support, keep your Booking Reference (" + HttpUtility.HtmlEncode(safeRef) + ") handy.</div>");
            sb.AppendLine("</div></body></html>");

            byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());
            Response.Clear();
            Response.ContentType = "text/html";
            Response.AddHeader("Content-Disposition", "attachment; filename=TravelPlans-Bill-" + safeRef + ".html");
            Response.BinaryWrite(bytes);
            Response.End();
        }

        private BookingBillInfo LoadBookingDetails()
        {
            var info = new BookingBillInfo
            {
                BookingRef      = Request.QueryString["ref"] ?? Session["BookingRef"] as string ?? "TP-PENDING",
                GuestName       = Session["GuestName"] as string ?? "Guest",
                GuestEmail      = Session["UserEmail"] as string ?? "",
                GuestPhone      = "",
                TourTitle       = Session["BookingTour"] as string ?? "Tour Package",
                DestinationName = Session["BookingDest"] as string ?? "Destination",
                Duration        = Session["BookingDuration"] as string ?? "-",
                TravelDates     = "-",
                BookedDate      = DateTime.Now.ToString("dd MMM yyyy"),
                Adults          = Session["BookingAdults"] != null ? Convert.ToInt32(Session["BookingAdults"]) : 2,
                Children        = Session["BookingChildren"] != null ? Convert.ToInt32(Session["BookingChildren"]) : 0,
                TotalAmount     = Session["BookingTotal"] != null ? Convert.ToDecimal(Session["BookingTotal"]) : 0m
            };

            info.BaseAmount = Math.Round(info.TotalAmount / 1.05m, 0);
            info.GstAmount  = info.TotalAmount - info.BaseAmount;

            if (!string.IsNullOrEmpty(info.BookingRef) && info.BookingRef != "TP-PENDING")
            {
                try
                {
                    string sql = @"
                        SELECT TOP 1 b.BookingRef, b.TravelDate, b.ReturnDate, b.NumAdults, b.NumChildren,
                               b.BaseAmount, b.GSTAmount, b.TotalAmount, b.CreatedAt,
                               p.Title AS TourTitle, p.DurationDays, p.DurationNights,
                               d.Name AS DestinationName,
                               ISNULL(NULLIF(LTRIM(RTRIM(g.FirstName + ' ' + g.LastName)), ''), u.FirstName + ' ' + u.LastName) AS GuestName,
                               ISNULL(g.Email, u.Email) AS GuestEmail,
                               ISNULL(g.Phone, u.PhoneNumber) AS GuestPhone
                        FROM Bookings b
                        INNER JOIN TourPackages p ON b.PackageId = p.PackageId
                        INNER JOIN Destinations d ON p.DestinationId = d.DestinationId
                        INNER JOIN Users u ON b.UserId = u.UserId
                        LEFT JOIN BookingGuests g ON b.BookingId = g.BookingId AND g.IsPrimary = 1
                        WHERE b.BookingRef = @Ref";

                    DataRow row = DbHelper.GetDataRow(sql, new SqlParameter("@Ref", info.BookingRef));
                    if (row != null)
                    {
                        info.BookingRef      = row["BookingRef"].ToString();
                        info.GuestName       = row["GuestName"].ToString();
                        info.GuestEmail      = row["GuestEmail"].ToString();
                        info.GuestPhone      = row["GuestPhone"] != DBNull.Value ? row["GuestPhone"].ToString() : "";
                        info.TourTitle       = row["TourTitle"].ToString();
                        info.DestinationName = row["DestinationName"].ToString();
                        info.Duration        = row["DurationDays"].ToString() + "D / " + row["DurationNights"].ToString() + "N";
                        info.Adults          = Convert.ToInt32(row["NumAdults"]);
                        info.Children        = Convert.ToInt32(row["NumChildren"]);
                        info.BaseAmount      = Convert.ToDecimal(row["BaseAmount"]);
                        info.GstAmount       = Convert.ToDecimal(row["GSTAmount"]);
                        info.TotalAmount     = Convert.ToDecimal(row["TotalAmount"]);
                        info.BookedDate      = Convert.ToDateTime(row["CreatedAt"]).ToString("dd MMM yyyy");
                        info.TravelDates     = Convert.ToDateTime(row["TravelDate"]).ToString("dd MMM yyyy") + " – " + Convert.ToDateTime(row["ReturnDate"]).ToString("dd MMM yyyy");
                    }
                }
                catch
                {
                    // Fallback to session values
                }
            }

            return info;
        }

        private class BookingBillInfo
        {
            public string BookingRef { get; set; }
            public string GuestName { get; set; }
            public string GuestEmail { get; set; }
            public string GuestPhone { get; set; }
            public string TourTitle { get; set; }
            public string DestinationName { get; set; }
            public string Duration { get; set; }
            public string TravelDates { get; set; }
            public string BookedDate { get; set; }
            public int Adults { get; set; }
            public int Children { get; set; }
            public decimal BaseAmount { get; set; }
            public decimal GstAmount { get; set; }
            public decimal TotalAmount { get; set; }
        }
    }
}
