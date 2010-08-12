using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LinkDirectory
{
    public partial class DetailPage : System.Web.UI.Page
    {
        private int linkId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
            {
                int.TryParse(Request.QueryString["id"], out linkId);
            }

            if (linkId == 0)
            {
                Response.Redirect("Default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadLinkDetails();
            }
        }

        private void LoadLinkDetails()
        {
            DataRow link = DatabaseHelper.GetLink(linkId);
            if (link == null)
            {
                Response.Redirect("Default.aspx");
                return;
            }

            // increment hits
            DatabaseHelper.IncrementLinkHits(linkId);

            Page.Title = link["Title"].ToString() + " - Link Directory";
            litTitle.Text = link["Title"].ToString();
            lnkURL.NavigateUrl = link["URL"].ToString();
            lnkURL.Text = link["URL"].ToString();
            litDesc.Text = link["Description"].ToString();

            litDateAdded.Text = link["DateAdded"] != DBNull.Value ? link["DateAdded"].ToString() : "N/A";
            litHits.Text = link["Hits"].ToString();
            litRating.Text = link["Rating"] != DBNull.Value ? Convert.ToDouble(link["Rating"]).ToString("0.0") : "0.0";
            litDomain.Text = link["Domain"] != DBNull.Value ? link["Domain"].ToString() : "";
            litPageRank.Text = link["PageRank"].ToString();
            litStatus.Text = Convert.ToInt32(link["Valid"]) == 1 ? "Active" : "Inactive";

            // category breadcrumb
            int catId = Convert.ToInt32(link["CategoryID"]);
            DataRow category = DatabaseHelper.GetCategory(catId);
            if (category != null)
            {
                string catHtml = "";
                if (Convert.ToInt32(category["ParentID"]) > 0)
                {
                    DataRow parentCat = DatabaseHelper.GetCategory(Convert.ToInt32(category["ParentID"]));
                    if (parentCat != null)
                    {
                        catHtml += "<li><a href='Category.aspx?id=" + parentCat["CategoryID"] + "'>" + parentCat["CategoryName"] + "</a></li>";
                    }
                }
                catHtml += "<li><a href='Category.aspx?id=" + category["CategoryID"] + "'>" + category["CategoryName"] + "</a></li>";
                litCategories.Text = catHtml;
            }

            // more links in same category
            DataTable moreLinks = DatabaseHelper.GetLinksInCategory(catId, 5, 0);
            // filter out current link
            DataTable filtered = moreLinks.Clone();
            foreach (DataRow row in moreLinks.Rows)
            {
                if (Convert.ToInt32(row["LinkID"]) != linkId)
                {
                    filtered.ImportRow(row);
                }
            }

            if (filtered.Rows.Count > 0)
            {
                // need to add CategoryName column
                if (!filtered.Columns.Contains("CategoryName"))
                {
                    filtered.Columns.Add("CategoryName", typeof(string));
                }
                if (category != null)
                {
                    foreach (DataRow row in filtered.Rows)
                    {
                        row["CategoryName"] = category["CategoryName"];
                    }
                }

                pnlMoreLinks.Visible = true;
                rptMoreLinks.DataSource = filtered;
                rptMoreLinks.DataBind();
            }
        }

        protected void btnRate_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            int rating = Convert.ToInt32(btn.CommandArgument);
            string userIP = Request.UserHostAddress;
            DatabaseHelper.RateLink(linkId, rating, userIP);
            lblRateMsg.Text = "Thank you for rating!";

            // refresh rating display
            DataRow link = DatabaseHelper.GetLink(linkId);
            if (link != null)
            {
                litRating.Text = link["Rating"] != DBNull.Value ? Convert.ToDouble(link["Rating"]).ToString("0.0") : "0.0";
            }
        }

        protected void btnSend_Click(object sender, ImageClickEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(message))
            {
                lblContactMsg.Text = "<p style='color:red;'>Please fill in all fields!</p>";
            }
            else
            {
                // in real app would send email here
                lblContactMsg.Text = "<p style='color:green;'>Your report has been sent. Thank you!</p>";
                txtEmail.Text = "";
                txtMessage.Text = "";
            }
        }
    }
}
