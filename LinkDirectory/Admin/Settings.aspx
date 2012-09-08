<%@ Page Title="Settings" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="LinkDirectory.Admin.SettingsPage" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="AdminContent">

    <div class="in author">
        <h2>Site Settings</h2>
    </div>
    <div class="line"></div>

    <div class="in forms">
        <asp:Label ID="lblMessage" runat="server" />

        <p><strong>Site Name:</strong><br />
        <asp:TextBox ID="txtSiteName" runat="server" CssClass="box" /></p>

        <p><strong>Site URL:</strong><br />
        <asp:TextBox ID="txtSiteURL" runat="server" CssClass="box" /></p>

        <p><strong>Site Description:</strong><br />
        <asp:TextBox ID="txtSiteDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="box" /></p>

        <p><strong>Admin Email:</strong><br />
        <asp:TextBox ID="txtAdminEmail" runat="server" CssClass="box" /></p>

        <p><strong>Links Per Page:</strong><br />
        <asp:TextBox ID="txtLinksPerPage" runat="server" CssClass="box" Width="80" /></p>

        <p><strong>Auto Approve Links:</strong><br />
        <asp:CheckBox ID="chkAutoApprove" runat="server" Text="Yes, auto approve new submissions" /></p>

        <p><asp:Button ID="btnSave" runat="server" Text="SAVE SETTINGS" CssClass="com_btn" OnClick="btnSave_Click" /></p>
    </div>

</asp:Content>
