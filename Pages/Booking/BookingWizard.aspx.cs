using System;
using System.Data;
using System.Data.SqlClient;
using TravelPlans.Data;

namespace TravelPlans.Pages.Booking
{
    public partial class BookingWizard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int packageId = 1;
                int.TryParse(Request.QueryString["id"] ?? "1", out packageId);
                if (packageId <= 0) packageId = 1;

                string sql = @"
                    SELECT p.PackageId, p.Title, p.BasePrice, p.DurationDays, p.DurationNights,
                           d.Name AS DestinationName
                    FROM TourPackages p
                    INNER JOIN Destinations d ON p.DestinationId = d.DestinationId
                    WHERE p.PackageId = @Id";

                DataRow row = DbHelper.GetDataRow(sql, new SqlParameter("@Id", packageId));
                if (row == null)
                {
                    row = DbHelper.GetDataRow(@"
                        SELECT TOP 1 p.PackageId, p.Title, p.BasePrice, p.DurationDays, p.DurationNights,
                               d.Name AS DestinationName
                        FROM TourPackages p
                        INNER JOIN Destinations d ON p.DestinationId = d.DestinationId
                        ORDER BY p.PackageId ASC");
                }

                if (row != null)
                {
                    packageId = Convert.ToInt32(row["PackageId"]);
                    string title = row["Title"].ToString();
                    string dest = row["DestinationName"].ToString();
                    string duration = row["DurationDays"].ToString() + "D / " + row["DurationNights"].ToString() + "N";
                    int price = Convert.ToInt32(row["BasePrice"]);

                    litSummaryTitle.Text = System.Web.HttpUtility.HtmlEncode(title);
                    litSummaryDest.Text = System.Web.HttpUtility.HtmlEncode(dest);
                    litSummaryDuration.Text = duration;
                    hdnBasePrice.Value = price.ToString();

                    // Pre-fill travel dates
                    if (string.IsNullOrEmpty(txtTravelDate.Text))
                        txtTravelDate.Text = DateTime.Today.AddDays(14).ToString("yyyy-MM-dd");
                    if (string.IsNullOrEmpty(txtReturnDate.Text))
                        txtReturnDate.Text = DateTime.Today.AddDays(20).ToString("yyyy-MM-dd");

                    // Pre-fill user information if logged in
                    if (Session["UserEmail"] != null)
                    {
                        string email = Session["UserEmail"].ToString();
                        DataRow u = DbHelper.GetDataRow("SELECT * FROM Users WHERE Email = @Email", new SqlParameter("@Email", email));
                        if (u != null)
                        {
                            txtGuestFirst.Text = u["FirstName"].ToString();
                            txtGuestLast.Text = u["LastName"].ToString();
                            txtGuestEmail.Text = u["Email"].ToString();
                            if (u["PhoneNumber"] != DBNull.Value)
                                txtGuestPhone.Text = u["PhoneNumber"].ToString();
                        }
                    }

                    // Store in session for confirmation
                    Session["BookingPackageId"] = packageId;
                    Session["BookingTour"] = title;
                    Session["BookingDest"] = dest;
                    Session["BookingDuration"] = duration;
                    Session["BookingPrice"] = price;
                }
            }
        }

        protected void cvReturnDate_ServerValidate(object source, System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            DateTime travel, ret;
            if (DateTime.TryParse(txtTravelDate.Text, out travel) &&
                DateTime.TryParse(txtReturnDate.Text, out ret))
            {
                args.IsValid = ret > travel;
            }
            else
            {
                args.IsValid = false;
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int packageId = 1;
            if (Session["BookingPackageId"] != null)
                int.TryParse(Session["BookingPackageId"].ToString(), out packageId);

            int basePrice = 85000;
            int.TryParse(hdnBasePrice.Value, out basePrice);

            int adults = 2;
            int.TryParse(hdnAdults.Value, out adults);
            if (adults < 1) adults = 1;

            int children = 0;
            int.TryParse(hdnChildren.Value, out children);

            int pax = Math.Max(1, adults + children);

            int roomSurcharge = 0;
            int roomTypeId = 1;
            string room = hdnRoomType.Value ?? "Standard";
            if (room.Equals("Deluxe", StringComparison.OrdinalIgnoreCase))
            {
                roomSurcharge = 10000;
                roomTypeId = 2;
            }
            else if (room.Equals("Suite", StringComparison.OrdinalIgnoreCase))
            {
                roomSurcharge = 25000;
                roomTypeId = 3;
            }

            int subtotal = (basePrice * pax) + roomSurcharge;
            int gst = (int)Math.Round(subtotal * 0.05m);
            int total = subtotal + gst;

            DateTime travelDate;
            if (!DateTime.TryParse(txtTravelDate.Text, out travelDate))
                travelDate = DateTime.Today.AddDays(14);

            DateTime returnDate;
            if (!DateTime.TryParse(txtReturnDate.Text, out returnDate) || returnDate <= travelDate)
                returnDate = travelDate.AddDays(5);

            string first = txtGuestFirst.Text.Trim();
            string last = txtGuestLast.Text.Trim();
            string email = txtGuestEmail.Text.Trim();
            string phone = txtGuestPhone.Text.Trim();
            string specialReq = txtSpecialReq.Text.Trim();

            if (string.IsNullOrEmpty(first)) first = "Guest";
            if (string.IsNullOrEmpty(last)) last = "User";
            if (string.IsNullOrEmpty(email)) email = Session["UserEmail"] as string ?? "guest@travelplans.com";

            // Determine user
            int userId = 1;
            if (Session["UserId"] != null)
            {
                userId = Convert.ToInt32(Session["UserId"]);
            }
            else
            {
                // Check if user exists by email
                DataRow existingUser = DbHelper.GetDataRow("SELECT UserId FROM Users WHERE LOWER(Email) = LOWER(@Email)",
                    new SqlParameter("@Email", email));
                if (existingUser != null)
                {
                    userId = Convert.ToInt32(existingUser["UserId"]);
                }
                else
                {
                    // Create customer user
                    object newUid = DbHelper.ExecuteScalar(@"
                        INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
                        VALUES (1, @First, @Last, @Email, @Phone, 'Travel@123', 'India', 1, GETUTCDATE());
                        SELECT SCOPE_IDENTITY();",
                        new SqlParameter("@First", first),
                        new SqlParameter("@Last", last),
                        new SqlParameter("@Email", email),
                        new SqlParameter("@Phone", phone)
                    );
                    if (newUid != null) userId = Convert.ToInt32(newUid);
                }
            }

            // Real booking reference
            string refCode = "BK" + DateTime.Now.ToString("yyMMdd") + new Random().Next(100, 999);

            try
            {
                // 1. Insert Booking
                string sqlBooking = @"
                    INSERT INTO Bookings (BookingRef, UserId, PackageId, RoomTypeId, TravelDate, ReturnDate, NumAdults, NumChildren, BaseAmount, GSTAmount, TotalAmount, Status, SpecialRequests, CreatedAt, UpdatedAt)
                    VALUES (@Ref, @UserId, @PkgId, @RoomId, @TravelDate, @ReturnDate, @Adults, @Children, @BaseAmount, @GSTAmount, @TotalAmount, 'Confirmed', @Requests, GETUTCDATE(), GETUTCDATE());
                    SELECT SCOPE_IDENTITY();";

                object bookingIdObj = DbHelper.ExecuteScalar(sqlBooking,
                    new SqlParameter("@Ref", refCode),
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@PkgId", packageId),
                    new SqlParameter("@RoomId", roomTypeId),
                    new SqlParameter("@TravelDate", travelDate),
                    new SqlParameter("@ReturnDate", returnDate),
                    new SqlParameter("@Adults", adults),
                    new SqlParameter("@Children", children),
                    new SqlParameter("@BaseAmount", subtotal),
                    new SqlParameter("@GSTAmount", gst),
                    new SqlParameter("@TotalAmount", total),
                    new SqlParameter("@Requests", string.IsNullOrEmpty(specialReq) ? (object)DBNull.Value : specialReq)
                );

                int bookingId = Convert.ToInt32(bookingIdObj);

                // 2. Insert Guest
                string sqlGuest = @"
                    INSERT INTO BookingGuests (BookingId, FirstName, LastName, Email, Phone, IsPrimary)
                    VALUES (@BookingId, @First, @Last, @Email, @Phone, 1)";

                DbHelper.ExecuteNonQuery(sqlGuest,
                    new SqlParameter("@BookingId", bookingId),
                    new SqlParameter("@First", first),
                    new SqlParameter("@Last", last),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Phone", phone)
                );

                // 3. Insert Payment
                string sqlPayment = @"
                    INSERT INTO Payments (BookingId, PaymentMethod, TransactionRef, Amount, Currency, Status, PaidAt, CreatedAt)
                    VALUES (@BookingId, 'Card', @TxnRef, @Amount, 'INR', 'Completed', GETUTCDATE(), GETUTCDATE())";

                string txnRef = "TXN-" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();
                DbHelper.ExecuteNonQuery(sqlPayment,
                    new SqlParameter("@BookingId", bookingId),
                    new SqlParameter("@TxnRef", txnRef),
                    new SqlParameter("@Amount", total)
                );

                // Store in session for confirmation page
                Session["BookingRef"] = refCode;
                Session["GuestName"] = first + " " + last;
                Session["BookingAdults"] = adults;
                Session["BookingChildren"] = children;
                Session["BookingRoom"] = room;
                Session["BookingTotal"] = total;

                Response.Redirect("~/Pages/Booking/PaymentSuccess.aspx?ref=" + Server.UrlEncode(refCode));
            }
            catch (Exception ex)
            {
                // Fallback store
                Session["BookingRef"] = refCode;
                Session["GuestName"] = first + " " + last;
                Session["BookingTotal"] = total;
                Response.Redirect("~/Pages/Booking/PaymentSuccess.aspx?ref=" + Server.UrlEncode(refCode) + "&err=" + Server.UrlEncode(ex.Message));
            }
        }
    }
}
