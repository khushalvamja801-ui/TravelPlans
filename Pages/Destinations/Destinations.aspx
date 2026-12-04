<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Destinations.aspx.cs" Inherits="TravelPlans.Pages.Destinations.Destinations" MasterPageFile="~/Site.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Destinations – Travel Plans
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Page Banner -->
    <div class="page-banner">
        <div class="container">
            <div class="section-label" style="color:var(--color-accent-light);justify-content:center;">🌍 EXPLORE THE WORLD</div>
            <h1 class="page-banner-title">Popular Destinations</h1>
            <p class="page-banner-sub">Discover breathtaking destinations handpicked by our travel experts.</p>
        </div>
    </div>

    <section class="section section-alt">
        <div class="container">

            <div class="dest-page-grid">
                <asp:Repeater ID="rptDestinations" runat="server">
                    <ItemTemplate>
                        <article class="dest-page-card" aria-label='<%# Eval("Name") %> destination'>
                            <div class="dest-page-img">
                                <img src='<%# ResolveUrl(GetHeroImage(Eval("Name").ToString())) %>' alt='<%# Eval("Name") %>' loading="lazy" />
                            </div>
                            <div class="dest-page-body">
                                <h2 class="dest-page-name"><%# Eval("Name") %></h2>
                                <div class="dest-page-country"><%# GetCountryWithFlag(Eval("Country").ToString()) %></div>
                                <p class="dest-page-desc"><%# Eval("ShortDesc") %></p>
                                <div class="dest-page-footer">
                                    <div>
                                        <div class="dest-page-price-label">Starting from</div>
                                        <div class="dest-page-price">₹<%# Convert.ToDecimal(Eval("MinPrice")).ToString("N0") %></div>
                                    </div>
                                    <a href='<%# ResolveUrl("~/Pages/Tours/TourPackages.aspx") %>' class="btn btn-primary btn-sm">Explore →</a>
                                </div>
                            </div>
                        </article>
                    </ItemTemplate>
                </asp:Repeater>
            </div><!-- /dest-page-grid -->
        </div>
    </section>

    <!-- CTA -->
    <section style="background:linear-gradient(135deg,#0f172a,#1a56db);padding:4rem 0;text-align:center;color:white;">
        <div class="container">
            <h2 style="font-family:var(--font-primary);font-size:2rem;font-weight:800;margin-bottom:1rem;">Can't find your dream destination?</h2>
            <p style="color:rgba(255,255,255,0.75);margin-bottom:2rem;">Contact our travel experts and we'll craft a custom itinerary just for you.</p>
            <a href="<%= ResolveUrl("~/Pages/Authentication/Register.aspx") %>" class="btn btn-white btn-lg">Get Custom Quote</a>
        </div>
    </section>

</asp:Content>
