<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="TravelPlans.Pages.Admin.Dashboard" MasterPageFile="~/Admin.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">Admin Dashboard – Travel Plans</asp:Content>
<asp:Content ID="PageTitle" ContentPlaceHolderID="PageTitle" runat="server">Dashboard</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Page Header -->
    <div class="admin-page-header">
        <div>
            <div class="admin-page-title">Dashboard</div>
            <div class="admin-page-sub">Welcome back, Admin! Here's what's happening today.</div>
        </div>
        <div style="font-size:0.8rem;color:var(--color-text-muted);">
            📅 <asp:Literal ID="litCurrentDate" runat="server" />
        </div>
    </div>

    <!-- Stats Grid -->
    <div class="admin-stats-grid" role="list">
        <div class="stat-card" role="listitem">
            <div class="stat-icon stat-icon-green" aria-hidden="true">💰</div>
            <div class="stat-info">
                <div class="stat-label">Total Revenue</div>
                <div class="stat-value"><asp:Literal ID="litRevenue" runat="server">₹0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card" role="listitem">
            <div class="stat-icon stat-icon-blue" aria-hidden="true">✅</div>
            <div class="stat-info">
                <div class="stat-label">Confirmed</div>
                <div class="stat-value"><asp:Literal ID="litConfirmed" runat="server">0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card" role="listitem">
            <div class="stat-icon stat-icon-purple" aria-hidden="true">🗺</div>
            <div class="stat-info">
                <div class="stat-label">Packages</div>
                <div class="stat-value"><asp:Literal ID="litPackages" runat="server">0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card" role="listitem">
            <div class="stat-icon stat-icon-amber" aria-hidden="true">👥</div>
            <div class="stat-info">
                <div class="stat-label">Users</div>
                <div class="stat-value"><asp:Literal ID="litUsers" runat="server">0</asp:Literal></div>
            </div>
        </div>
    </div>

    <!-- Recent Bookings -->
    <div class="admin-card">
        <div class="admin-card-header">
            <div class="admin-card-title">📋 Recent Bookings</div>
            <a href="<%= ResolveUrl("~/Pages/Admin/Bookings.aspx") %>" class="btn btn-secondary btn-sm">View All</a>
        </div>
        <div class="table-wrapper" style="border:none;box-shadow:none;border-radius:0;">
            <table class="data-table" role="grid" aria-label="Recent Bookings">
                <thead>
                    <tr>
                        <th scope="col">ID</th>
                        <th scope="col">Guest</th>
                        <th scope="col">Tour</th>
                        <th scope="col">Date</th>
                        <th scope="col">Amount</th>
                        <th scope="col">Status</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptRecentBookings" runat="server">
                        <ItemTemplate>
                            <tr class="admin-table-row">
                                <td data-label="ID"><span class="booking-id">#<%# Eval("BookingRef") %></span></td>
                                <td data-label="Guest"><%# Eval("GuestName") %></td>
                                <td data-label="Tour"><%# Eval("TourTitle") %></td>
                                <td data-label="Date"><%# Convert.ToDateTime(Eval("TravelDate")).ToString("yyyy-MM-dd") %></td>
                                <td data-label="Amount" style="font-weight:700;">₹<%# Convert.ToDecimal(Eval("TotalAmount")).ToString("N0") %></td>
                                <td data-label="Status">
                                    <span class='status-badge status-<%# Eval("Status").ToString().ToLower() %>'>
                                        <%# GetStatusBadgeText(Eval("Status").ToString()) %>
                                    </span>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>

</asp:Content>
