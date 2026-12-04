<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="TravelPlans.Pages.Admin.Users" MasterPageFile="~/Admin.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">Admin Users – Travel Plans</asp:Content>
<asp:Content ID="PageTitle" ContentPlaceHolderID="PageTitle" runat="server">Manage Users</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="admin-page-header">
        <div>
            <div class="admin-page-title">Users</div>
            <div class="admin-page-sub">Manage all registered users on the platform.</div>
        </div>
        <button type="button" class="btn btn-primary" data-open-modal="addUserModal">+ Add User</button>
    </div>

    <!-- Feedback Message -->
    <asp:PlaceHolder ID="phMessage" runat="server" Visible="false">
        <div id="pnlAlert" runat="server" class="alert alert-success" style="margin-bottom:1.5rem;display:flex;align-items:center;gap:0.75rem;">
            <asp:Literal ID="litMessage" runat="server" />
        </div>
    </asp:PlaceHolder>

    <!-- User Stats -->
    <div class="user-stats-grid" style="margin-bottom:1.5rem;">
        <div class="stat-card">
            <div class="stat-icon stat-icon-blue">👥</div>
            <div class="stat-info">
                <div class="stat-label">Total Users</div>
                <div class="stat-value"><asp:Literal ID="litTotalUsers" runat="server">0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card">
            <div class="stat-icon stat-icon-green">✅</div>
            <div class="stat-info">
                <div class="stat-label">Active</div>
                <div class="stat-value"><asp:Literal ID="litActiveUsers" runat="server">0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card">
            <div class="stat-icon stat-icon-amber">💰</div>
            <div class="stat-info">
                <div class="stat-label">Total Spent</div>
                <div class="stat-value"><asp:Literal ID="litTotalSpent" runat="server">₹0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card">
            <div class="stat-icon stat-icon-purple">📊</div>
            <div class="stat-info">
                <div class="stat-label">Avg Bookings</div>
                <div class="stat-value"><asp:Literal ID="litAvgBookings" runat="server">0.0</asp:Literal></div>
            </div>
        </div>
    </div>

    <!-- Search -->
    <div style="margin-bottom:1.25rem;">
        <div class="search-input-wrap">
            <span class="search-icon">🔍</span>
            <input type="text" id="adminSearch" class="search-input" placeholder="Search users by name or email…" aria-label="Search users" />
        </div>
    </div>

    <div class="admin-card">
        <div class="admin-card-header">
            <div class="admin-card-title">👤 All Users (<asp:Literal ID="litUserCount" runat="server">0</asp:Literal>)</div>
        </div>
        <div class="table-wrapper" style="border:none;box-shadow:none;border-radius:0;">
            <table class="data-table mobile-card-table" role="grid" aria-label="Users Table">
                <thead>
                    <tr>
                        <th scope="col">USER</th>
                        <th scope="col">COUNTRY</th>
                        <th scope="col">BOOKINGS</th>
                        <th scope="col">SPENT</th>
                        <th scope="col">JOINED</th>
                        <th scope="col">STATUS</th>
                        <th scope="col">ACTIONS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                        <ItemTemplate>
                            <tr class="admin-table-row">
                                <td data-label="User">
                                    <div style="font-weight:700;"><%# Eval("FirstName") %> <%# Eval("LastName") %></div>
                                    <div style="font-size:0.72rem;color:var(--color-text-muted);"><%# Eval("Email") %></div>
                                </td>
                                <td data-label="Country"><%# Eval("Country") != DBNull.Value ? Eval("Country") : "—" %></td>
                                <td data-label="Bookings" style="font-weight:600;"><%# Eval("BookingCount") %></td>
                                <td data-label="Spent" style="font-weight:700;color:var(--color-primary);">₹<%# Convert.ToDecimal(Eval("TotalSpent")).ToString("N0") %></td>
                                <td data-label="Joined"><%# Convert.ToDateTime(Eval("JoinedAt")).ToString("yyyy-MM-dd") %></td>
                                <td data-label="Status">
                                    <span class='status-badge <%# Convert.ToBoolean(Eval("IsActive")) ? "status-active" : "status-inactive" %>'>
                                        <%# Convert.ToBoolean(Eval("IsActive")) ? "● Active" : "● Inactive" %>
                                    </span>
                                </td>
                                <td data-label="Actions">
                                    <div class="tbl-actions">
                                        <asp:LinkButton ID="btnEditUser" runat="server" CommandName="EditUser" CommandArgument='<%# Eval("UserId") %>'
                                            CssClass="btn-icon btn-icon-edit" ToolTip="Edit User" CausesValidation="false">✏️</asp:LinkButton>
                                        <asp:LinkButton ID="btnDeleteUser" runat="server" CommandName="DeleteUser" CommandArgument='<%# Eval("UserId") %>'
                                            CssClass="btn-icon btn-icon-delete" ToolTip="Delete User" CausesValidation="false"
                                            OnClientClick="return confirm('Are you sure you want to delete this user?');">🗑</asp:LinkButton>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>

    <!-- Add User Modal -->
    <div id="addUserModal" class="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="addUserTitle">
        <div class="modal pkg-modal" style="max-width:540px;">
            <div class="modal-header">
                <h2 class="modal-title" id="addUserTitle">➕ Add New User</h2>
                <button type="button" class="modal-close" data-close-modal aria-label="Close">✕</button>
            </div>
            <asp:ValidationSummary ID="vsAddUser" runat="server" ValidationGroup="AddUser"
                CssClass="alert alert-error" ForeColor="#e02424" HeaderText="Please fix the following:" />
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">FIRST NAME</label>
                    <asp:TextBox ID="txtAddFirst" runat="server" CssClass="form-control" placeholder="John" />
                    <asp:RequiredFieldValidator ID="rfvAddFirst" runat="server" ControlToValidate="txtAddFirst"
                        ValidationGroup="AddUser" ErrorMessage="First name is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
                <div class="form-group">
                    <label class="form-label">LAST NAME</label>
                    <asp:TextBox ID="txtAddLast" runat="server" CssClass="form-control" placeholder="Doe" />
                    <asp:RequiredFieldValidator ID="rfvAddLast" runat="server" ControlToValidate="txtAddLast"
                        ValidationGroup="AddUser" ErrorMessage="Last name is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">EMAIL ADDRESS</label>
                    <asp:TextBox ID="txtAddEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="john@example.com" />
                    <asp:RequiredFieldValidator ID="rfvAddEmail" runat="server" ControlToValidate="txtAddEmail"
                        ValidationGroup="AddUser" ErrorMessage="Email is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
                <div class="form-group">
                    <label class="form-label">PASSWORD</label>
                    <asp:TextBox ID="txtAddPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="••••••••" />
                    <asp:RequiredFieldValidator ID="rfvAddPassword" runat="server" ControlToValidate="txtAddPassword"
                        ValidationGroup="AddUser" ErrorMessage="Password is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">COUNTRY</label>
                    <asp:TextBox ID="txtAddCountry" runat="server" CssClass="form-control" placeholder="e.g. India" />
                </div>
                <div class="form-group">
                    <label class="form-label">PHONE NUMBER</label>
                    <asp:TextBox ID="txtAddPhone" runat="server" CssClass="form-control" placeholder="+91 98765 43210" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">ROLE</label>
                    <asp:DropDownList ID="ddlAddRole" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Standard User" Value="1" />
                        <asp:ListItem Text="Administrator" Value="2" />
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <label class="form-label">STATUS</label>
                    <asp:DropDownList ID="ddlAddStatus" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Active" Value="1" />
                        <asp:ListItem Text="Inactive" Value="0" />
                    </asp:DropDownList>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-close-modal>Cancel</button>
                <asp:Button ID="btnSaveUser" runat="server" Text="Save User" CssClass="btn btn-primary"
                    OnClick="btnSaveUser_Click" ValidationGroup="AddUser" />
            </div>
        </div>
    </div>

    <!-- Edit User Modal -->
    <div id="editUserModal" class="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="editUserTitle">
        <div class="modal pkg-modal" style="max-width:540px;">
            <div class="modal-header">
                <h2 class="modal-title" id="editUserTitle">✏️ Edit User</h2>
                <button type="button" class="modal-close" data-close-modal aria-label="Close">✕</button>
            </div>
            <asp:HiddenField ID="hfEditUserId" runat="server" />
            <asp:ValidationSummary ID="vsEditUser" runat="server" ValidationGroup="EditUser"
                CssClass="alert alert-error" ForeColor="#e02424" HeaderText="Please fix the following:" />
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">FIRST NAME</label>
                    <asp:TextBox ID="txtEditFirst" runat="server" CssClass="form-control" />
                    <asp:RequiredFieldValidator ID="rfvEditFirst" runat="server" ControlToValidate="txtEditFirst"
                        ValidationGroup="EditUser" ErrorMessage="First name is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
                <div class="form-group">
                    <label class="form-label">LAST NAME</label>
                    <asp:TextBox ID="txtEditLast" runat="server" CssClass="form-control" />
                    <asp:RequiredFieldValidator ID="rfvEditLast" runat="server" ControlToValidate="txtEditLast"
                        ValidationGroup="EditUser" ErrorMessage="Last name is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">EMAIL ADDRESS</label>
                    <asp:TextBox ID="txtEditEmail" runat="server" CssClass="form-control" TextMode="Email" />
                    <asp:RequiredFieldValidator ID="rfvEditEmail" runat="server" ControlToValidate="txtEditEmail"
                        ValidationGroup="EditUser" ErrorMessage="Email is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
                <div class="form-group">
                    <label class="form-label">COUNTRY</label>
                    <asp:TextBox ID="txtEditCountry" runat="server" CssClass="form-control" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">ROLE</label>
                    <asp:DropDownList ID="ddlEditRole" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Standard User" Value="1" />
                        <asp:ListItem Text="Administrator" Value="2" />
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <label class="form-label">STATUS</label>
                    <asp:DropDownList ID="ddlEditStatus" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Active" Value="1" />
                        <asp:ListItem Text="Inactive" Value="0" />
                    </asp:DropDownList>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-close-modal>Cancel</button>
                <asp:Button ID="btnUpdateUser" runat="server" Text="Update User" CssClass="btn btn-primary"
                    OnClick="btnUpdateUser_Click" ValidationGroup="EditUser" />
            </div>
        </div>
    </div>

</asp:Content>
