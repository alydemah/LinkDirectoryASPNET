<%@ Page Title="Edit User" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="EditUser.aspx.cs" Inherits="LinkDirectory.Admin.EditUserPage" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="AdminContent">

    <div class="in author">
        <h2>Edit User</h2>
    </div>
    <div class="line"></div>

    <div class="in forms">
        <asp:Label ID="lblMessage" runat="server" />

        <p><strong>Username:</strong><br />
        <asp:TextBox ID="txtUsername" runat="server" CssClass="box" /></p>

        <p><strong>Email:</strong><br />
        <asp:TextBox ID="txtEmail" runat="server" CssClass="box" /></p>

        <p><strong>New Password:</strong> (leave blank to keep current)<br />
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="box" /></p>

        <p><strong>Role:</strong><br />
        <asp:DropDownList ID="ddlRole" runat="server" CssClass="box2">
            <asp:ListItem Value="user">User</asp:ListItem>
            <asp:ListItem Value="admin">Admin</asp:ListItem>
        </asp:DropDownList></p>

        <p><asp:Button ID="btnSave" runat="server" Text="SAVE CHANGES" CssClass="com_btn" OnClick="btnSave_Click" /></p>
    </div>

</asp:Content>
