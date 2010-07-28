<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Category.aspx.cs" Inherits="LinkDirectory.CategoryPage" %>

<asp:Content ID="HeadContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div id="page" class="box">

        <div class="title01-top"></div>
        <div class="title01">
            <div class="title01-in">
                <h3 class="ico-info"><asp:Literal ID="litCategoryName" runat="server" /></h3>
            </div>
        </div>
        <div class="title01-bottom"></div>

        <!-- Breadcrumb -->
        <p class="bb nomt">
            <a href='<%=ResolveUrl("~/Default.aspx") %>'>Directory</a> &raquo;
            <asp:Literal ID="litBreadcrumb" runat="server" />
        </p>

        <asp:Literal ID="litDescription" runat="server" />

        <!-- Subcategories -->
        <asp:Panel ID="pnlSubcategories" runat="server" Visible="false">
            <h4>Subcategories:</h4>
            <ul class="ul-categories box">
                <asp:Repeater ID="rptSubcategories" runat="server">
                    <ItemTemplate>
                        <li><a href='<%# "Category.aspx?id=" + Eval("CategoryID") %>'><%# Eval("CategoryName") %></a> (<%# LinkDirectory.DatabaseHelper.CountLinksInCategory(Convert.ToInt32(Eval("CategoryID"))) %>)</li>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>
        </asp:Panel>

        <!-- Pagination Top -->
        <asp:Literal ID="litPaginationTop" runat="server" />

        <p>Results <strong><asp:Literal ID="litResultsRange" runat="server" /></strong> of <strong><asp:Literal ID="litTotalResults" runat="server" /></strong>.</p>

        <!-- Featured Links -->
        <asp:Panel ID="pnlFeatured" runat="server" Visible="false">
            <div class="title03-top"></div>
            <div class="title03">
                <h3 class="nom">Featured links:</h3>
                <ol class="cat-results">
                    <asp:Repeater ID="rptFeatured" runat="server">
                        <ItemTemplate>
                            <li>
                                <h4><a href='<%# Eval("URL") %>' target="_blank"><%# Eval("Title") %></a> &ndash; <span><a href='<%# "Detail.aspx?id=" + Eval("LinkID") %>' class="ico-card">Details</a></span></h4>
                                <p><span class="high"><%# Eval("URL") %></span><br />
                                <%# Eval("Description") %></p>
                            </li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ol>
            </div>
            <div class="title03-bottom"></div>
        </asp:Panel>

        <!-- Regular Links -->
        <asp:Panel ID="pnlLinks" runat="server">
            <ol class="cat-results">
                <asp:Repeater ID="rptLinks" runat="server">
                    <ItemTemplate>
                        <li>
                            <h4><a href='<%# Eval("URL") %>' target="_blank"><%# Eval("Title") %></a> &ndash; <span><a href='<%# "Detail.aspx?id=" + Eval("LinkID") %>' class="ico-card">Details</a></span></h4>
                            <p><span class="high"><%# Eval("URL") %></span><br />
                            <%# Eval("Description") %></p>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ol>
        </asp:Panel>

        <asp:Panel ID="pnlNoLinks" runat="server" Visible="false">
            <p>No links found in this category. <a href='<%=ResolveUrl("~/Submit.aspx") %>'>Be the first to submit a site!</a></p>
        </asp:Panel>

        <!-- Pagination Bottom -->
        <asp:Literal ID="litPaginationBottom" runat="server" />

    </div> <!-- /page -->

</asp:Content>
