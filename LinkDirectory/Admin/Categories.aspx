<%@ Page Title="Manage Categories" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="LinkDirectory.Admin.CategoriesAdmin" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="AdminContent">

    <div class="in author">
        <h2>Manage Categories</h2>
    </div>
    <div class="line"></div>

    <!-- Add Category Form -->
    <div class="in forms">
        <h3>Add New Category</h3>
        <asp:Label ID="lblMessage" runat="server" />

        <p><strong>Category Name:</strong><br />
        <asp:TextBox ID="txtCategoryName" runat="server" CssClass="box" /></p>

        <p><strong>Parent Category:</strong><br />
        <asp:DropDownList ID="ddlParent" runat="server" CssClass="box2" /></p>

        <p><strong>Description:</strong><br />
        <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="box" /></p>

        <p><strong>Meta Keywords:</strong><br />
        <asp:TextBox ID="txtMetaKeywords" runat="server" CssClass="box" /></p>

        <p><strong>Meta Description:</strong><br />
        <asp:TextBox ID="txtMetaDescription" runat="server" CssClass="box" /></p>

        <asp:HiddenField ID="hdnEditId" runat="server" Value="0" />

        <p><asp:Button ID="btnSave" runat="server" Text="ADD CATEGORY" CssClass="com_btn" OnClick="btnSave_Click" /></p>
    </div>

    <div class="line"></div>

    <!-- Categories List -->
    <div class="in">
        <h3>All Categories</h3>
        <table width="930" border="0" cellspacing="0" cellpadding="10" class="table_main">
            <tr style="background-color:#d9d8d8; font-size:14px;">
                <td width="50"><strong>ID</strong></td>
                <td width="250"><strong>Category Name</strong></td>
                <td width="200"><strong>Parent</strong></td>
                <td width="100"><strong>Links</strong></td>
                <td width="100"><strong>Hits</strong></td>
                <td width="200"><strong>Actions</strong></td>
            </tr>
            <asp:Repeater ID="rptCategories" runat="server">
                <ItemTemplate>
                    <tr class='<%# Container.ItemIndex % 2 == 0 ? "gray" : "" %>'>
                        <td><%# Eval("CategoryID") %></td>
                        <td><strong><%# Eval("CategoryName") %></strong></td>
                        <td><%# GetParentName(Eval("ParentID")) %></td>
                        <td><%# LinkDirectory.DatabaseHelper.CountLinksInCategory(Convert.ToInt32(Eval("CategoryID"))) %></td>
                        <td><%# Eval("Hits") %></td>
                        <td>
                            <a href='<%# "Categories.aspx?edit=" + Eval("CategoryID") %>'>EDIT</a>
                            <span class="v_line">|</span>
                            <a href='<%# "Categories.aspx?delete=" + Eval("CategoryID") %>' class="delete" onclick="return confirm('Are you sure you want to delete this category?');">DELETE</a>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </div>

</asp:Content>
