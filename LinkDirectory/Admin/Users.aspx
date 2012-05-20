<%@ Page Title="Manage Users" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="LinkDirectory.Admin.UsersAdmin" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="AdminContent">

    <div class="in author">
        <h2>Manage Users</h2>
    </div>
    <div class="line"></div>

    <asp:Label ID="lblMessage" runat="server" />

    <div class="in">
        <table class="admin_table" cellpadding="0" cellspacing="0" width="100%">
            <tr class="header">
                <td width="40">ID</td>
                <td>Username</td>
                <td>Email</td>
                <td width="80">Role</td>
                <td width="100">Registered</td>
                <td width="100">Actions</td>
            </tr>
            <asp:Repeater ID="rptUsers" runat="server">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("UserID") %></td>
                        <td><strong><%# Eval("Login") %></strong></td>
                        <td><%# Eval("Email") %></td>
                        <td><%# Eval("Role") %></td>
                        <td><%# Eval("RegistrationDate") %></td>
                        <td>
                            <a href="EditUser.aspx?id=<%# Eval("UserID") %>">Edit</a> |
                            <a href="Users.aspx?delete=<%# Eval("UserID") %>" onclick="return confirm('Are you sure you want to delete this user?');">Delete</a>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </div>

</asp:Content>
