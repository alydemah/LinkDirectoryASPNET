using System;
using System.Data;
using System.Web.UI;

namespace LinkDirectory
{
    public partial class ResultsPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string query = Request.QueryString["q"];
                if (string.IsNullOrEmpty(query))
                {
                    litResultInfo.Text = "<p class=\"nomt\">Please enter a search term.</p>";
                    pnlResults.Visible = false;
                    return;
                }

                query = Server.HtmlEncode(query);
                Page.Title = "Search Results for \"" + query + "\" - Link Directory";

                int page = 1;
                if (Request.QueryString["page"] != null)
                    int.TryParse(Request.QueryString["page"], out page);
                if (page < 1) page = 1;

                int linksPerPage = 10;
                int offset = (page - 1) * linksPerPage;

                int totalResults = DatabaseHelper.CountSearchResults(query);
                int totalPages = (int)Math.Ceiling((double)totalResults / linksPerPage);

                litResultInfo.Text = "<p class=\"nomt\">Results <strong>" + (offset + 1) + " - " + Math.Min(offset + linksPerPage, totalResults) + "</strong> of about <strong>" + totalResults.ToString("N0") + "</strong> for \"" + query + "\".</p>";

                DataTable results = DatabaseHelper.SearchLinks(query, linksPerPage, offset);

                if (results.Rows.Count > 0)
                {
                    rptResults.DataSource = results;
                    rptResults.DataBind();
                }
                else
                {
                    pnlResults.Visible = false;
                    pnlNoResults.Visible = true;
                }

                // pagination
                string paginationHtml = BuildPagination(query, page, totalPages);
                litPaginationTop.Text = paginationHtml;
                litPaginationBottom.Text = paginationHtml;
            }
        }

        private string BuildPagination(string query, int currentPage, int totalPages)
        {
            if (totalPages <= 1) return "";

            string encodedQuery = Server.UrlEncode(query);
            string html = "<div class=\"title01-top\"></div><div class=\"title01\"><div class=\"title01-in\"><p class=\"pagination\">";

            if (currentPage > 1)
                html += "<a href='Results.aspx?q=" + encodedQuery + "&page=" + (currentPage - 1) + "'>&laquo; Previous</a> &nbsp;";

            int maxPages = Math.Min(totalPages, 10);
            for (int i = 1; i <= maxPages; i++)
            {
                if (i == currentPage)
                    html += "<strong>" + i + "</strong><span class=\"noscreen\">,</span> ";
                else
                    html += "<a href='Results.aspx?q=" + encodedQuery + "&page=" + i + "'>" + i + "</a><span class=\"noscreen\">,</span> ";
            }

            if (currentPage < totalPages)
                html += "&nbsp; <a href='Results.aspx?q=" + encodedQuery + "&page=" + (currentPage + 1) + "'>Next &raquo;</a>";

            html += "</p></div></div><div class=\"title01-bottom\"></div>";
            return html;
        }
    }
}
