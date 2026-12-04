<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Bookings.aspx.cs" Inherits="TravelPlans.Pages.Admin.Bookings" MasterPageFile="~/Admin.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">Admin Bookings – Travel Plans</asp:Content>
<asp:Content ID="PageTitle" ContentPlaceHolderID="PageTitle" runat="server">Manage Bookings</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="admin-page-header">
        <div>
            <div class="admin-page-title">Bookings</div>
            <div class="admin-page-sub">Manage and track all customer bookings.</div>
        </div>
        <button type="button" class="btn btn-primary" data-open-modal="addBookingModal">+ Add Booking</button>
    </div>

    <!-- Feedback Message -->
    <asp:PlaceHolder ID="phMessage" runat="server" Visible="false">
        <div id="pnlAlert" runat="server" class="alert alert-success" style="margin-bottom:1.5rem;display:flex;align-items:center;gap:0.75rem;">
            <asp:Literal ID="litMessage" runat="server" />
        </div>
    </asp:PlaceHolder>

    <!-- Booking Summary Cards -->
    <div class="admin-booking-summary" style="margin-bottom:1.5rem;">
        <div class="booking-summary-item">
            <div class="booking-summary-num" style="color:var(--color-success);"><asp:Literal ID="litConfirmedCount" runat="server">0</asp:Literal></div>
            <div class="booking-summary-label">✓ Confirmed</div>
        </div>
        <div class="booking-summary-item">
            <div class="booking-summary-num" style="color:var(--color-warning);"><asp:Literal ID="litPendingCount" runat="server">0</asp:Literal></div>
            <div class="booking-summary-label">⏳ Pending</div>
        </div>
        <div class="booking-summary-item">
            <div class="booking-summary-num" style="color:var(--color-primary);"><asp:Literal ID="litCompletedCount" runat="server">0</asp:Literal></div>
            <div class="booking-summary-label">✓ Completed</div>
        </div>
        <div class="booking-summary-item">
            <div class="booking-summary-num" style="color:var(--color-error);"><asp:Literal ID="litCancelledCount" runat="server">0</asp:Literal></div>
            <div class="booking-summary-label">✕ Cancelled</div>
        </div>
    </div>

    <!-- Search & Filter -->
    <div style="margin-bottom:1.25rem;display:flex;gap:1rem;flex-wrap:wrap;">
        <div class="search-input-wrap" style="flex:1;min-width:220px;">
            <span class="search-icon">🔍</span>
            <input type="text" id="adminSearch" class="search-input" placeholder="Search bookings…" aria-label="Search bookings" />
        </div>
        <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-control" style="width:auto;"
            AutoPostBack="true" OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged" aria-label="Filter by status">
            <asp:ListItem Text="All Statuses" Value="" />
            <asp:ListItem Text="Confirmed" Value="Confirmed" />
            <asp:ListItem Text="Pending" Value="Pending" />
            <asp:ListItem Text="Completed" Value="Completed" />
            <asp:ListItem Text="Cancelled" Value="Cancelled" />
        </asp:DropDownList>
    </div>

    <div class="admin-card">
        <div class="admin-card-header">
            <div class="admin-card-title">📋 All Bookings (<asp:Literal ID="litTotalBookings" runat="server">0</asp:Literal>)</div>
        </div>
        <div class="table-wrapper" style="border:none;box-shadow:none;border-radius:0;">
            <table class="data-table mobile-card-table" role="grid" aria-label="All Bookings">
                <thead>
                    <tr>
                        <th scope="col">ID</th>
                        <th scope="col">GUEST</th>
                        <th scope="col">TOUR</th>
                        <th scope="col">DATE</th>
                        <th scope="col">PAX</th>
                        <th scope="col">TOTAL</th>
                        <th scope="col">STATUS</th>
                        <th scope="col">ACTIONS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptBookings" runat="server" OnItemCommand="rptBookings_ItemCommand">
                        <ItemTemplate>
                            <tr class="admin-table-row" data-status='<%# Eval("Status").ToString().ToLower() %>'>
                                <td data-label="ID"><span class="booking-id">#<%# Eval("BookingRef") %></span></td>
                                <td data-label="Guest">
                                    <div style="font-weight:600;"><%# Eval("GuestName") %></div>
                                    <div style="font-size:0.72rem;color:var(--color-text-muted);"><%# Eval("Email") %></div>
                                </td>
                                <td data-label="Tour"><%# Eval("TourTitle") %></td>
                                <td data-label="Date"><%# Convert.ToDateTime(Eval("TravelDate")).ToString("yyyy-MM-dd") %></td>
                                <td data-label="PAX"><%# Eval("Pax") %></td>
                                <td data-label="Total" style="font-weight:700;">₹<%# Convert.ToDecimal(Eval("TotalAmount")).ToString("N0") %></td>
                                <td data-label="Status">
                                    <span class='status-badge status-<%# Eval("Status").ToString().ToLower() %>'>
                                        <%# GetStatusBadgeText(Eval("Status").ToString()) %>
                                    </span>
                                </td>
                                <td data-label="Actions">
                                    <div class="tbl-actions">
                                        <asp:LinkButton ID="btnEditBooking" runat="server" CommandName="EditBooking" CommandArgument='<%# Eval("BookingId") %>'
                                            CssClass="btn-icon btn-icon-edit" ToolTip="Edit Booking" CausesValidation="false">✏️</asp:LinkButton>
                                        <asp:LinkButton ID="btnDeleteBooking" runat="server" CommandName="DeleteBooking" CommandArgument='<%# Eval("BookingId") %>'
                                            CssClass="btn-icon btn-icon-delete" ToolTip="Delete Booking" CausesValidation="false"
                                            OnClientClick="return confirm('Are you sure you want to delete this booking?');">🗑</asp:LinkButton>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>

    <!-- Add Booking Modal -->
    <div id="addBookingModal" class="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="addBkTitle">
        <div class="modal pkg-modal" style="max-width:560px;">
            <div class="modal-header">
                <h2 class="modal-title" id="addBkTitle">➕ Add New Booking</h2>
                <button type="button" class="modal-close" data-close-modal aria-label="Close">✕</button>
            </div>
            <asp:ValidationSummary ID="vsAddBk" runat="server" ValidationGroup="AddBooking"
                CssClass="alert alert-error" ForeColor="#e02424" HeaderText="Please fix the following:" />
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">SELECT USER / GUEST</label>
                    <asp:DropDownList ID="ddlAddUser" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group">
                    <label class="form-label">TOUR PACKAGE</label>
                    <asp:DropDownList ID="ddlAddPackage" runat="server" CssClass="form-control" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">TRAVEL DATE</label>
                    <asp:TextBox ID="txtAddTravelDate" runat="server" CssClass="form-control" TextMode="Date" />
                    <asp:RequiredFieldValidator ID="rfvAddTravelDate" runat="server" ControlToValidate="txtAddTravelDate"
                        ValidationGroup="AddBooking" ErrorMessage="Travel date is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
                <div class="form-group">
                    <label class="form-label">RETURN DATE</label>
                    <asp:TextBox ID="txtAddReturnDate" runat="server" CssClass="form-control" TextMode="Date" />
                    <asp:RequiredFieldValidator ID="rfvAddReturnDate" runat="server" ControlToValidate="txtAddReturnDate"
                        ValidationGroup="AddBooking" ErrorMessage="Return date is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">ROOM TYPE</label>
                    <asp:DropDownList ID="ddlAddRoomType" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Standard" Value="1" />
                        <asp:ListItem Text="Deluxe (+₹10,000)" Value="2" />
                        <asp:ListItem Text="Suite (+₹25,000)" Value="3" />
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <label class="form-label">ADULTS / CHILDREN</label>
                    <div style="display:flex;gap:0.5rem;">
                        <asp:TextBox ID="txtAddAdults" runat="server" CssClass="form-control" TextMode="Number" Text="2" placeholder="Adults" />
                        <asp:TextBox ID="txtAddChildren" runat="server" CssClass="form-control" TextMode="Number" Text="0" placeholder="Children" />
                    </div>
                    <asp:RangeValidator ID="rvAddAdults" runat="server" ControlToValidate="txtAddAdults"
                        Type="Integer" MinimumValue="1" MaximumValue="10" ValidationGroup="AddBooking"
                        ErrorMessage="Adults must be 1 to 10" Display="Dynamic" ForeColor="#e02424" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">STATUS</label>
                    <asp:DropDownList ID="ddlAddStatus" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Confirmed" Value="Confirmed" />
                        <asp:ListItem Text="Pending" Value="Pending" />
                        <asp:ListItem Text="Completed" Value="Completed" />
                        <asp:ListItem Text="Cancelled" Value="Cancelled" />
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <label class="form-label">SPECIAL REQUESTS</label>
                    <asp:TextBox ID="txtAddSpecialRequests" runat="server" CssClass="form-control" placeholder="Optional notes" />
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-close-modal>Cancel</button>
                <asp:Button ID="btnSaveBooking" runat="server" Text="Save Booking" CssClass="btn btn-primary"
                    OnClick="btnSaveBooking_Click" ValidationGroup="AddBooking" />
            </div>
        </div>
    </div>

    <!-- Edit Booking Status Modal -->
    <div id="editBookingModal" class="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="editBkTitle">
        <div class="modal pkg-modal" style="max-width:500px;">
            <div class="modal-header">
                <h2 class="modal-title" id="editBkTitle">✏️ Update Booking Status</h2>
                <button type="button" class="modal-close" data-close-modal aria-label="Close">✕</button>
            </div>
            <asp:HiddenField ID="hfEditBookingId" runat="server" />
            <div class="form-group">
                <label class="form-label">BOOKING REFERENCE</label>
                <asp:Label ID="lblEditRef" runat="server" CssClass="booking-id" style="display:inline-block;padding:0.4rem 0.8rem;" />
            </div>
            <div class="form-group">
                <label class="form-label">GUEST / TOUR</label>
                <div style="font-weight:600;"><asp:Literal ID="litEditGuestAndTour" runat="server" /></div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">BOOKING STATUS</label>
                    <asp:DropDownList ID="ddlEditStatus" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Confirmed" Value="Confirmed" />
                        <asp:ListItem Text="Pending" Value="Pending" />
                        <asp:ListItem Text="Completed" Value="Completed" />
                        <asp:ListItem Text="Cancelled" Value="Cancelled" />
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <label class="form-label">TRAVEL DATE</label>
                    <asp:TextBox ID="txtEditTravelDate" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-close-modal>Cancel</button>
                <asp:Button ID="btnUpdateBooking" runat="server" Text="Update Booking" CssClass="btn btn-primary"
                    OnClick="btnUpdateBooking_Click" CausesValidation="false" />
            </div>
        </div>
    </div>

</asp:Content>
