<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="LinkDirectory.Account.RegisterPage" %>

<asp:Content ID="HeadContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div id="page" class="box">

        <div class="title01-top"></div>
        <div class="title01">
            <div class="title01-in">
                <h3 class="ico-reg">Create a new account</h3>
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
                <td><strong>Email:</strong></td>
                <td><asp:TextBox ID="txtEmail" runat="server" Width="300px" /></td>
            </tr>
            <tr>
                <td><strong>First Name:</strong></td>
                <td><asp:TextBox ID="txtFirstName" runat="server" Width="300px" /></td>
            </tr>
            <tr>
                <td><strong>Last Name:</strong></td>
                <td><asp:TextBox ID="txtLastName" runat="server" Width="300px" /></td>
            </tr>
            <tr>
                <td><strong>Password:</strong></td>
                <td><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Width="300px" /></td>
            </tr>
            <tr>
                <td><strong>Confirm Password:</strong></td>
                <td><asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" Width="300px" /></td>
            </tr>
            <tr>
                <td></td>
                <td><asp:Button ID="btnRegister" runat="server" Text="Register" OnClick="btnRegister_Click" CssClass="com_btn" /></td>
            </tr>
        </table>

        <p>Already have an account? <a href='<%=ResolveUrl("~/Account/Login.aspx") %>'>Login here</a></p>

    </div>

</asp:Content>
