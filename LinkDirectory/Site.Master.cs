using System;
using System.Data;
using System.Web;
using System.Web.UI;

namespace LinkDirectory
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // set footer stats
            litTotalLinks.Text = DatabaseHelper.CountTotalLinks().ToString();
            litTotalCategories.Text = DatabaseHelper.GetAllCategories().Rows.Count.ToString();

            // set search box value from query string
            if (!IsPostBack && Request.QueryString["q"] != null)
            {
                txtSearch.Text = Request.QueryString["q"];
            }
        }

        protected void btnSearch_Click(object sender, ImageClickEventArgs e)
        {
            string query = Server.HtmlEncode(txtSearch.Text.Trim());
            if (!string.IsNullOrEmpty(query))
            {
                Response.Redirect("~/Results.aspx?q=" + Server.UrlEncode(query));
            }
        }
    }
}
