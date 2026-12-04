using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using TravelPlans.Data;

namespace TravelPlans.Pages.Admin
{
    public partial class Users : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStats();
                LoadUsers();
            }
        }

        private void LoadStats()
        {
            try
            {
                // Total & active users
                DataTable dt = DbHelper.ExecuteQuery(@"
                    SELECT 
                        COUNT(*) AS TotalUsers,
                        ISNULL(SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END), 0) AS ActiveUsers
                    FROM Users");

                int total = 0, active = 0;
                if (dt.Rows.Count > 0)
                {
                    total = Convert.ToInt32(dt.Rows[0]["TotalUsers"]);
                    active = Convert.ToInt32(dt.Rows[0]["ActiveUsers"]);
                }

                litTotalUsers.Text = total.ToString();
                litActiveUsers.Text = active.ToString();

                // Total spent & avg bookings
                DataTable dtSpent = DbHelper.ExecuteQuery(@"
                    SELECT 
                        ISNULL(SUM(TotalAmount), 0) AS TotalSpent,
                        COUNT(*) AS TotalBookings
                    FROM Bookings
                    WHERE Status != 'Cancelled'");

                decimal totalSpent = 0;
                int totalBookings = 0;
                if (dtSpent.Rows.Count > 0)
                {
                    totalSpent = Convert.ToDecimal(dtSpent.Rows[0]["TotalSpent"]);
                    totalBookings = Convert.ToInt32(dtSpent.Rows[0]["TotalBookings"]);
                }

                // Format total spent (e.g. ₹33.5L or ₹33,50,000)
                if (totalSpent >= 100000)
                {
                    litTotalSpent.Text = "₹" + (totalSpent / 100000m).ToString("0.1") + "L";
                }
                else
                {
                    litTotalSpent.Text = "₹" + totalSpent.ToString("N0");
                }

                decimal avg = total > 0 ? Math.Round((decimal)totalBookings / total, 1) : 0m;
                litAvgBookings.Text = avg.ToString("0.0");
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading user stats: " + ex.Message, false);
            }
        }

        private void LoadUsers()
        {
            try
            {
                string sql = @"
                    SELECT u.UserId, u.RoleId, u.FirstName, u.LastName, u.Email, u.Country, u.IsActive, u.JoinedAt,
                           COUNT(b.BookingId) AS BookingCount,
                           ISNULL(SUM(CASE WHEN b.Status != 'Cancelled' THEN b.TotalAmount ELSE 0 END), 0) AS TotalSpent
                    FROM Users u
                    LEFT JOIN Bookings b ON u.UserId = b.UserId
                    GROUP BY u.UserId, u.RoleId, u.FirstName, u.LastName, u.Email, u.Country, u.IsActive, u.JoinedAt
                    ORDER BY u.UserId DESC";

                DataTable dt = DbHelper.ExecuteQuery(sql);
                rptUsers.DataSource = dt;
                rptUsers.DataBind();
                litUserCount.Text = dt.Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading users: " + ex.Message, false);
            }
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditUser")
            {
                LoadUserForEdit(userId);
            }
            else if (e.CommandName == "DeleteUser")
            {
                DeleteUser(userId);
            }
        }

        private void LoadUserForEdit(int userId)
        {
            try
            {
                string sql = "SELECT * FROM Users WHERE UserId = @Id";
                DataRow row = DbHelper.GetDataRow(sql, new SqlParameter("@Id", userId));
                if (row != null)
                {
                    hfEditUserId.Value = userId.ToString();
                    txtEditFirst.Text = row["FirstName"].ToString();
                    txtEditLast.Text = row["LastName"].ToString();
                    txtEditEmail.Text = row["Email"].ToString();
                    txtEditCountry.Text = row["Country"] != DBNull.Value ? row["Country"].ToString() : "";
                    ddlEditRole.SelectedValue = row["RoleId"].ToString();
                    ddlEditStatus.SelectedValue = Convert.ToBoolean(row["IsActive"]) ? "1" : "0";

                    ScriptManager.RegisterStartupScript(this, GetType(), "OpenEditUserModal",
                        "document.getElementById('editUserModal').classList.add('open');", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error retrieving user: " + ex.Message, false);
            }
        }

        protected void btnSaveUser_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                string first = txtAddFirst.Text.Trim();
                string last = txtAddLast.Text.Trim();
                string email = txtAddEmail.Text.Trim().ToLower();
                string pass = txtAddPassword.Text.Trim();
                string country = txtAddCountry.Text.Trim();
                string phone = txtAddPhone.Text.Trim();
                int roleId = Convert.ToInt32(ddlAddRole.SelectedValue);
                bool isActive = ddlAddStatus.SelectedValue == "1";

                // Check email uniqueness
                DataRow existing = DbHelper.GetDataRow("SELECT UserId FROM Users WHERE Email = @Email", new SqlParameter("@Email", email));
                if (existing != null)
                {
                    ShowMessage("A user with email " + email + " already exists.", false);
                    return;
                }

                string sql = @"
                    INSERT INTO Users (RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Country, IsActive, JoinedAt)
                    VALUES (@RoleId, @First, @Last, @Email, @Phone, @Pass, @Country, @IsActive, GETUTCDATE())";

                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@RoleId", roleId),
                    new SqlParameter("@First", first),
                    new SqlParameter("@Last", last),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone),
                    new SqlParameter("@Pass", pass),
                    new SqlParameter("@Country", string.IsNullOrEmpty(country) ? (object)DBNull.Value : country),
                    new SqlParameter("@IsActive", isActive)
                );

                ShowMessage("User " + first + " " + last + " created successfully!", true);
                ClearAddForm();
                LoadStats();
                LoadUsers();
            }
            catch (Exception ex)
            {
                ShowMessage("Error creating user: " + ex.Message, false);
            }
        }

        protected void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int userId = Convert.ToInt32(hfEditUserId.Value);
                string first = txtEditFirst.Text.Trim();
                string last = txtEditLast.Text.Trim();
                string email = txtEditEmail.Text.Trim().ToLower();
                string country = txtEditCountry.Text.Trim();
                int roleId = Convert.ToInt32(ddlEditRole.SelectedValue);
                bool isActive = ddlEditStatus.SelectedValue == "1";

                // Check email uniqueness for other users
                DataRow existing = DbHelper.GetDataRow("SELECT UserId FROM Users WHERE Email = @Email AND UserId != @Id",
                    new SqlParameter("@Email", email), new SqlParameter("@Id", userId));
                if (existing != null)
                {
                    ShowMessage("Another user with email " + email + " already exists.", false);
                    return;
                }

                string sql = @"
                    UPDATE Users
                    SET FirstName = @First,
                        LastName = @Last,
                        Email = @Email,
                        Country = @Country,
                        RoleId = @RoleId,
                        IsActive = @IsActive
                    WHERE UserId = @Id";

                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@Id", userId),
                    new SqlParameter("@First", first),
                    new SqlParameter("@Last", last),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Country", string.IsNullOrEmpty(country) ? (object)DBNull.Value : country),
                    new SqlParameter("@RoleId", roleId),
                    new SqlParameter("@IsActive", isActive)
                );

                ShowMessage("User " + first + " " + last + " updated successfully!", true);
                LoadStats();
                LoadUsers();
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating user: " + ex.Message, false);
            }
        }

        private void DeleteUser(int userId)
        {
            try
            {
                // Delete dependent rows
                DbHelper.ExecuteNonQuery("DELETE FROM SavedTours WHERE UserId = @Id", new SqlParameter("@Id", userId));
                DbHelper.ExecuteNonQuery("DELETE FROM Reviews WHERE UserId = @Id", new SqlParameter("@Id", userId));
                DbHelper.ExecuteNonQuery("DELETE FROM BookingGuests WHERE BookingId IN (SELECT BookingId FROM Bookings WHERE UserId = @Id)", new SqlParameter("@Id", userId));
                DbHelper.ExecuteNonQuery("DELETE FROM Payments WHERE BookingId IN (SELECT BookingId FROM Bookings WHERE UserId = @Id)", new SqlParameter("@Id", userId));
                DbHelper.ExecuteNonQuery("DELETE FROM Bookings WHERE UserId = @Id", new SqlParameter("@Id", userId));
                DbHelper.ExecuteNonQuery("DELETE FROM Users WHERE UserId = @Id", new SqlParameter("@Id", userId));

                ShowMessage("User deleted successfully!", true);
                LoadStats();
                LoadUsers();
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting user: " + ex.Message, false);
            }
        }

        private void ClearAddForm()
        {
            txtAddFirst.Text = "";
            txtAddLast.Text = "";
            txtAddEmail.Text = "";
            txtAddPassword.Text = "";
            txtAddCountry.Text = "";
            txtAddPhone.Text = "";
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            phMessage.Visible = true;
            litMessage.Text = (isSuccess ? "✓ " : "✕ ") + System.Web.HttpUtility.HtmlEncode(message);
            pnlAlert.Attributes["class"] = isSuccess ? "alert alert-success" : "alert alert-error";
        }
    }
}
