using System;
using System.Data;
using System.Web.UI;

namespace LinkDirectory
{
    public partial class CategoryPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int catId = 0;
                if (Request.QueryString["id"] != null)
                {
                    int.TryParse(Request.QueryString["id"], out catId);
                }

                if (catId == 0)
                {
                    Response.Redirect("Default.aspx");
                    return;
                }

                DataRow category = DatabaseHelper.GetCategory(catId);
                if (category == null)
                {
                    Response.Redirect("Default.aspx");
                    return;
                }

                // increment hits
                DatabaseHelper.IncrementCategoryHits(catId);

                // set page title
                Page.Title = category["CategoryName"].ToString() + " - Link Directory";
                litCategoryName.Text = category["CategoryName"].ToString();

                // breadcrumb
                int parentId = Convert.ToInt32(category["ParentID"]);
                if (parentId > 0)
                {
                    DataRow parent = DatabaseHelper.GetCategory(parentId);
                    if (parent != null)
                    {
                        litBreadcrumb.Text = "<a href='Category.aspx?id=" + parent["CategoryID"] + "'>" + parent["CategoryName"] + "</a> &raquo; <strong>" + category["CategoryName"] + "</strong>";
                    }
                }
                else
                {
                    litBreadcrumb.Text = "<strong>" + category["CategoryName"] + "</strong>";
                }

                // description
                if (category["Description"] != DBNull.Value && !string.IsNullOrEmpty(category["Description"].ToString()))
                {
                    litDescription.Text = "<p>" + category["Description"].ToString() + "</p>";
                }

                // subcategories
                DataTable subcats = DatabaseHelper.GetSubCategories(catId);
                if (subcats.Rows.Count > 0)
                {
                    pnlSubcategories.Visible = true;
                    rptSubcategories.DataSource = subcats;
                    rptSubcategories.DataBind();
                }

                // pagination
                int page = 1;
                if (Request.QueryString["page"] != null)
                {
                    int.TryParse(Request.QueryString["page"], out page);
                }
                if (page < 1) page = 1;

                int linksPerPage = 10;
                int offset = (page - 1) * linksPerPage;
                int totalLinks = DatabaseHelper.CountLinksInCategory(catId);
                int totalPages = (int)Math.Ceiling((double)totalLinks / linksPerPage);

                litResultsRange.Text = (offset + 1) + " - " + Math.Min(offset + linksPerPage, totalLinks);
                litTotalResults.Text = totalLinks.ToString();

                // build pagination html
                string paginationHtml = BuildPagination(catId, page, totalPages);
                litPaginationTop.Text = paginationHtml;
                litPaginationBottom.Text = paginationHtml;

                // featured links
                DataTable featured = DatabaseHelper.GetFeaturedLinks(catId, 3);
                if (featured.Rows.Count > 0)
                {
                    pnlFeatured.Visible = true;
                    rptFeatured.DataSource = featured;
                    rptFeatured.DataBind();
                }

                // regular links
                DataTable links = DatabaseHelper.GetLinksInCategory(catId, linksPerPage, offset);
                if (links.Rows.Count > 0)
                {
                    rptLinks.DataSource = links;
                    rptLinks.DataBind();
                }
                else
                {
                    pnlLinks.Visible = false;
                    pnlNoLinks.Visible = true;
                }
            }
        }

        private string BuildPagination(int catId, int currentPage, int totalPages)
        {
            if (totalPages <= 1) return "";

            string html = "<div class=\"title01-top\"></div><div class=\"title01\"><div class=\"title01-in\"><p class=\"pagination\">";

            if (currentPage > 1)
                html += "<a href='Category.aspx?id=" + catId + "&page=" + (currentPage - 1) + "'>&laquo; Previous</a> &nbsp;";

            for (int i = 1; i <= totalPages; i++)
            {
                if (i == currentPage)
                    html += "<strong>" + i + "</strong><span class=\"noscreen\">,</span> ";
                else
                    html += "<a href='Category.aspx?id=" + catId + "&page=" + i + "'>" + i + "</a><span class=\"noscreen\">,</span> ";
            }

            if (currentPage < totalPages)
                html += "&nbsp; <a href='Category.aspx?id=" + catId + "&page=" + (currentPage + 1) + "'>Next &raquo;</a>";

            html += "</p></div></div><div class=\"title01-bottom\"></div>";
            return html;
        }
    }
}
