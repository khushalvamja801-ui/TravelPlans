<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TourPackages.aspx.cs" Inherits="TravelPlans.Pages.Tours.TourPackages" MasterPageFile="~/Site.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Tour Packages – Travel Plans
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Page Banner -->
    <div class="page-banner">
        <div class="container">
            <div class="section-label" style="color:var(--color-accent-light);justify-content:center;">🗺 DISCOVER &amp; BOOK</div>
            <h1 class="page-banner-title">Tour Packages</h1>
            <p class="page-banner-sub">Browse our handcrafted collection of extraordinary travel experiences.</p>
        </div>
    </div>

    <section class="section section-alt">
        <div class="container">

            <!-- Search bar -->
            <div class="search-bar">
                <div class="search-input-wrap">
                    <span class="search-icon" aria-hidden="true">🔍</span>
                    <input type="text" id="tourSearch" class="search-input" placeholder="Search tours, destinations…" aria-label="Search tours" />
                </div>
                <div class="sort-select">
                    <label for="sortSelect" class="text-sm">Sort:</label>
                    <select id="sortSelect" aria-label="Sort tours">
                        <option value="default">Featured</option>
                        <option value="price-asc">Price: Low to High</option>
                        <option value="price-desc">Price: High to Low</option>
                    </select>
                </div>
            </div>

            <div class="packages-layout">

                <!-- ===== FILTERS SIDEBAR ===== -->
                <aside class="sidebar" aria-label="Tour Filters">
                    <div class="sidebar-title">🎛 Filters</div>

                    <!-- Category Filter -->
                    <div class="filter-group">
                        <div class="filter-group-title">CATEGORY</div>
                        <div class="filter-chip-group" role="group" aria-label="Category filter">
                            <button type="button" class="filter-chip active" data-filter-group="category" data-value="all">All</button>
                            <button type="button" class="filter-chip" data-filter-group="category" data-value="beach">🏖 Beach</button>
                            <button type="button" class="filter-chip" data-filter-group="category" data-value="city">🏙 City</button>
                            <button type="button" class="filter-chip" data-filter-group="category" data-value="adventure">🏔 Adventure</button>
                            <button type="button" class="filter-chip" data-filter-group="category" data-value="culture">🏯 Culture</button>
                            <button type="button" class="filter-chip" data-filter-group="category" data-value="honeymoon">💑 Honeymoon</button>
                            <button type="button" class="filter-chip" data-filter-group="category" data-value="luxury">💎 Luxury</button>
                        </div>
                    </div>

                    <!-- Max Price Filter -->
                    <div class="filter-group">
                        <div class="filter-group-title" style="display:flex;justify-content:space-between;">
                            <span>MAX PRICE</span>
                            <span id="priceDisplay" style="color:var(--color-primary);font-weight:700;">₹1,65,000</span>
                        </div>
                        <input type="range" id="priceRange" class="range-slider"
                            min="30000" max="165000" value="165000" step="5000"
                            aria-label="Maximum price filter" />
                        <div style="display:flex;justify-content:space-between;font-size:0.7rem;color:var(--color-text-muted);margin-top:0.5rem;">
                            <span>₹30,000</span>
                            <span>₹1,65,000</span>
                        </div>
                    </div>

                    <!-- Duration Filter -->
                    <div class="filter-group">
                        <div class="filter-group-title">DURATION</div>
                        <div class="filter-chip-group" role="group" aria-label="Duration filter">
                            <button type="button" class="filter-chip active" data-filter-group="duration" data-value="all">Any Duration</button>
                            <button type="button" class="filter-chip" data-filter-group="duration" data-value="1-3">1–3 Days</button>
                            <button type="button" class="filter-chip" data-filter-group="duration" data-value="4-7">4–7 Days</button>
                            <button type="button" class="filter-chip" data-filter-group="duration" data-value="8-14">8–14 Days</button>
                        </div>
                    </div>

                    <button type="button" class="btn btn-secondary btn-sm w-full" onclick="location.reload();">Reset Filters</button>
                </aside>

                <!-- ===== TOURS GRID ===== -->
                <div>
                    <div class="packages-topbar">
                        <div class="text-sm text-muted">Showing <strong><asp:Literal ID="litShowingCount" runat="server">0</asp:Literal></strong> tours</div>
                    </div>

                    <div class="tours-grid" id="toursContainer">
                        <asp:Repeater ID="rptTourPackages" runat="server">
                            <ItemTemplate>
                                <div class="tour-card-wrapper" data-price='<%# Convert.ToInt32(Eval("BasePrice")) %>'>
                                    <article class="tour-card" data-category='<%# Eval("CategoryName").ToString().ToLower() %>'
                                             data-price='<%# Convert.ToInt32(Eval("BasePrice")) %>'
                                             data-duration='<%# Eval("DurationDays") %>'>
                                        <div class="tour-card-img">
                                            <img src='<%# ResolveUrl(Eval("HeroImagePath") != null && !string.IsNullOrEmpty(Eval("HeroImagePath").ToString()) ? Eval("HeroImagePath").ToString() : "~/Assets/Images/image16.png") %>'
                                                 alt='<%# Eval("Title") %>' loading="lazy" />
                                            <span class='tour-badge <%# GetCategoryBadgeClass(Eval("CategoryName").ToString(), Eval("BadgeLabel") != null ? Eval("BadgeLabel").ToString() : "") %>'>
                                                <%# GetBadgeDisplay(Eval("BadgeLabel") != null ? Eval("BadgeLabel").ToString() : "", Eval("CategoryName").ToString()) %>
                                            </span>
                                            <button class="tour-card-wishlist" type="button" aria-label="Save to wishlist" onclick='location.href="<%# ResolveUrl("~/Pages/User/SavedTours.aspx?add=" + Eval("PackageId")) %>";'><span class="wish-icon">🤍</span></button>
                                        </div>
                                        <div class="tour-card-body">
                                            <div class="tour-card-dest">📍 <%# Eval("DestinationName") %></div>
                                            <h2 class="tour-card-title"><%# Eval("Title") %></h2>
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
                    </div><!-- /tours-grid -->
                </div>
            </div><!-- /packages-layout -->
        </div>
    </section>

</asp:Content>
