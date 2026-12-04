<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="TravelPlans.Default" MasterPageFile="~/Site.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Travel Plans – Explore the World
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ===== HERO SECTION ===== -->
    <section class="hero" aria-label="Hero Banner">
        <div class="container hero-grid">
            <div class="hero-content">
                <div class="hero-badge">
                    <span class="hero-badge-icon">&#9992;</span>
                    <span>YOUR NEXT ADVENTURE AWAITS</span>
                </div>
                <h1 class="hero-title">
                    Explore the World with<br />
                    <span>Travel Plans</span>
                </h1>
                <p class="hero-desc">
                    Handcrafted itineraries, expert local guides, and seamless booking for extraordinary journeys worldwide.
                </p>
                <div class="hero-actions">
                    <a href="<%= ResolveUrl("~/Pages/Tours/TourPackages.aspx") %>" class="btn btn-primary btn-lg">
                        Explore Tours
                    </a>
                    <a href="<%= ResolveUrl("~/Pages/Destinations/Destinations.aspx") %>" class="btn btn-outline-white btn-lg">
                        View Destinations
                    </a>
                </div>
            </div>
            <!-- Hero image collage -->
            <!-- Hero image collage -->
            <!-- Hero image collage -->
            <div class="hero-image-grid" aria-hidden="true">
                <div class="hero-img"><img src="<%= ResolveUrl("~/Assets/Images/image16.png") %>" alt="Maldives" loading="lazy" /></div>
                <div class="hero-img"><img src="<%= ResolveUrl("~/Assets/Images/image18.png") %>" alt="Paris" loading="lazy" /></div>
                <div class="hero-img"><img src="<%= ResolveUrl("~/Assets/Images/image19.png") %>" alt="Bali" loading="lazy" /></div>
                <div class="hero-img"><img src="<%= ResolveUrl("~/Assets/Images/image21.png") %>" alt="Santorini" loading="lazy" /></div>
            </div>
        </div>
    </section>

    <!-- ===== STATS BAR ===== -->
    <div style="background:white;border-bottom:1px solid var(--color-border);">
        <div class="container">
            <div style="display:grid;grid-template-columns:repeat(4,1fr);padding:1.5rem 0;text-align:center;gap:1rem;">
                <div>
                    <div style="font-family:var(--font-primary);font-size:1.75rem;font-weight:800;color:var(--color-primary);"><asp:Literal ID="litHomePkgCount" runat="server">12+</asp:Literal></div>
                    <div style="font-size:0.8rem;font-weight:600;color:var(--color-text-secondary);text-transform:uppercase;letter-spacing:0.06em;">Tour Packages</div>
                </div>
                <div>
                    <div style="font-family:var(--font-primary);font-size:1.75rem;font-weight:800;color:var(--color-primary);"><asp:Literal ID="litHomeDestCount" runat="server">8</asp:Literal></div>
                    <div style="font-size:0.8rem;font-weight:600;color:var(--color-text-secondary);text-transform:uppercase;letter-spacing:0.06em;">Destinations</div>
                </div>
                <div>
                    <div style="font-family:var(--font-primary);font-size:1.75rem;font-weight:800;color:var(--color-primary);"><asp:Literal ID="litHomeTravellerCount" runat="server">10+</asp:Literal></div>
                    <div style="font-size:0.8rem;font-weight:600;color:var(--color-text-secondary);text-transform:uppercase;letter-spacing:0.06em;">Happy Travellers</div>
                </div>
                <div>
                    <div style="font-family:var(--font-primary);font-size:1.75rem;font-weight:800;color:var(--color-primary);"><asp:Literal ID="litHomeAvgRating" runat="server">4.8★</asp:Literal></div>
                    <div style="font-size:0.8rem;font-weight:600;color:var(--color-text-secondary);text-transform:uppercase;letter-spacing:0.06em;">Average Rating</div>
                </div>
            </div>
        </div>
    </div>

    <!-- ===== FEATURED TOURS ===== -->
    <section class="section" aria-labelledby="featuredToursTitle">
        <div class="container">
            <div class="section-header">
                <div class="section-label">🌟 CURATED FOR YOU</div>
                <h2 class="section-title" id="featuredToursTitle">Featured Tours</h2>
                <p class="section-subtitle">Explore our handpicked selection of extraordinary travel experiences around the globe.</p>
            </div>

            <div class="tours-grid" id="toursContainer">
                <asp:Repeater ID="rptFeaturedTours" runat="server">
                    <ItemTemplate>
                        <div class="tour-card-wrapper" data-price='<%# Convert.ToInt32(Eval("BasePrice")) %>'>
                            <article class="tour-card" data-category='<%# Eval("CategoryName").ToString().ToLower() %>' data-price='<%# Convert.ToInt32(Eval("BasePrice")) %>' data-duration='<%# Eval("DurationDays") %>' aria-label='<%# Eval("Title") %>'>
                                <div class="tour-card-img">
                                    <img src='<%# ResolveUrl(Eval("HeroImagePath") != null && !string.IsNullOrEmpty(Eval("HeroImagePath").ToString()) ? Eval("HeroImagePath").ToString() : "~/Assets/Images/image16.png") %>' alt='<%# Eval("Title") %>' loading="lazy" />
                                    <span class='tour-badge <%# GetCategoryBadgeClass(Eval("CategoryName").ToString(), Eval("BadgeLabel") != null ? Eval("BadgeLabel").ToString() : "") %>'>
                                        <%# GetBadgeDisplay(Eval("BadgeLabel") != null ? Eval("BadgeLabel").ToString() : "", Eval("CategoryName").ToString()) %>
                                    </span>
                                    <button class="tour-card-wishlist" aria-label="Save to wishlist" type="button" onclick='location.href="<%# ResolveUrl("~/Pages/User/SavedTours.aspx?add=" + Eval("PackageId")) %>";'><span class="wish-icon">🤍</span></button>
                                </div>
                                <div class="tour-card-body">
                                    <div class="tour-card-dest">📍 <%# Eval("DestinationName") %></div>
                                    <h3 class="tour-card-title"><%# Eval("Title") %></h3>
                                    <div class="tour-card-meta">
                                        <span class="tour-meta-item">⏱ <%# Eval("DurationDays") %> D / <%# Eval("DurationNights") %> N</span>
                                        <span class="tour-meta-item"><%# Eval("CategoryIcon") %> <%# Eval("CategoryName") %></span>
                                        <span class="tour-meta-item">⭐ 4.8</span>
                                    </div>
                                    <div class="tour-card-footer">
                                        <div class="tour-price-block">
                                            <span class="tour-price-label">per person</span>
                                            <span class="tour-price-main">₹<%# Convert.ToDecimal(Eval("BasePrice")).ToString("N0") %></span>
                                            <%# Convert.ToDecimal(Eval("DiscountPercent")) > 0 ? "<span class=\"tour-price-discount\">✓ " + Convert.ToDecimal(Eval("DiscountPercent")).ToString("0") + "% off</span>" : "" %>
                                        </div>
                                        <a href='<%# ResolveUrl("~/Pages/Tours/TourDetail.aspx?id=" + Eval("PackageId")) %>' class="btn btn-primary btn-sm">View Details</a>
                                    </div>
                                </div>
                            </article>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div class="text-center mt-8">
                <a href="<%= ResolveUrl("~/Pages/Tours/TourPackages.aspx") %>" class="btn btn-secondary btn-lg">
                    View All Packages →
                </a>
            </div>
        </div>
    </section>

    <!-- ===== DESTINATIONS PREVIEW ===== -->
    <section class="section section-alt" aria-labelledby="destinationsTitle">
        <div class="container">
            <div class="section-header">
                <div class="section-label">🌍 EXPLORE DESTINATIONS</div>
                <h2 class="section-title" id="destinationsTitle">Popular Destinations</h2>
                <p class="section-subtitle">From tropical paradises to cosmopolitan cities – find your perfect getaway.</p>
            </div>
            <div class="destinations-grid">
                <asp:Repeater ID="rptPopularDestinations" runat="server">
                    <ItemTemplate>
                        <a href='<%# ResolveUrl("~/Pages/Tours/TourPackages.aspx?dest=" + Server.UrlEncode(Eval("Name").ToString())) %>' class="dest-card" aria-label='<%# Eval("Name") + " destination" %>'>
                            <img src='<%# ResolveUrl(GetDestinationImage(Eval("HeroImagePath"), Eval("Name").ToString())) %>' alt='<%# Eval("Name") %>' loading="lazy" />
                            <div class="dest-card-overlay">
                                <div class="dest-card-name"><%# Eval("Name") %></div>
                                <div class="dest-card-country"><%# Eval("Country") %></div>
                                <div class="dest-card-price">From ₹<%# Convert.ToDecimal(Eval("MinPrice")).ToString("N0") %></div>
                            </div>
                        </a>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="text-center mt-8">
                <a href="<%= ResolveUrl("~/Pages/Destinations/Destinations.aspx") %>" class="btn btn-primary btn-lg">
                    Explore All Destinations
                </a>
            </div>
        </div>
    </section>

    <!-- ===== WHY CHOOSE US ===== -->
    <section class="section" aria-labelledby="whyTitle">
        <div class="container">
            <div class="section-header">
                <div class="section-label">💡 WHY TRAVEL PLANS</div>
                <h2 class="section-title" id="whyTitle">Your Journey, Our Promise</h2>
            </div>
            <div style="display:grid;grid-template-columns:repeat(3,1fr);gap:2rem;">
                <div class="card text-center" style="padding:2.5rem 2rem;">
                    <div style="font-size:3rem;margin-bottom:1rem;">🛡</div>
                    <h3 style="font-family:var(--font-primary);font-size:1.15rem;font-weight:700;margin-bottom:0.75rem;">Safe &amp; Trusted</h3>
                    <p class="text-muted text-sm">Verified tour operators, 24/7 support, and comprehensive travel protection for every journey.</p>
                </div>
                <div class="card text-center" style="padding:2.5rem 2rem;">
                    <div style="font-size:3rem;margin-bottom:1rem;">💰</div>
                    <h3 style="font-family:var(--font-primary);font-size:1.15rem;font-weight:700;margin-bottom:0.75rem;">Best Price Guarantee</h3>
                    <p class="text-muted text-sm">Exclusive deals and transparent pricing with no hidden fees. We match any lower price found.</p>
                </div>
                <div class="card text-center" style="padding:2.5rem 2rem;">
                    <div style="font-size:3rem;margin-bottom:1rem;">🗺</div>
                    <h3 style="font-family:var(--font-primary);font-size:1.15rem;font-weight:700;margin-bottom:0.75rem;">Expert Itineraries</h3>
                    <p class="text-muted text-sm">Crafted by local experts with years of experience, ensuring authentic and memorable experiences.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- ===== CTA BANNER ===== -->
    <section style="background:linear-gradient(135deg,#0f172a 0%,#1e3a5f 50%,#1a56db 100%);padding:5rem 0;color:white;text-align:center;" aria-label="Call to action">
        <div class="container">
            <div class="section-label" style="color:var(--color-accent-light);">✈ READY TO EXPLORE?</div>
            <h2 style="font-family:var(--font-primary);font-size:clamp(2rem,4vw,3rem);font-weight:800;margin:1rem 0 1.5rem;letter-spacing:-0.02em;">Start Planning Your Dream Trip</h2>
            <p style="color:rgba(255,255,255,0.75);font-size:1.1rem;max-width:500px;margin:0 auto 2.5rem;">Join thousands of happy travellers who discovered the world with Travel Plans.</p>
            <div style="display:flex;gap:1rem;justify-content:center;flex-wrap:wrap;">
                <a href="<%= ResolveUrl("~/Pages/Authentication/Register.aspx") %>" class="btn btn-white btn-lg">🚀 Get Started Free</a>
                <a href="<%= ResolveUrl("~/Pages/Tours/TourPackages.aspx") %>" class="btn btn-outline-white btn-lg">Browse Tours</a>
            </div>
        </div>
    </section>

</asp:Content>
