<%@ Page Title="Sitemap" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Sitemap.aspx.cs" Inherits="LinkDirectory.SitemapPage" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="MainContent">

    <div class="in">
        <h2>Sitemap</h2>
        <p>Browse all categories in our directory.</p>
    </div>
    <div class="line"></div>

    <div class="in">
        <asp:Repeater ID="rptCategories" runat="server" OnItemDataBound="rptCategories_ItemDataBound">
            <ItemTemplate>
                <h3><a href='Category.aspx?id=<%# Eval("CategoryID") %>'><%# Eval("CategoryName") %></a></h3>
                <ul>
                    <asp:Repeater ID="rptSubCats" runat="server">
                        <ItemTemplate>
                            <li><a href='Category.aspx?id=<%# Eval("CategoryID") %>'><%# Eval("CategoryName") %></a></li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ul>
            </ItemTemplate>
        </asp:Repeater>
    </div>

</asp:Content>
