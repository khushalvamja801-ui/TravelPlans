namespace TravelPlans.Pages.Authentication
{
    public partial class Register
    {
        protected global::System.Web.UI.HtmlControls.HtmlForm registerForm;
        protected global::System.Web.UI.WebControls.PlaceHolder phRegMessage;
        protected global::System.Web.UI.WebControls.Literal litRegMessage;
        protected global::System.Web.UI.WebControls.ValidationSummary vsRegister;
        protected global::System.Web.UI.WebControls.TextBox txtFirstName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvFirstName;
        protected global::System.Web.UI.WebControls.TextBox txtLastName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvLastName;
        protected global::System.Web.UI.WebControls.TextBox txtRegEmail;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvRegEmail;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revRegEmail;
        protected global::System.Web.UI.WebControls.TextBox txtPhone;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvPhone;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revPhone;
        protected global::System.Web.UI.WebControls.TextBox txtRegPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvRegPassword;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revRegPassword;
        protected global::System.Web.UI.WebControls.TextBox txtConfirmPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvConfirmPassword;
        protected global::System.Web.UI.WebControls.CompareValidator cvPassword;
        protected global::System.Web.UI.WebControls.DropDownList ddlCountry;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvCountry;
        protected global::System.Web.UI.WebControls.Button btnRegister;
    }
}
