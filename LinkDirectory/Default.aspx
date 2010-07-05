<%@ Page Title="Link Directory - Free Web Directory" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LinkDirectory._Default" %>

<asp:Content ID="HeadContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div id="page" class="box">

        <!-- Catalog -->
        <div class="box">
        <div id="col-l">

            <div class="title01-top"></div>
            <div class="title01">
                <div class="title01-in">
                    <p class="f-right noprint"><strong><a href='<%=ResolveUrl("~/Submit.aspx") %>' class="add">Submit a Site</a></strong></p>
                    <h2 class="ico-list">Directory</h2>
                </div>
            </div>
            <div class="title01-bottom"></div>

            <div class="box">
                <dl class="cat">
                    <asp:Repeater ID="rptCategoriesLeft" runat="server" OnItemDataBound="rptCategories_ItemDataBound">
                        <ItemTemplate>
                            <dt><a href='<%# "Category.aspx?id=" + Eval("CategoryID") %>'><%# Eval("CategoryName") %></a></dt>
                            <dd><asp:Literal ID="litSubcategories" runat="server" /></dd>
                        </ItemTemplate>
                    </asp:Repeater>
                </dl>

                <dl class="cat f-right">
                    <asp:Repeater ID="rptCategoriesRight" runat="server" OnItemDataBound="rptCategories_ItemDataBound">
                        <ItemTemplate>
                            <dt><a href='<%# "Category.aspx?id=" + Eval("CategoryID") %>'><%# Eval("CategoryName") %></a></dt>
                            <dd><asp:Literal ID="litSubcategories" runat="server" /></dd>
                        </ItemTemplate>
                    </asp:Repeater>
                </dl>
            </div> <!-- /box -->

        <hr class="noscreen" />
        </div> <!-- /col-l -->

        <!-- Sidebar -->
        <div id="col-r" class="noprint">

            <!-- Tabs -->
            <div class="tabs-sidebar box">
                <ul id="switch">
                    <li><a href="#tab-01"><span>Most Recent</span></a></li>
                    <li><a href="#tab-02"><span>Most Viewed</span></a></li>
                </ul>
            </div>

            <div id="tab-01">
                <p>
                <asp:Repeater ID="rptRecentSidebar" runat="server">
                    <ItemTemplate>
                        <a href='<%# "Detail.aspx?id=" + Eval("LinkID") %>' class='<%# GetTagClass(Container.ItemIndex) %>'><%# Eval("Title") %></a><%# Container.ItemIndex < ((System.Data.DataTable)rptRecentSidebar.DataSource).Rows.Count - 1 ? "," : "" %>
                    </ItemTemplate>
                </asp:Repeater>
                </p>
            </div>

            <div id="tab-02">
                <p>
                <asp:Repeater ID="rptPopularSidebar" runat="server">
                    <ItemTemplate>
                        <a href='<%# "Detail.aspx?id=" + Eval("LinkID") %>' class='<%# GetTagClass(Container.ItemIndex) %>'><%# Eval("Title") %></a><%# Container.ItemIndex < ((System.Data.DataTable)rptPopularSidebar.DataSource).Rows.Count - 1 ? "," : "" %>
                    </ItemTemplate>
                </asp:Repeater>
                </p>
            </div>

            <script type="text/javascript">
            new Control.Tabs('switch');
            </script>

        <hr class="noscreen" />
        </div> <!-- /col-r -->
        </div> <!-- /box -->

        <div class="title01-top"></div>
        <div class="title01">
            <div class="title01-in">
                <h3 class="ico-info">Most Recent Links</h3>
            </div>
        </div>
        <div class="title01-bottom"></div>

        <div class="box">

            <div class="col50">
                <asp:Repeater ID="rptRecentLeft" runat="server">
                    <ItemTemplate>
                        <div class="new-link">
                            <p><strong><a href='<%# Eval("URL") %>' target="_blank"><%# Eval("Title") %></a></strong> &ndash;
                            <span><a href='<%# "Detail.aspx?id=" + Eval("LinkID") %>' class="ico-card">Details</a></span>
                            (<a href='<%# "Category.aspx?id=" + Eval("CategoryID") %>' class="folder"><%# Eval("CategoryName") %></a>)<br />
                            <span class="high"><%# Eval("URL") %></span></p>
                            <p><%# Eval("Description").ToString().Length > 150 ? Eval("Description").ToString().Substring(0, 150) + "..." : Eval("Description") %></p>
                        <hr class="noscreen" />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div class="col50 f-right">
                <asp:Repeater ID="rptRecentRight" runat="server">
                    <ItemTemplate>
                        <div class="new-link">
                            <p><strong><a href='<%# Eval("URL") %>' target="_blank"><%# Eval("Title") %></a></strong> &ndash;
                            <span><a href='<%# "Detail.aspx?id=" + Eval("LinkID") %>' class="ico-card">Details</a></span>
                            (<a href='<%# "Category.aspx?id=" + Eval("CategoryID") %>' class="folder"><%# Eval("CategoryName") %></a>)<br />
                            <span class="high"><%# Eval("URL") %></span></p>
                            <p><%# Eval("Description").ToString().Length > 150 ? Eval("Description").ToString().Substring(0, 150) + "..." : Eval("Description") %></p>
                        <hr class="noscreen" />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

        </div> <!-- /box -->

        <p class="t-center"><a href='<%=ResolveUrl("~/Latest.aspx") %>'>Show more &raquo;</a></p>

    </div> <!-- /page -->

</asp:Content>
