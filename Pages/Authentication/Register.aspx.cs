using System;
using System.Data;
using System.Data.SqlClient;
using TravelPlans.Data;

namespace TravelPlans.Pages.Authentication
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            string email = txtRegEmail.Text.Trim().ToLower();
            string phone = txtPhone.Text.Trim();
            string pass = txtRegPassword.Text.Trim();
            string country = ddlCountry.SelectedItem != null ? ddlCountry.SelectedItem.Text : "India";

            try
            {
                // Check if email already registered
                DataRow existing = DbHelper.GetDataRow("SELECT UserId FROM Users WHERE LOWER(Email) = LOWER(@Email)",
                    new SqlParameter("@Email", email));

                if (existing != null)
                {
                    phRegMessage.Visible = true;
                    litRegMessage.Text = "✕ An account with this email address already exists. Please sign in.";
                    return;
                }

                string sql = @"
                    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
                    VALUES (1, @First, @Last, @Email, @Phone, @Pass, @Country, 1, GETUTCDATE());
                    SELECT SCOPE_IDENTITY();";

                object newId = DbHelper.ExecuteScalar(sql,
                    new SqlParameter("@First", first),
                    new SqlParameter("@Last", last),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Phone", phone),
                    new SqlParameter("@Pass", pass),
                    new SqlParameter("@Country", country)
                );

                string fullName = first + " " + last;
                Session["UserId"] = newId;
                Session["UserEmail"] = email;
                Session["DemoUser"] = fullName;
                Session["RoleId"] = 1;

                Response.Redirect("~/Pages/User/Dashboard.aspx");
            }
            catch (Exception ex)
            {
                phRegMessage.Visible = true;
                litRegMessage.Text = "✕ Registration error: " + ex.Message;
            }
        }
    }
}
