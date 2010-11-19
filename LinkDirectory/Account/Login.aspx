<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LinkDirectory.Account.LoginPage" %>

<asp:Content ID="HeadContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div id="page" class="box">

        <div class="title01-top"></div>
        <div class="title01">
            <div class="title01-in">
                <h3 class="ico-info">Login to your account</h3>
            </div>
        </div>
        <div class="title01-bottom"></div>

        <asp:Label ID="lblMessage" runat="server" />

        <table class="nomt">
            <tr>
                <td style="width:120px;"><strong>Username:</strong></td>
                <td><asp:TextBox ID="txtUsername" runat="server" Width="300px" /></td>
            </tr>
            <tr>
                <td><strong>Password:</strong></td>
                <td><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Width="300px" /></td>
            </tr>
            <tr>
                <td></td>
                <td><asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" CssClass="com_btn" /></td>
            </tr>
        </table>

        <p>Don't have an account? <a href='<%=ResolveUrl("~/Account/Register.aspx") %>'>Register here</a></p>

    </div>

</asp:Content>
