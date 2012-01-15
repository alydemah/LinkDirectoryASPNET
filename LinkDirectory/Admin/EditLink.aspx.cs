using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LinkDirectory.Admin
{
    public partial class EditLinkPage : System.Web.UI.Page
    {
        private int linkId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out linkId);

            if (linkId == 0)
            {
                Response.Redirect("Links.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCategories();
                LoadLink();
            }
        }

        private void LoadCategories()
        {
            DataTable parents = DatabaseHelper.GetParentCategories();
            ddlCategory.Items.Clear();

            foreach (DataRow parent in parents.Rows)
            {
                ddlCategory.Items.Add(new ListItem("== " + parent["CategoryName"].ToString() + " ==", parent["CategoryID"].ToString()));
                DataTable subcats = DatabaseHelper.GetSubCategories(Convert.ToInt32(parent["CategoryID"]));
                foreach (DataRow sub in subcats.Rows)
                {
                    ddlCategory.Items.Add(new ListItem("   " + sub["CategoryName"].ToString(), sub["CategoryID"].ToString()));
                }
            }
        }

        private void LoadLink()
        {
            DataRow link = DatabaseHelper.GetLink(linkId);
            if (link == null)
            {
                Response.Redirect("Links.aspx");
                return;
            }

            txtTitle.Text = link["Title"].ToString();
            txtURL.Text = link["URL"].ToString();
            txtDescription.Text = link["Description"] != DBNull.Value ? link["Description"].ToString() : "";
            chkApproved.Checked = Convert.ToInt32(link["Approved"]) == 1;
            chkFeatured.Checked = Convert.ToInt32(link["Featured"]) == 1;

            ListItem item = ddlCategory.Items.FindByValue(link["CategoryID"].ToString());
            if (item != null) item.Selected = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string url = txtURL.Text.Trim();
            string description = txtDescription.Text.Trim();
            int categoryId = Convert.ToInt32(ddlCategory.SelectedValue);
            int approved = chkApproved.Checked ? 1 : 0;
            int featured = chkFeatured.Checked ? 1 : 0;

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(url))
            {
                lblMessage.Text = "<div class='check'><div class='bad'><img src='images/x.gif' alt='error' class='icon' />Title and URL are required!</div></div>";
                return;
            }

            DatabaseHelper.UpdateLink(linkId, title, description, url, categoryId, approved, featured);
            lblMessage.Text = "<div class='check'><div class='good'><img src='images/check.gif' alt='check' class='icon' />Link updated successfully!</div></div>";
        }
    }
}
