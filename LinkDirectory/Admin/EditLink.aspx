<%@ Page Title="Edit Link" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="EditLink.aspx.cs" Inherits="LinkDirectory.Admin.EditLinkPage" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="AdminContent">

    <div class="in author">
        <h2>Edit Link</h2>
    </div>
    <div class="line"></div>

    <div class="in forms">
        <asp:Label ID="lblMessage" runat="server" />

        <p><strong>Title:</strong><br />
        <asp:TextBox ID="txtTitle" runat="server" CssClass="box" /></p>

        <p><strong>URL:</strong><br />
        <asp:TextBox ID="txtURL" runat="server" CssClass="box" /></p>

        <p><strong>Description:</strong><br />
        <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="5" CssClass="box" /></p>

        <p><strong>Category:</strong><br />
        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="box2" /></p>

        <p><strong>Approved:</strong><br />
        <asp:CheckBox ID="chkApproved" runat="server" /></p>

        <p><strong>Featured:</strong><br />
        <asp:CheckBox ID="chkFeatured" runat="server" /></p>

        <p><asp:Button ID="btnSave" runat="server" Text="SAVE CHANGES" CssClass="com_btn" OnClick="btnSave_Click" /></p>
    </div>

</asp:Content>
