<%@ Page Title="Manage Links" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Links.aspx.cs" Inherits="LinkDirectory.Admin.LinksAdmin" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="AdminContent">

    <div class="in author">
        <h2>Manage Links</h2>
        <p>Filter: <a href="Links.aspx">All</a> | <a href="Links.aspx?filter=pending">Pending</a> | <a href="Links.aspx?filter=approved">Approved</a></p>
    </div>
    <div class="line"></div>

    <asp:Label ID="lblMessage" runat="server" />

    <div class="in">
        <table width="930" border="0" cellspacing="0" cellpadding="10" class="table_main">
            <tr style="background-color:#d9d8d8; font-size:14px;">
                <td width="179"><strong>Title</strong></td>
                <td width="184"><strong>URL</strong></td>
                <td width="120"><strong>Category</strong></td>
                <td width="80"><strong>Status</strong></td>
                <td width="100"><strong>Date</strong></td>
                <td width="200"><strong>Actions</strong></td>
            </tr>
            <asp:Repeater ID="rptLinks" runat="server">
                <ItemTemplate>
                    <tr class='<%# Container.ItemIndex % 2 == 0 ? "gray" : "" %>'>
                        <td><%# Eval("Title") %></td>
                        <td><a href='<%# Eval("URL") %>' target="_blank"><%# Eval("URL").ToString().Length > 25 ? Eval("URL").ToString().Substring(0, 25) + "..." : Eval("URL") %></a></td>
                        <td><%# Eval("CategoryName") %></td>
                        <td><%# Convert.ToInt32(Eval("Approved")) == 1 ? "<span style='color:green;'>OK</span>" : "<span style='color:red;'>Pending</span>" %></td>
                        <td><%# Eval("DateAdded") %></td>
                        <td>
                            <a href='<%# "EditLink.aspx?id=" + Eval("LinkID") %>'>EDIT</a>
                            <span class="v_line">|</span>
                            <%# Convert.ToInt32(Eval("Approved")) == 0 ? "<a href='Links.aspx?approve=" + Eval("LinkID") + "'>APPROVE</a> <span class='v_line'>|</span>" : "" %>
                            <a href='<%# "Links.aspx?delete=" + Eval("LinkID") %>' class="delete" onclick="return confirm('Are you sure?');">DELETE</a>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </div>

</asp:Content>
