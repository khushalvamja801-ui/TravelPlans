<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="TravelPlans.Pages.User.Dashboard" MasterPageFile="~/Site.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    My Dashboard – Travel Plans
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-banner" style="padding:2rem 0;">
        <div class="container">
            <h1 class="page-banner-title" style="font-size:1.5rem;">My Travel Dashboard</h1>
        </div>
    </div>

    <section class="section section-alt">
        <div class="container">
            <div class="dashboard-layout">

                <!-- ===== SIDEBAR ===== -->
                <aside class="dash-sidebar" aria-label="User Navigation">
                    <div class="dash-user">
                        <div class="dash-avatar" aria-hidden="true">👤</div>
                        <div class="dash-username"><asp:Literal ID="litSidebarName" runat="server">Khushal Vamja</asp:Literal></div>
                        <div class="dash-email"><asp:Literal ID="litSidebarEmail" runat="server">vamja801@gmail.com</asp:Literal></div>
                    </div>
                    <nav class="dash-nav">
                        <a href="<%= ResolveUrl("~/Pages/User/Dashboard.aspx") %>" class="dash-nav-item active" aria-current="page">
                            <span class="icon">📊</span> Dashboard
                        </a>
                        <a href="<%= ResolveUrl("~/Pages/User/MyBookings.aspx") %>" class="dash-nav-item">
                            <span class="icon">📅</span> My Bookings
                        </a>
                        <a href="<%= ResolveUrl("~/Pages/User/SavedTours.aspx") %>" class="dash-nav-item">
                            <span class="icon">❤️</span> Saved Tours
                        </a>
                        <hr class="divider" style="margin:0.5rem 0.5rem;" />
                        <a href="<%= ResolveUrl("~/Pages/Authentication/SignIn.aspx?logout=1") %>" class="dash-nav-item">
                            <span class="icon">🚪</span> Sign Out
                        </a>
                    </nav>
                </aside>

                <!-- ===== MAIN CONTENT ===== -->
                <div>
                    <!-- Welcome Banner -->
                    <div class="welcome-banner">
                        <div style="position:relative;z-index:1;">
                            <div class="welcome-banner-title">Welcome back, <asp:Literal ID="litWelcomeName" runat="server">Khushal</asp:Literal>! 👋</div>
                            <div class="welcome-banner-sub">Here is an overview of your travel activity</div>
                        </div>
                    </div>

                    <!-- Stats -->
                    <div class="dashboard-stats" style="margin-bottom:1.5rem;">
                        <div class="stat-card">
                            <div class="stat-icon stat-icon-blue" aria-hidden="true">✈</div>
                            <div class="stat-info">
                                <div class="stat-label">Total Trips</div>
                                <div class="stat-value"><asp:Literal ID="litUserTrips" runat="server">0</asp:Literal></div>
                            </div>
                        </div>
                        <div class="stat-card">
                            <div class="stat-icon stat-icon-green" aria-hidden="true">💰</div>
                            <div class="stat-info">
                                <div class="stat-label">Total Spent</div>
                                <div class="stat-value"><asp:Literal ID="litUserSpent" runat="server">₹0</asp:Literal></div>
                            </div>
                        </div>
                        <div class="stat-card">
                            <div class="stat-icon stat-icon-amber" aria-hidden="true">❤️</div>
                            <div class="stat-info">
                                <div class="stat-label">Saved Tours</div>
                                <div class="stat-value"><asp:Literal ID="litUserSaved" runat="server">0</asp:Literal></div>
                            </div>
                        </div>
                        <div class="stat-card">
                            <div class="stat-icon stat-icon-purple" aria-hidden="true">📅</div>
                            <div class="stat-info">
                                <div class="stat-label">Upcoming</div>
                                <div class="stat-value"><asp:Literal ID="litUserUpcoming" runat="server">0</asp:Literal></div>
                            </div>
                        </div>
                    </div>

                    <!-- Upcoming Trips -->
                    <div class="card mb-6">
                        <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:1rem;">
                            <h2 style="font-family:var(--font-primary);font-size:1.1rem;font-weight:700;">✈ Upcoming Trips</h2>
                            <a href="<%= ResolveUrl("~/Pages/User/MyBookings.aspx") %>" class="btn btn-secondary btn-sm">View All</a>
                        </div>

                        <asp:Repeater ID="rptUpcomingTrips" runat="server">
                            <ItemTemplate>
                                <div class="trip-card">
                                    <img src='<%# ResolveUrl(Eval("HeroImagePath") != null && !string.IsNullOrEmpty(Eval("HeroImagePath").ToString()) ? Eval("HeroImagePath").ToString() : "~/Assets/Images/image16.png") %>'
                                         class="trip-card-img" alt='<%# Eval("Title") %>' />
                                    <div class="trip-card-info">
                                        <div class="trip-card-title"><%# Eval("Title") %></div>
                                        <div class="trip-card-meta">
                                            <span>📅 <%# Convert.ToDateTime(Eval("TravelDate")).ToString("yyyy-MM-dd") %></span>
                                            <span>👥 <%# Eval("Pax") %> Travellers</span>
                                            <span>💰 ₹<%# Convert.ToDecimal(Eval("TotalAmount")).ToString("N0") %></span>
                                        </div>
                                    </div>
                                    <span class='status-badge status-<%# Eval("Status").ToString().ToLower() %>'>
                                        <%# GetStatusBadge(Eval("Status").ToString()) %>
                                    </span>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <!-- Saved Tours -->
                    <div class="card">
                        <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:1rem;">
                            <h2 style="font-family:var(--font-primary);font-size:1.1rem;font-weight:700;">❤️ Saved Tours</h2>
                            <a href="<%= ResolveUrl("~/Pages/User/SavedTours.aspx") %>" class="btn btn-secondary btn-sm">View All</a>
                        </div>
                        <div style="display:grid;grid-template-columns:repeat(auto-fill, minmax(180px, 1fr));gap:1rem;">
                            <asp:Repeater ID="rptSavedPreview" runat="server">
                                <ItemTemplate>
                                    <div style="border-radius:0.75rem;overflow:hidden;border:1px solid var(--color-border-light);">
                                        <img src='<%# ResolveUrl(Eval("HeroImagePath") != null && !string.IsNullOrEmpty(Eval("HeroImagePath").ToString()) ? Eval("HeroImagePath").ToString() : "~/Assets/Images/image16.png") %>'
                                             alt='<%# Eval("Title") %>' style="width:100%;height:100px;object-fit:cover;" />
                                        <div style="padding:0.75rem;">
                                            <div style="font-weight:700;font-size:0.85rem;"><%# Eval("Title") %></div>
                                            <div style="font-size:0.75rem;color:var(--color-primary);font-weight:600;">₹<%# Convert.ToDecimal(Eval("BasePrice")).ToString("N0") %></div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>

                </div><!-- /main -->
            </div><!-- /dashboard-layout -->
        </div>
    </section>

</asp:Content>
