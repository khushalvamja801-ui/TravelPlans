using System;
using System.Data;
using System.Data.SqlClient;
using TravelPlans.Data;

namespace TravelPlans.Pages.Authentication
{
    public partial class SignIn : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["logout"] == "1")
            {
                Session.Clear();
                Session.Abandon();
                phLoginError.Visible = true;
                litLoginError.Text = "You have been successfully signed out.";
            }

            if (!IsPostBack)
            {
                // Default saved credentials for ease of testing
                txtUserEmail.Text = "vamja801@gmail.com";
                txtUserPassword.Attributes["value"] = "vamja@801";

                txtAdminEmail.Text = "khushal801@gmail.com";
                txtAdminPassword.Attributes["value"] = "khushal@801";
            }
        }

        protected void btnUserSignIn_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtUserEmail.Text.Trim();
            string pass = txtUserPassword.Text.Trim();

            try
            {
                string sql = "SELECT UserId, RoleId, FirstName, LastName, Email, PasswordHash, IsActive FROM Users WHERE LOWER(Email) = LOWER(@Email)";
                DataRow user = DbHelper.GetDataRow(sql, new SqlParameter("@Email", email));

                if (user != null)
                {
                    bool isActive = Convert.ToBoolean(user["IsActive"]);
                    if (!isActive)
                    {
                        ShowError("Your account has been deactivated. Please contact support.");
                        return;
                    }

                    string storedPass = user["PasswordHash"].ToString();
                    if (storedPass == pass)
                    {
                        // Update last login
                        DbHelper.ExecuteNonQuery("UPDATE Users SET LastLoginAt = GETUTCDATE() WHERE UserId = @Id",
                            new SqlParameter("@Id", user["UserId"]));

                        string fullName = user["FirstName"].ToString() + " " + user["LastName"].ToString();
                        Session["UserId"] = user["UserId"];
                        Session["UserEmail"] = user["Email"].ToString();
                        Session["DemoUser"] = fullName;
                        Session["RoleId"] = user["RoleId"];

                        Response.Redirect("~/Pages/User/Dashboard.aspx");
                        return;
                    }
                }

                ShowError("Invalid email or password. Please try again.");
            }
            catch (Exception ex)
            {
                ShowError("Login error: " + ex.Message);
            }
        }

        protected void btnAdminSignIn_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtAdminEmail.Text.Trim();
            string pass = txtAdminPassword.Text.Trim();

            try
            {
                string sql = "SELECT UserId, RoleId, FirstName, LastName, Email, PasswordHash, IsActive FROM Users WHERE LOWER(Email) = LOWER(@Email) AND RoleId = 2";
                DataRow admin = DbHelper.GetDataRow(sql, new SqlParameter("@Email", email));

                if (admin != null)
                {
                    bool isActive = Convert.ToBoolean(admin["IsActive"]);
                    if (!isActive)
                    {
                        ShowError("Admin account is deactivated.");
                        return;
                    }

                    string storedPass = admin["PasswordHash"].ToString();
                    if (storedPass == pass)
                    {
                        DbHelper.ExecuteNonQuery("UPDATE Users SET LastLoginAt = GETUTCDATE() WHERE UserId = @Id",
                            new SqlParameter("@Id", admin["UserId"]));

                        string fullName = admin["FirstName"].ToString() + " " + admin["LastName"].ToString();
                        Session["AdminId"] = admin["UserId"];
                        Session["AdminEmail"] = admin["Email"].ToString();
                        Session["AdminUser"] = fullName;
                        Session["RoleId"] = 2;

                        Response.Redirect("~/Pages/Admin/Dashboard.aspx");
                        return;
                    }
                }

                ShowError("Invalid admin credentials or account does not have admin privileges.");
            }
            catch (Exception ex)
            {
                ShowError("Admin login error: " + ex.Message);
            }
        }

        private void ShowError(string msg)
        {
            phLoginError.Visible = true;
            litLoginError.Text = "✕ " + System.Web.HttpUtility.HtmlEncode(msg);
        }
    }
}
