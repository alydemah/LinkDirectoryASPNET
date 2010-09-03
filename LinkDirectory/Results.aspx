<%@ Page Title="Search Results" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Results.aspx.cs" Inherits="LinkDirectory.ResultsPage" %>

<asp:Content ID="HeadContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div id="page" class="box">

        <asp:Literal ID="litResultInfo" runat="server" />

        <asp:Literal ID="litPaginationTop" runat="server" />

        <asp:Panel ID="pnlResults" runat="server">
            <ol class="results">
                <asp:Repeater ID="rptResults" runat="server">
                    <ItemTemplate>
                        <li>
                            <h4><a href='<%# Eval("URL") %>' target="_blank"><%# Eval("Title") %></a> &ndash; <span><a href='<%# "Detail.aspx?id=" + Eval("LinkID") %>' class="ico-card">Details</a></span></h4>
                            <p><span class="high"><%# Eval("URL") %></span><br />
                            <%# Eval("Description") %><br />
                            <span class="nonhigh">Category: <a href='<%# "Category.aspx?id=" + Eval("CategoryID") %>' class="folder"><%# Eval("CategoryName") %></a></span></p>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ol>
        </asp:Panel>

        <asp:Panel ID="pnlNoResults" runat="server" Visible="false">
            <p>No results found. Try a different search term.</p>
        </asp:Panel>

        <asp:Literal ID="litPaginationBottom" runat="server" />

    </div> <!-- /page -->

</asp:Content>
