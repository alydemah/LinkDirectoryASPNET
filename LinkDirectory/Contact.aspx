<%@ Page Title="Contact Us" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="LinkDirectory.ContactPage" %>

<asp:Content ID="HeadContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div id="page" class="box">

        <div class="title01-top"></div>
        <div class="title01">
            <div class="title01-in">
                <h3 class="ico-send">Contact Us</h3>
            </div>
        </div>
        <div class="title01-bottom"></div>

        <p>Have a question or feedback? Send us a message using the form below.</p>

        <asp:Label ID="lblMessage" runat="server" />

        <table class="nomt">
            <tr>
                <td style="width:120px;"><strong>Your Name:</strong></td>
                <td><asp:TextBox ID="txtName" runat="server" Width="400px" /></td>
            </tr>
            <tr>
                <td><strong>Your Email:</strong></td>
                <td><asp:TextBox ID="txtEmail" runat="server" Width="400px" /></td>
            </tr>
            <tr>
                <td><strong>Subject:</strong></td>
                <td><asp:TextBox ID="txtSubject" runat="server" Width="400px" /></td>
            </tr>
            <tr>
                <td class="va-top"><strong>Message:</strong></td>
                <td><asp:TextBox ID="txtBody" runat="server" TextMode="MultiLine" Rows="8" Columns="65" /></td>
            </tr>
            <tr>
                <td></td>
                <td><asp:Button ID="btnSend" runat="server" Text="Send Message" OnClick="btnSend_Click" CssClass="com_btn" /></td>
            </tr>
        </table>

    </div>

</asp:Content>
