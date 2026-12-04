<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Packages.aspx.cs" Inherits="TravelPlans.Pages.Admin.Packages" MasterPageFile="~/Admin.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">Admin Packages – Travel Plans</asp:Content>
<asp:Content ID="PageTitle" ContentPlaceHolderID="PageTitle" runat="server">Manage Packages</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="admin-page-header">
        <div>
            <div class="admin-page-title">Tour Packages</div>
            <div class="admin-page-sub">Manage all tour packages available on the platform.</div>
        </div>
        <button type="button" class="btn btn-primary" data-open-modal="addPackageModal">+ Add Package</button>
    </div>

    <!-- Feedback Message -->
    <asp:PlaceHolder ID="phMessage" runat="server" Visible="false">
        <div id="pnlAlert" runat="server" class="alert alert-success" style="margin-bottom:1.5rem;display:flex;align-items:center;gap:0.75rem;">
            <asp:Literal ID="litMessage" runat="server" />
        </div>
    </asp:PlaceHolder>

    <!-- Search -->
    <div style="margin-bottom:1.5rem;display:flex;gap:1rem;flex-wrap:wrap;">
        <div class="search-input-wrap" style="flex:1;min-width:220px;">
            <span class="search-icon">🔍</span>
            <input type="text" id="adminSearch" class="search-input" placeholder="Search packages…" aria-label="Search packages" />
        </div>
    </div>

    <div class="admin-card">
        <div class="admin-card-header">
            <div class="admin-card-title">🗺 All Packages (<asp:Literal ID="litPackageCount" runat="server">0</asp:Literal>)</div>
        </div>
        <div class="table-wrapper" style="border:none;box-shadow:none;border-radius:0;">
            <table class="data-table mobile-card-table" role="grid" aria-label="Tour Packages">
                <thead>
                    <tr>
                        <th scope="col">PACKAGE</th>
                        <th scope="col">DESTINATION</th>
                        <th scope="col">CATEGORY</th>
                        <th scope="col">PRICE</th>
                        <th scope="col">ACTIONS</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptPackages" runat="server" OnItemCommand="rptPackages_ItemCommand">
                        <ItemTemplate>
                            <tr class="admin-table-row">
                                <td data-label="Package">
                                    <div class="pkg-table-name"><%# Eval("Title") %></div>
                                    <div class="pkg-table-sub"><%# Eval("DurationDays") %> D / <%# Eval("DurationNights") %> N</div>
                                </td>
                                <td data-label="Destination">📍 <%# Eval("DestinationName") %></td>
                                <td data-label="Category">
                                    <span class='tour-badge <%# GetCategoryBadgeClass(Eval("CategoryName").ToString(), Eval("BadgeLabel") != null ? Eval("BadgeLabel").ToString() : "") %>' style="position:static;font-size:0.7rem;">
                                        <%# Eval("CategoryName") %>
                                    </span>
                                </td>
                                <td data-label="Price"><span class="pkg-table-price">₹<%# Convert.ToDecimal(Eval("BasePrice")).ToString("N0") %></span></td>
                                <td data-label="Actions">
                                    <div class="tbl-actions">
                                        <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditPackage" CommandArgument='<%# Eval("PackageId") %>'
                                            CssClass="btn-icon btn-icon-edit" ToolTip="Edit" CausesValidation="false">✏️</asp:LinkButton>
                                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeletePackage" CommandArgument='<%# Eval("PackageId") %>'
                                            CssClass="btn-icon btn-icon-delete" ToolTip="Delete" CausesValidation="false"
                                            OnClientClick="return confirm('Are you sure you want to delete this package?');">🗑</asp:LinkButton>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>

    <!-- Add Package Modal -->
    <div id="addPackageModal" class="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="addPkgTitle">
        <div class="modal pkg-modal" style="max-width:560px;">
            <div class="modal-header">
                <h2 class="modal-title" id="addPkgTitle">➕ Add New Package</h2>
                <button type="button" class="modal-close" data-close-modal aria-label="Close">✕</button>
            </div>
            <asp:ValidationSummary ID="vsAdd" runat="server" ValidationGroup="AddPackage"
                CssClass="alert alert-error" ForeColor="#e02424" HeaderText="Please fix the following:" />
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">PACKAGE NAME</label>
                    <asp:TextBox ID="txtAddTitle" runat="server" CssClass="form-control" placeholder="e.g. Thailand Beach Bliss" />
                    <asp:RequiredFieldValidator ID="rfvAddTitle" runat="server" ControlToValidate="txtAddTitle"
                        ValidationGroup="AddPackage" ErrorMessage="Package name is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
                <div class="form-group">
                    <label class="form-label">DESTINATION</label>
                    <asp:DropDownList ID="ddlAddDestination" runat="server" CssClass="form-control" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">CATEGORY</label>
                    <asp:DropDownList ID="ddlAddCategory" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group">
                    <label class="form-label">DURATION (DAYS / NIGHTS)</label>
                    <div style="display:flex;gap:0.5rem;">
                        <asp:TextBox ID="txtAddDays" runat="server" CssClass="form-control" TextMode="Number" placeholder="Days" />
                        <asp:TextBox ID="txtAddNights" runat="server" CssClass="form-control" TextMode="Number" placeholder="Nights" />
                    </div>
                    <asp:RequiredFieldValidator ID="rfvAddDays" runat="server" ControlToValidate="txtAddDays"
                        ValidationGroup="AddPackage" ErrorMessage="Days is required" Display="Dynamic" ForeColor="#e02424" />
                    <asp:RequiredFieldValidator ID="rfvAddNights" runat="server" ControlToValidate="txtAddNights"
                        ValidationGroup="AddPackage" ErrorMessage="Nights is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">PRICE (₹)</label>
                    <asp:TextBox ID="txtAddPrice" runat="server" CssClass="form-control" TextMode="Number" placeholder="85000" />
                    <asp:RequiredFieldValidator ID="rfvAddPrice" runat="server" ControlToValidate="txtAddPrice"
                        ValidationGroup="AddPackage" ErrorMessage="Price is required" Display="Dynamic" ForeColor="#e02424" />
                    <asp:RangeValidator ID="rvAddPrice" runat="server" ControlToValidate="txtAddPrice"
                        Type="Double" MinimumValue="1" MaximumValue="10000000" ValidationGroup="AddPackage"
                        ErrorMessage="Price must be greater than 0" Display="Dynamic" ForeColor="#e02424" />
                </div>
                <div class="form-group">
                    <label class="form-label">DISCOUNT %</label>
                    <asp:TextBox ID="txtAddDiscount" runat="server" CssClass="form-control" TextMode="Number" placeholder="24" Text="0" />
                    <asp:RangeValidator ID="rvAddDiscount" runat="server" ControlToValidate="txtAddDiscount"
                        Type="Double" MinimumValue="0" MaximumValue="100" ValidationGroup="AddPackage"
                        ErrorMessage="Discount must be 0-100" Display="Dynamic" ForeColor="#e02424" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">BADGE LABEL</label>
                    <asp:TextBox ID="txtAddBadge" runat="server" CssClass="form-control" placeholder="e.g. BESTSELLER, LUXURY" />
                </div>
                <div class="form-group">
                    <label class="form-label">HERO IMAGE</label>
                    <asp:DropDownList ID="ddlAddHeroImage" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Maldives (~/Assets/Images/image16.png)" Value="~/Assets/Images/image16.png" />
                        <asp:ListItem Text="Paris (~/Assets/Images/image18.png)" Value="~/Assets/Images/image18.png" />
                        <asp:ListItem Text="Bali (~/Assets/Images/image19.png)" Value="~/Assets/Images/image19.png" />
                        <asp:ListItem Text="Santorini (~/Assets/Images/image21.png)" Value="~/Assets/Images/image21.png" />
                        <asp:ListItem Text="Japan (~/Assets/Images/image8.png)" Value="~/Assets/Images/image8.png" />
                        <asp:ListItem Text="Dubai (~/Assets/Images/image24.png)" Value="~/Assets/Images/image24.png" />
                        <asp:ListItem Text="Swiss (~/Assets/Images/image30.png)" Value="~/Assets/Images/image30.png" />
                        <asp:ListItem Text="Thailand (~/Assets/Images/image40.png)" Value="~/Assets/Images/image40.png" />
                    </asp:DropDownList>
                </div>
            </div>
            <div class="form-group">
                <label class="form-label">SHORT DESCRIPTION</label>
                <asp:TextBox ID="txtAddShortDesc" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="Brief tour description..." />
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-close-modal>Cancel</button>
                <asp:Button ID="btnSavePackage" runat="server" Text="Save Package" CssClass="btn btn-primary"
                    OnClick="btnSavePackage_Click" ValidationGroup="AddPackage" />
            </div>
        </div>
    </div>

    <!-- Edit Package Modal -->
    <div id="editPackageModal" class="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="editPkgTitle">
        <div class="modal pkg-modal" style="max-width:560px;">
            <div class="modal-header">
                <h2 class="modal-title" id="editPkgTitle">✏️ Edit Package</h2>
                <button type="button" class="modal-close" data-close-modal aria-label="Close">✕</button>
            </div>
            <asp:HiddenField ID="hfEditPackageId" runat="server" />
            <asp:ValidationSummary ID="vsEdit" runat="server" ValidationGroup="EditPackage"
                CssClass="alert alert-error" ForeColor="#e02424" HeaderText="Please fix the following:" />
            <div class="form-group">
                <label class="form-label">PACKAGE NAME</label>
                <asp:TextBox ID="txtEditTitle" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvEditTitle" runat="server" ControlToValidate="txtEditTitle"
                    ValidationGroup="EditPackage" ErrorMessage="Package name is required" Display="Dynamic" ForeColor="#e02424" />
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">DESTINATION</label>
                    <asp:DropDownList ID="ddlEditDestination" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group">
                    <label class="form-label">CATEGORY</label>
                    <asp:DropDownList ID="ddlEditCategory" runat="server" CssClass="form-control" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">DURATION (DAYS / NIGHTS)</label>
                    <div style="display:flex;gap:0.5rem;">
                        <asp:TextBox ID="txtEditDays" runat="server" CssClass="form-control" TextMode="Number" />
                        <asp:TextBox ID="txtEditNights" runat="server" CssClass="form-control" TextMode="Number" />
                    </div>
                    <asp:RequiredFieldValidator ID="rfvEditDays" runat="server" ControlToValidate="txtEditDays"
                        ValidationGroup="EditPackage" ErrorMessage="Days is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
                <div class="form-group">
                    <label class="form-label">PRICE (₹)</label>
                    <asp:TextBox ID="txtEditPrice" runat="server" CssClass="form-control" TextMode="Number" />
                    <asp:RequiredFieldValidator ID="rfvEditPrice" runat="server" ControlToValidate="txtEditPrice"
                        ValidationGroup="EditPackage" ErrorMessage="Price is required" Display="Dynamic" ForeColor="#e02424" />
                </div>
            </div>
            <div class="form-row-2">
                <div class="form-group">
                    <label class="form-label">DISCOUNT %</label>
                    <asp:TextBox ID="txtEditDiscount" runat="server" CssClass="form-control" TextMode="Number" />
                    <asp:RangeValidator ID="rvEditDiscount" runat="server" ControlToValidate="txtEditDiscount"
                        Type="Double" MinimumValue="0" MaximumValue="100" ValidationGroup="EditPackage"
                        ErrorMessage="Discount must be 0-100" Display="Dynamic" ForeColor="#e02424" />
                </div>
                <div class="form-group">
                    <label class="form-label">BADGE LABEL</label>
                    <asp:TextBox ID="txtEditBadge" runat="server" CssClass="form-control" />
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-close-modal>Cancel</button>
                <asp:Button ID="btnUpdatePackage" runat="server" Text="Update Package" CssClass="btn btn-primary"
                    OnClick="btnUpdatePackage_Click" ValidationGroup="EditPackage" />
            </div>
        </div>
    </div>

</asp:Content>
