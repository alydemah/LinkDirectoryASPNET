using System;
using System.Data;
using System.Web.UI;

namespace LinkDirectory
{
    public partial class LatestPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int page = 1;
                if (Request.QueryString["page"] != null)
                    int.TryParse(Request.QueryString["page"], out page);
                if (page < 1) page = 1;

                int linksPerPage = 20;
                int offset = (page - 1) * linksPerPage;

                DataTable links = DatabaseHelper.GetRecentLinks(linksPerPage);
                rptLatest.DataSource = links;
                rptLatest.DataBind();

                int totalLinks = DatabaseHelper.CountTotalLinks();
                int totalPages = (int)Math.Ceiling((double)totalLinks / linksPerPage);

                string pagination = BuildPagination(page, totalPages);
                litPaginationTop.Text = pagination;
                litPaginationBottom.Text = pagination;
            }
        }

        private string BuildPagination(int currentPage, int totalPages)
        {
            if (totalPages <= 1) return "";

            string html = "<div class=\"title01-top\"></div><div class=\"title01\"><div class=\"title01-in\"><p class=\"pagination\">";

            if (currentPage > 1)
                html += "<a href='Latest.aspx?page=" + (currentPage - 1) + "'>&laquo; Previous</a> &nbsp;";

            for (int i = 1; i <= Math.Min(totalPages, 10); i++)
            {
                if (i == currentPage)
                    html += "<strong>" + i + "</strong><span class=\"noscreen\">,</span> ";
                else
                    html += "<a href='Latest.aspx?page=" + i + "'>" + i + "</a><span class=\"noscreen\">,</span> ";
            }

            if (currentPage < totalPages)
                html += "&nbsp; <a href='Latest.aspx?page=" + (currentPage + 1) + "'>Next &raquo;</a>";

            html += "</p></div></div><div class=\"title01-bottom\"></div>";
            return html;
        }
    }
}
