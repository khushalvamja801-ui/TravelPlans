<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SavedTours.aspx.cs" Inherits="TravelPlans.Pages.User.SavedTours" MasterPageFile="~/Site.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Saved Tours – Travel Plans
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-banner" style="padding:2rem 0;">
        <div class="container">
            <h1 class="page-banner-title" style="font-size:1.5rem;">Saved Tours / Wishlist</h1>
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
                        <a href="<%= ResolveUrl("~/Pages/User/MyBookings.aspx") %>" class="dash-nav-item"><span class="icon">📅</span> My Bookings</a>
                        <a href="<%= ResolveUrl("~/Pages/User/SavedTours.aspx") %>" class="dash-nav-item active" aria-current="page"><span class="icon">❤️</span> Saved Tours</a>
                        <hr class="divider" style="margin:0.5rem;" />
                        <a href="<%= ResolveUrl("~/Pages/Authentication/SignIn.aspx?logout=1") %>" class="dash-nav-item"><span class="icon">🚪</span> Sign Out</a>
                    </nav>
                </aside>

                <!-- Main -->
                <div>
                    <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:1.5rem;">
                        <h2 style="font-family:var(--font-primary);font-size:1.4rem;font-weight:700;">❤️ Saved Tours</h2>
                        <span class="text-sm text-muted"><asp:Literal ID="litSavedCount" runat="server">0</asp:Literal> saved tours</span>
                    </div>

                    <!-- Feedback message -->
                    <asp:PlaceHolder ID="phMessage" runat="server" Visible="false">
                        <div id="pnlAlert" runat="server" class="alert alert-success" style="margin-bottom:1.5rem;">
                            <asp:Literal ID="litMessage" runat="server" />
                        </div>
                    </asp:PlaceHolder>

                    <div class="saved-tours-grid">
                        <asp:Repeater ID="rptSavedTours" runat="server" OnItemCommand="rptSavedTours_ItemCommand">
                            <ItemTemplate>
                                <div class="saved-tour-card">
                                    <div class="saved-tour-img">
                                        <img src='<%# ResolveUrl(Eval("HeroImagePath") != null && !string.IsNullOrEmpty(Eval("HeroImagePath").ToString()) ? Eval("HeroImagePath").ToString() : "~/Assets/Images/image16.png") %>'
                                             alt='<%# Eval("Title") %>' loading="lazy" />
                                        <asp:LinkButton ID="btnRemoveSaved" runat="server" CommandName="RemoveSaved" CommandArgument='<%# Eval("SavedId") %>'
                                            CssClass="saved-heart active" ToolTip="Remove from wishlist"
                                            OnClientClick="return confirm('Remove this tour from your saved wishlist?');">❤️</asp:LinkButton>
                                    </div>
                                    <div class="saved-tour-body">
                                        <div class="tour-card-dest">📍 <%# Eval("DestinationName") %>, <%# Eval("Country") %></div>
                                        <h3 class="tour-card-title"><%# Eval("Title") %></h3>
                                        <div class="tour-card-meta">
                                            <span class="tour-meta-item">⏱ <%# Eval("DurationDays") %> D / <%# Eval("DurationNights") %> N</span>
                                            <span class="tour-meta-item">⭐ 4.8</span>
                                        </div>
                                        <div class="tour-card-footer">
                                            <div class="tour-price-block">
                                                <span class="tour-price-main">₹<%# Convert.ToDecimal(Eval("BasePrice")).ToString("N0") %></span>
                                                <%# Convert.ToDecimal(Eval("DiscountPercent")) > 0 ? "<span class=\"tour-price-discount\">✓ " + Convert.ToDecimal(Eval("DiscountPercent")).ToString("0") + "% off</span>" : "" %>
                                            </div>
                                            <a href='<%# ResolveUrl("~/Pages/Booking/BookingWizard.aspx?id=" + Eval("PackageId")) %>' class="btn btn-primary btn-sm">Book</a>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                </div>
            </div>
        </div>
    </section>

</asp:Content>
