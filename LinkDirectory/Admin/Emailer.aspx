<%@ Page Title="Emailer" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Emailer.aspx.cs" Inherits="LinkDirectory.Admin.EmailerPage" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="AdminContent">

    <div class="in author">
        <h2>Send Email to Users</h2>
    </div>
    <div class="line"></div>

    <div class="in forms">
        <asp:Label ID="lblMessage" runat="server" />

        <p><strong>Send To:</strong><br />
        <asp:DropDownList ID="ddlSendTo" runat="server" CssClass="box2">
            <asp:ListItem Value="all">All Users</asp:ListItem>
            <asp:ListItem Value="admins">Admins Only</asp:ListItem>
        </asp:DropDownList></p>

        <p><strong>Subject:</strong><br />
        <asp:TextBox ID="txtSubject" runat="server" CssClass="box" /></p>

        <p><strong>Message:</strong><br />
        <asp:TextBox ID="txtBody" runat="server" TextMode="MultiLine" Rows="10" CssClass="box" /></p>

        <p><asp:Button ID="btnSend" runat="server" Text="SEND EMAIL" CssClass="com_btn" OnClick="btnSend_Click" /></p>
    </div>

</asp:Content>
