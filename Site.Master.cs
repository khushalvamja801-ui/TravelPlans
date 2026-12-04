using System;
using System.Web;

namespace TravelPlans
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected bool IsLoggedIn
        {
            get { return Session["UserId"] != null || Session["DemoUser"] != null || Session["AdminUser"] != null; }
        }

        protected bool IsAdmin
        {
            get
            {
                if (Session["AdminUser"] != null) return true;
                if (Session["RoleId"] != null && int.TryParse(Session["RoleId"].ToString(), out int roleId))
                    return roleId == 2;
                return false;
            }
        }

        protected string CurrentUserName
        {
            get
            {
                string name = Session["AdminUser"] as string
                    ?? Session["DemoUser"] as string
                    ?? Session["UserEmail"] as string
                    ?? "Account";
                return HttpUtility.HtmlEncode(name);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Master page load – highlight active nav link via script
        }
    }
}
