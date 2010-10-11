using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LinkDirectory
{
    public partial class SubmitPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
            }
        }

        private void LoadCategories()
        {
            DataTable allCats = DatabaseHelper.GetAllCategories();

            // build hierarchical dropdown
            DataTable parents = DatabaseHelper.GetParentCategories();

            ddlCategory.Items.Clear();
            ddlCategory.Items.Add(new ListItem("-- Select Category --", "0"));

            foreach (DataRow parent in parents.Rows)
            {
                // add parent as optgroup-like item
                ddlCategory.Items.Add(new ListItem("== " + parent["CategoryName"].ToString() + " ==", parent["CategoryID"].ToString()));

                // add subcategories
                DataTable subcats = DatabaseHelper.GetSubCategories(Convert.ToInt32(parent["CategoryID"]));
                foreach (DataRow sub in subcats.Rows)
                {
                    ddlCategory.Items.Add(new ListItem("   " + sub["CategoryName"].ToString(), sub["CategoryID"].ToString()));
                }
            }
        }

        protected void btnSubmit_Click(object sender, ImageClickEventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string url = txtURL.Text.Trim();
            string email = txtEmail.Text.Trim();
            string description = txtDescription.Text.Trim();
            int categoryId = Convert.ToInt32(ddlCategory.SelectedValue);

            // validation
            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(url) || url == "http://" || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(description) || categoryId == 0)
            {
                lblMessage.Text = "<p style='color:red;'><strong>Error:</strong> Please fill in all fields and select a category!</p>";
                return;
            }

            if (description.Length > 500)
            {
                lblMessage.Text = "<p style='color:red;'><strong>Error:</strong> Description must be 500 characters or less!</p>";
                return;
            }

            // check if URL starts with http
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "http://" + url;
            }

            int userId = 0;
            if (Session["UserID"] != null)
            {
                userId = Convert.ToInt32(Session["UserID"]);
            }

            try
            {
                DatabaseHelper.AddLink(title, description, url, categoryId, email, userId);
                lblMessage.Text = "<p style='color:green;'><strong>Success!</strong> Your link has been submitted and is pending review. Thank you!</p>";

                // clear form
                txtTitle.Text = "";
                txtURL.Text = "http://";
                txtEmail.Text = "";
                txtDescription.Text = "";
                ddlCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "<p style='color:red;'><strong>Error:</strong> Something went wrong. Please try again later.</p>";
            }
        }
    }
}
