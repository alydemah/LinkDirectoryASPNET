<%@ Page Title="Submit a Site" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Submit.aspx.cs" Inherits="LinkDirectory.SubmitPage" %>

<asp:Content ID="HeadContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div id="page" class="box">

        <p class="nomt">Please Note: Due to a lot of submissions it might take about 3-4 weeks for links to be reviewed.</p>

        <div class="title01-top"></div>
        <div class="title01">
            <div class="title01-in">
                <h3 class="ico-info">Please fill up all fields</h3>
            </div>
        </div>
        <div class="title01-bottom"></div>

        <asp:Label ID="lblMessage" runat="server" />

        <table class="nomt">
            <tr>
                <td style="width:120px;"><strong>Title:</strong></td>
                <td><asp:TextBox ID="txtTitle" runat="server" Width="400px" onmouseover="tooltip('Enter the title of your website');" onmouseout="hidetooltip()" /></td>
            </tr>
            <tr>
                <td><strong>URL:</strong></td>
                <td><asp:TextBox ID="txtURL" runat="server" Width="400px" Text="http://" onmouseover="tooltip('Enter the full URL of your website');" onmouseout="hidetooltip()" /></td>
            </tr>
            <tr>
                <td><strong>Email:</strong></td>
                <td><asp:TextBox ID="txtEmail" runat="server" Width="400px" onmouseover="tooltip('Enter your email address');" onmouseout="hidetooltip()" /></td>
            </tr>
            <tr>
                <td class="va-top"><strong>Category:</strong></td>
                <td>
                    <asp:DropDownList ID="ddlCategory" runat="server" Width="350px">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="va-top"><strong>Description:</strong></td>
                <td><asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="10" Columns="65" onmouseover="tooltip('Enter a description for your website. Max 500 characters.');" onmouseout="hidetooltip()" /></td>
            </tr>
        </table>

        <div class="title01-top"></div>
        <div class="title01">
            <div class="title01-in">
                <h3 class="ico-info">Submission Guidelines</h3>
            </div>
        </div>
        <div class="title01-bottom"></div>

        <ul class="ul-style01">
            <li>No porn sites, sex pills or sexual fetish websites</li>
            <li>No site redirects or doorway pages</li>
            <li>No illegal, violent, or hate sites</li>
            <li>No under construction sites. Website must be completed prior to submission</li>
            <li>No multiple submissions for the same site with a different inner links</li>
            <li>No excessive CAPITALISATION all or most of the words in the title or description</li>
            <li>No websites stuffed with adsense and adverts</li>
            <li>No keyword stuffed titles (keyword, keyword, keyword) must be a real title</li>
            <li>ONLY submit if your site is well built, and of good quality</li>
            <li>ONLY ENGLISH WEBSITES</li>
        </ul>

        <div class="title02-top" style="margin-top:20px;"></div>
        <div class="title02">
            <div class="title02-in">
                <p class="t-center"><asp:ImageButton ID="btnSubmit" runat="server" ImageUrl="~/images/button-submit.gif" OnClick="btnSubmit_Click" /></p>
            </div>
        </div>
        <div class="title02-bottom"></div>

    </div> <!-- /page -->

</asp:Content>
