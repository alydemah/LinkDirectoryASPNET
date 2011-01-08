<%@ Page Title="Help" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Help.aspx.cs" Inherits="LinkDirectory.HelpPage" %>

<asp:Content ID="HeadContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div id="page" class="box">

        <div class="title01-top"></div>
        <div class="title01">
            <div class="title01-in">
                <h3 class="ico-info">Help</h3>
            </div>
        </div>
        <div class="title01-bottom"></div>

        <h4>How to use Link Directory</h4>
        <p>Link Directory is organized into categories and subcategories. You can browse the directory by clicking on categories on the homepage, or use the search bar to find specific websites.</p>

        <h4>Browsing Categories</h4>
        <p>On the homepage, you will see the main categories listed with their subcategories. Click on any category to see the websites listed under it. Each category page shows subcategories and listings with pagination.</p>

        <h4>Searching</h4>
        <p>Use the search bar at the top of any page to search for websites by title, description, or URL. Results are displayed with pagination for easy browsing.</p>

        <h4>Submitting a Website</h4>
        <ol>
            <li>Click on "Submit a Site" from the homepage</li>
            <li>Fill in your website title, URL, email, category, and description</li>
            <li>Read and follow the submission guidelines</li>
            <li>Click Submit</li>
            <li>Wait for approval (3-4 weeks)</li>
        </ol>

        <h4>Creating an Account</h4>
        <p>You can create a free account to track your submissions. Click on "Register" in the top right corner and fill in the registration form.</p>

        <h4>Need More Help?</h4>
        <p>If you need additional assistance, please visit our <a href="Faq.aspx">FAQ page</a> or <a href="Contact.aspx">contact us</a>.</p>

    </div>

</asp:Content>
