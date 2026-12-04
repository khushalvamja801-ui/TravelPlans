namespace TravelPlans.Pages.Admin
{
    public partial class Bookings
    {
        protected global::System.Web.UI.WebControls.PlaceHolder phMessage;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litMessage;

        protected global::System.Web.UI.WebControls.Literal litConfirmedCount;
        protected global::System.Web.UI.WebControls.Literal litPendingCount;
        protected global::System.Web.UI.WebControls.Literal litCompletedCount;
        protected global::System.Web.UI.WebControls.Literal litCancelledCount;

        protected global::System.Web.UI.WebControls.DropDownList ddlStatusFilter;
        protected global::System.Web.UI.WebControls.Literal litTotalBookings;
        protected global::System.Web.UI.WebControls.Repeater rptBookings;

        protected global::System.Web.UI.WebControls.ValidationSummary vsAddBk;
        protected global::System.Web.UI.WebControls.DropDownList ddlAddUser;
        protected global::System.Web.UI.WebControls.DropDownList ddlAddPackage;
        protected global::System.Web.UI.WebControls.TextBox txtAddTravelDate;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvAddTravelDate;
        protected global::System.Web.UI.WebControls.TextBox txtAddReturnDate;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvAddReturnDate;
        protected global::System.Web.UI.WebControls.DropDownList ddlAddRoomType;
        protected global::System.Web.UI.WebControls.TextBox txtAddAdults;
        protected global::System.Web.UI.WebControls.TextBox txtAddChildren;
        protected global::System.Web.UI.WebControls.RangeValidator rvAddAdults;
        protected global::System.Web.UI.WebControls.DropDownList ddlAddStatus;
        protected global::System.Web.UI.WebControls.TextBox txtAddSpecialRequests;
        protected global::System.Web.UI.WebControls.Button btnSaveBooking;

        protected global::System.Web.UI.WebControls.HiddenField hfEditBookingId;
        protected global::System.Web.UI.WebControls.Label lblEditRef;
        protected global::System.Web.UI.WebControls.Literal litEditGuestAndTour;
        protected global::System.Web.UI.WebControls.DropDownList ddlEditStatus;
        protected global::System.Web.UI.WebControls.TextBox txtEditTravelDate;
        protected global::System.Web.UI.WebControls.Button btnUpdateBooking;
    }
}
