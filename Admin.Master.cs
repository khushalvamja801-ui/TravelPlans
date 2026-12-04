using System;
using System.Web.UI;

namespace TravelPlans
{
    public partial class AdminMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool isAdmin = Session["AdminUser"] != null ||
                (Session["RoleId"] != null && int.TryParse(Session["RoleId"].ToString(), out int r) && r == 2);

            if (!isAdmin)
            {
                Response.Redirect("~/Pages/Authentication/SignIn.aspx");
                return;
            }

            // Show admin name from session
            if (Session["AdminUser"] != null)
            {
                litAdminName.Text = System.Web.HttpUtility.HtmlEncode(Session["AdminUser"].ToString());
            }
            else if (Session["DemoUser"] != null)
            {
                litAdminName.Text = System.Web.HttpUtility.HtmlEncode(Session["DemoUser"].ToString());
            }
        }

        /// <summary>
        /// Returns "active" CSS class if the given page name matches the current page.
        /// </summary>
        protected string GetActiveClass(string pageName)
        {
            string currentPage = System.IO.Path.GetFileNameWithoutExtension(Request.PhysicalPath);
            return string.Equals(currentPage, pageName, StringComparison.OrdinalIgnoreCase) ? "active" : string.Empty;
        }
    }
}
