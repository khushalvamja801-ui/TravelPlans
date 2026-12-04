namespace TravelPlans.Pages.Admin
{
    public partial class Packages
    {
        protected global::System.Web.UI.WebControls.PlaceHolder phMessage;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litMessage;
        protected global::System.Web.UI.WebControls.Literal litPackageCount;
        protected global::System.Web.UI.WebControls.Repeater rptPackages;

        protected global::System.Web.UI.WebControls.ValidationSummary vsAdd;
        protected global::System.Web.UI.WebControls.TextBox txtAddTitle;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvAddTitle;
        protected global::System.Web.UI.WebControls.DropDownList ddlAddDestination;
        protected global::System.Web.UI.WebControls.DropDownList ddlAddCategory;
        protected global::System.Web.UI.WebControls.TextBox txtAddDays;
        protected global::System.Web.UI.WebControls.TextBox txtAddNights;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvAddDays;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvAddNights;
        protected global::System.Web.UI.WebControls.TextBox txtAddPrice;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvAddPrice;
        protected global::System.Web.UI.WebControls.RangeValidator rvAddPrice;
        protected global::System.Web.UI.WebControls.TextBox txtAddDiscount;
        protected global::System.Web.UI.WebControls.RangeValidator rvAddDiscount;
        protected global::System.Web.UI.WebControls.TextBox txtAddBadge;
        protected global::System.Web.UI.WebControls.DropDownList ddlAddHeroImage;
        protected global::System.Web.UI.WebControls.TextBox txtAddShortDesc;
        protected global::System.Web.UI.WebControls.Button btnSavePackage;

        protected global::System.Web.UI.WebControls.HiddenField hfEditPackageId;
        protected global::System.Web.UI.WebControls.ValidationSummary vsEdit;
        protected global::System.Web.UI.WebControls.TextBox txtEditTitle;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEditTitle;
        protected global::System.Web.UI.WebControls.DropDownList ddlEditDestination;
        protected global::System.Web.UI.WebControls.DropDownList ddlEditCategory;
        protected global::System.Web.UI.WebControls.TextBox txtEditDays;
        protected global::System.Web.UI.WebControls.TextBox txtEditNights;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEditDays;
        protected global::System.Web.UI.WebControls.TextBox txtEditPrice;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEditPrice;
        protected global::System.Web.UI.WebControls.TextBox txtEditDiscount;
        protected global::System.Web.UI.WebControls.RangeValidator rvEditDiscount;
        protected global::System.Web.UI.WebControls.TextBox txtEditBadge;
        protected global::System.Web.UI.WebControls.Button btnUpdatePackage;
    }
}
