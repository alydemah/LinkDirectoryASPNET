<%@ Page Title="Latest Links" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Latest.aspx.cs" Inherits="LinkDirectory.LatestPage" %>

<asp:Content ID="HeadContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div id="page" class="box">

        <div class="title01-top"></div>
        <div class="title01">
            <div class="title01-in">
                <h3 class="ico-info">Latest Links</h3>
            </div>
        </div>
        <div class="title01-bottom"></div>

        <asp:Literal ID="litPaginationTop" runat="server" />

        <ol class="results">
            <asp:Repeater ID="rptLatest" runat="server">
                <ItemTemplate>
                    <li>
                        <h4><a href='<%# Eval("URL") %>' target="_blank"><%# Eval("Title") %></a> &ndash; <span><a href='<%# "Detail.aspx?id=" + Eval("LinkID") %>' class="ico-card">Details</a></span></h4>
                        <p><span class="high"><%# Eval("URL") %></span><br />
                        <%# Eval("Description") %><br />
                        <span class="nonhigh">Category: <a href='<%# "Category.aspx?id=" + Eval("CategoryID") %>' class="folder"><%# Eval("CategoryName") %></a> | Added: <%# Eval("DateAdded") %></span></p>
                    </li>
                </ItemTemplate>
            </asp:Repeater>
        </ol>

        <asp:Literal ID="litPaginationBottom" runat="server" />

    </div>

</asp:Content>
