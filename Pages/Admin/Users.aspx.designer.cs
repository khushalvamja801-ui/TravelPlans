namespace TravelPlans.Pages.Admin
{
    public partial class Users
    {
        protected global::System.Web.UI.WebControls.PlaceHolder phMessage;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litMessage;

        protected global::System.Web.UI.WebControls.Literal litTotalUsers;
        protected global::System.Web.UI.WebControls.Literal litActiveUsers;
        protected global::System.Web.UI.WebControls.Literal litTotalSpent;
        protected global::System.Web.UI.WebControls.Literal litAvgBookings;

        protected global::System.Web.UI.WebControls.Literal litUserCount;
        protected global::System.Web.UI.WebControls.Repeater rptUsers;

        protected global::System.Web.UI.WebControls.ValidationSummary vsAddUser;
        protected global::System.Web.UI.WebControls.TextBox txtAddFirst;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvAddFirst;
        protected global::System.Web.UI.WebControls.TextBox txtAddLast;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvAddLast;
        protected global::System.Web.UI.WebControls.TextBox txtAddEmail;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvAddEmail;
        protected global::System.Web.UI.WebControls.TextBox txtAddPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvAddPassword;
        protected global::System.Web.UI.WebControls.TextBox txtAddCountry;
        protected global::System.Web.UI.WebControls.TextBox txtAddPhone;
        protected global::System.Web.UI.WebControls.DropDownList ddlAddRole;
        protected global::System.Web.UI.WebControls.DropDownList ddlAddStatus;
        protected global::System.Web.UI.WebControls.Button btnSaveUser;

        protected global::System.Web.UI.WebControls.HiddenField hfEditUserId;
        protected global::System.Web.UI.WebControls.ValidationSummary vsEditUser;
        protected global::System.Web.UI.WebControls.TextBox txtEditFirst;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEditFirst;
        protected global::System.Web.UI.WebControls.TextBox txtEditLast;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEditLast;
        protected global::System.Web.UI.WebControls.TextBox txtEditEmail;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEditEmail;
        protected global::System.Web.UI.WebControls.TextBox txtEditCountry;
        protected global::System.Web.UI.WebControls.DropDownList ddlEditRole;
        protected global::System.Web.UI.WebControls.DropDownList ddlEditStatus;
        protected global::System.Web.UI.WebControls.Button btnUpdateUser;
    }
}
