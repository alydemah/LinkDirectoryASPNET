<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Detail.aspx.cs" Inherits="LinkDirectory.DetailPage" %>

<asp:Content ID="HeadContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <div id="page" class="box">

        <div class="title01-top"></div>
        <div class="title01">
            <div class="title01-in">
                <p class="f-right noprint"><a href="javascript:window.print()">Print</a></p>
                <h2 class="ico-info"><asp:Literal ID="litTitle" runat="server" /></h2>
            </div>
        </div>
        <div class="title01-bottom"></div>

        <!-- Website -->
        <p class="bigger bb">Web: <strong><asp:HyperLink ID="lnkURL" runat="server" CssClass="high" Target="_blank" /></strong></p>
        <p class="bigger"><asp:Literal ID="litDesc" runat="server" /></p>

        <!-- Category -->
        <h5>Category:</h5>
        <ul class="ul-folder">
            <asp:Literal ID="litCategories" runat="server" />
        </ul>

        <!-- Link Info -->
        <p>
            <strong>Added:</strong> <asp:Literal ID="litDateAdded" runat="server" /><br />
            <strong>Hits:</strong> <asp:Literal ID="litHits" runat="server" /><br />
            <strong>Rating:</strong> <asp:Literal ID="litRating" runat="server" /> / 5
        </p>

        <!-- Rate this link -->
        <asp:Panel ID="pnlRate" runat="server">
        <p><strong>Rate this link:</strong>
            <asp:LinkButton ID="btnRate1" runat="server" Text="1" OnClick="btnRate_Click" CommandArgument="1" /> |
            <asp:LinkButton ID="btnRate2" runat="server" Text="2" OnClick="btnRate_Click" CommandArgument="2" /> |
            <asp:LinkButton ID="btnRate3" runat="server" Text="3" OnClick="btnRate_Click" CommandArgument="3" /> |
            <asp:LinkButton ID="btnRate4" runat="server" Text="4" OnClick="btnRate_Click" CommandArgument="4" /> |
            <asp:LinkButton ID="btnRate5" runat="server" Text="5" OnClick="btnRate_Click" CommandArgument="5" />
        </p>
        <asp:Label ID="lblRateMsg" runat="server" ForeColor="Green" />
        </asp:Panel>

        <div class="box bt">
            <!-- Link Details -->
            <div class="col30">
                <h3>Link Info:</h3>
                <p class="bigger">
                    <strong>Domain:</strong> <asp:Literal ID="litDomain" runat="server" /><br />
                    <strong>Page Rank:</strong> <asp:Literal ID="litPageRank" runat="server" /><br />
                    <strong>Status:</strong> <asp:Literal ID="litStatus" runat="server" />
                </p>
            </div>

            <!-- Report form -->
            <div class="col70 f-right noprint">
                <h3>Report this link:</h3>
                <asp:Label ID="lblContactMsg" runat="server" />
                <table class="table-style01 nomt">
                    <tr>
                        <td style="width:85px;"><label>Your e-mail:</label></td>
                        <td><asp:TextBox ID="txtEmail" runat="server" Width="250px" /></td>
                    </tr>
                    <tr>
                        <td class="va-top"><strong><label>Message:</label></strong></td>
                        <td><asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="5" Columns="58" /></td>
                    </tr>
                    <tr>
                        <td colspan="2" class="t-right"><asp:ImageButton ID="btnSend" runat="server" ImageUrl="~/images/button-send.gif" OnClick="btnSend_Click" /></td>
                    </tr>
                </table>
            </div>
        </div>

        <hr class="noscreen" />

        <!-- More links in category -->
        <asp:Panel ID="pnlMoreLinks" runat="server" Visible="false">
            <div class="title01-top"></div>
            <div class="title01">
                <div class="title01-in">
                    <h3 class="ico-list">More links in this category</h3>
                </div>
            </div>
            <div class="title01-bottom"></div>

            <ol class="results">
                <asp:Repeater ID="rptMoreLinks" runat="server">
                    <ItemTemplate>
                        <li>
                            <h4><a href='<%# Eval("URL") %>' target="_blank"><%# Eval("Title") %></a> &ndash; <span><a href='<%# "Detail.aspx?id=" + Eval("LinkID") %>' class="ico-card">Details</a></span></h4>
                            <p><span class="high"><%# Eval("URL") %></span><br />
                            <%# Eval("Description") %><br />
                            <span class="nonhigh">Category: <a href='<%# "Category.aspx?id=" + Eval("CategoryID") %>' class="folder"><%# Eval("CategoryName") %></a></span></p>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ol>
        </asp:Panel>

    </div> <!-- /page -->

</asp:Content>
