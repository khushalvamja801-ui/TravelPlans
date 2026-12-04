<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MyBookings.aspx.cs" Inherits="TravelPlans.Pages.User.MyBookings" MasterPageFile="~/Site.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    My Bookings – Travel Plans
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-banner" style="padding:2rem 0;">
        <div class="container">
            <h1 class="page-banner-title" style="font-size:1.5rem;">My Bookings</h1>
        </div>
    </div>

    <section class="section section-alt">
        <div class="container">
            <div class="dashboard-layout">

                <!-- Sidebar -->
                <aside class="dash-sidebar">
                    <div class="dash-user">
                        <div class="dash-avatar">👤</div>
                        <div class="dash-username"><asp:Literal ID="litSidebarName" runat="server">Khushal Vamja</asp:Literal></div>
                        <div class="dash-email"><asp:Literal ID="litSidebarEmail" runat="server">vamja801@gmail.com</asp:Literal></div>
                    </div>
                    <nav class="dash-nav">
                        <a href="<%= ResolveUrl("~/Pages/User/Dashboard.aspx") %>" class="dash-nav-item"><span class="icon">📊</span> Dashboard</a>
                        <a href="<%= ResolveUrl("~/Pages/User/MyBookings.aspx") %>" class="dash-nav-item active" aria-current="page"><span class="icon">📅</span> My Bookings</a>
                        <a href="<%= ResolveUrl("~/Pages/User/SavedTours.aspx") %>" class="dash-nav-item"><span class="icon">❤️</span> Saved Tours</a>
                        <hr class="divider" style="margin:0.5rem;" />
                        <a href="<%= ResolveUrl("~/Pages/Authentication/SignIn.aspx?logout=1") %>" class="dash-nav-item"><span class="icon">🚪</span> Sign Out</a>
                    </nav>
                </aside>

                <!-- Main -->
                <div>
                    <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:1.5rem;">
                        <h2 style="font-family:var(--font-primary);font-size:1.4rem;font-weight:700;">All Bookings</h2>
                        <span class="text-sm text-muted"><asp:Literal ID="litBookingCount" runat="server">0</asp:Literal> total bookings</span>
                    </div>

                    <!-- Feedback message -->
                    <asp:PlaceHolder ID="phMessage" runat="server" Visible="false">
                        <div id="pnlAlert" runat="server" class="alert alert-success" style="margin-bottom:1.5rem;">
                            <asp:Literal ID="litMessage" runat="server" />
                        </div>
                    </asp:PlaceHolder>

                    <asp:Repeater ID="rptUserBookings" runat="server" OnItemCommand="rptUserBookings_ItemCommand">
                        <ItemTemplate>
                            <div class="booking-list-item" id='bk_<%# Eval("BookingId") %>'>
                                <div class="booking-item-header">
                                    <span class="booking-id"># <%# Eval("BookingRef") %></span>
                                    <span class='status-badge status-<%# Eval("Status").ToString().ToLower() %>'>
                                        <%# GetStatusBadge(Eval("Status").ToString()) %>
                                    </span>
                                </div>
                                <div class="booking-item-body">
                                    <img src='<%# ResolveUrl(Eval("HeroImagePath") != null && !string.IsNullOrEmpty(Eval("HeroImagePath").ToString()) ? Eval("HeroImagePath").ToString() : "~/Assets/Images/image16.png") %>'
                                         class="booking-tour-img" alt='<%# Eval("Title") %>' />
                                    <div class="booking-tour-info">
                                        <div class="booking-tour-name"><%# Eval("Title") %></div>
                                        <div class="booking-tour-meta">
                                            <span>📅 <%# Convert.ToDateTime(Eval("TravelDate")).ToString("yyyy-MM-dd") %></span>
                                            <span>👥 <%# Eval("Pax") %> travellers</span>
                                            <span>📍 <%# Eval("DestinationName") %></span>
                                        </div>
                                    </div>
                                    <div class="booking-actions">
                                        <div class="booking-amount">₹<%# Convert.ToDecimal(Eval("TotalAmount")).ToString("N0") %></div>
                                        <a href='<%# ResolveUrl("~/Pages/Tours/TourDetail.aspx?id=" + Eval("PackageId")) %>' class="btn btn-secondary btn-sm">View Tour</a>
                                        <asp:LinkButton ID="btnCancelBooking" runat="server" CommandName="CancelBooking" CommandArgument='<%# Eval("BookingId") %>'
                                            CssClass="btn btn-danger btn-sm" Visible='<%# Eval("Status").ToString() != "Cancelled" %>'
                                            OnClientClick="return confirm('Are you sure you want to cancel this booking?');">Cancel</asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                </div>
            </div>
        </div>
    </section>

</asp:Content>
