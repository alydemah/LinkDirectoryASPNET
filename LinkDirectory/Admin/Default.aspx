<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LinkDirectory.Admin.AdminDefault" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="AdminContent">

    <div class="in author">
        <h2>Welcome to the Admin Panel</h2>
        <p>Manage your Link Directory from here.</p>
    </div>

    <div class="line"></div>

    <div class="in">
        <h3>Quick Stats</h3>
        <table width="930" border="0" cellspacing="0" cellpadding="10" class="table_main">
            <tr style="background-color:#d9d8d8; font-size:14px;">
                <td width="233"><strong>Stat</strong></td>
                <td width="233"><strong>Count</strong></td>
                <td width="233"><strong>Action</strong></td>
            </tr>
            <tr class="gray">
                <td>Total Categories</td>
                <td><asp:Literal ID="litTotalCategories" runat="server" /></td>
                <td><a href="Categories.aspx">Manage Categories</a></td>
            </tr>
            <tr>
                <td>Total Links</td>
                <td><asp:Literal ID="litTotalLinks" runat="server" /></td>
                <td><a href="Links.aspx">Manage Links</a></td>
            </tr>
            <tr class="gray">
                <td>Pending Links</td>
                <td><asp:Literal ID="litPendingLinks" runat="server" /></td>
                <td><a href="Links.aspx?filter=pending">Review Pending</a></td>
            </tr>
            <tr>
                <td>Total Users</td>
                <td><asp:Literal ID="litTotalUsers" runat="server" /></td>
                <td><a href="Users.aspx">Manage Users</a></td>
            </tr>
        </table>
    </div>

    <div class="line"></div>

    <div class="in">
        <h3>Recent Submissions</h3>
        <table width="930" border="0" cellspacing="0" cellpadding="10" class="table_main">
            <tr style="background-color:#d9d8d8; font-size:14px;">
                <td width="200"><strong>Title</strong></td>
                <td width="250"><strong>URL</strong></td>
                <td width="150"><strong>Status</strong></td>
                <td width="200"><strong>Date Added</strong></td>
                <td width="130"><strong>Actions</strong></td>
            </tr>
            <asp:Repeater ID="rptRecentLinks" runat="server">
                <ItemTemplate>
                    <tr class='<%# Container.ItemIndex % 2 == 0 ? "gray" : "" %>'>
                        <td><%# Eval("Title") %></td>
                        <td><a href='<%# Eval("URL") %>' target="_blank"><%# Eval("URL").ToString().Length > 30 ? Eval("URL").ToString().Substring(0, 30) + "..." : Eval("URL") %></a></td>
                        <td><%# Convert.ToInt32(Eval("Approved")) == 1 ? "<span style='color:green;'>Approved</span>" : "<span style='color:red;'>Pending</span>" %></td>
                        <td><%# Eval("DateAdded") %></td>
                        <td><a href='<%# "EditLink.aspx?id=" + Eval("LinkID") %>'>EDIT</a> <span class="v_line">|</span> <a href='<%# "Links.aspx?approve=" + Eval("LinkID") %>'>APPROVE</a></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </div>

</asp:Content>
