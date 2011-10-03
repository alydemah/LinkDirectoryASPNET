using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LinkDirectory.Admin
{
    public partial class CategoriesAdmin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // handle delete
                if (Request.QueryString["delete"] != null)
                {
                    int deleteId;
                    if (int.TryParse(Request.QueryString["delete"], out deleteId))
                    {
                        DatabaseHelper.DeleteCategory(deleteId);
                        lblMessage.Text = "<div class='check'><div class='good'><img src='images/check.gif' alt='check' class='icon' />Category deleted successfully!</div></div>";
                    }
                }

                // handle edit (load data into form)
                if (Request.QueryString["edit"] != null)
                {
                    int editId;
                    if (int.TryParse(Request.QueryString["edit"], out editId))
                    {
                        DataRow cat = DatabaseHelper.GetCategory(editId);
                        if (cat != null)
                        {
                            hdnEditId.Value = editId.ToString();
                            txtCategoryName.Text = cat["CategoryName"].ToString();
                            txtDescription.Text = cat["Description"] != DBNull.Value ? cat["Description"].ToString() : "";
                            txtMetaKeywords.Text = cat["MetaKeywords"] != DBNull.Value ? cat["MetaKeywords"].ToString() : "";
                            txtMetaDescription.Text = cat["MetaDescription"] != DBNull.Value ? cat["MetaDescription"].ToString() : "";
                            btnSave.Text = "UPDATE CATEGORY";
                        }
                    }
                }

                LoadParentDropdown();
                LoadCategories();
            }
        }

        private void LoadParentDropdown()
        {
            ddlParent.Items.Clear();
            ddlParent.Items.Add(new ListItem("-- No Parent (Top Level) --", "0"));

            DataTable parents = DatabaseHelper.GetParentCategories();
            foreach (DataRow row in parents.Rows)
            {
                ddlParent.Items.Add(new ListItem(row["CategoryName"].ToString(), row["CategoryID"].ToString()));
            }

            // set selected if editing
            if (hdnEditId.Value != "0")
            {
                DataRow cat = DatabaseHelper.GetCategory(Convert.ToInt32(hdnEditId.Value));
                if (cat != null)
                {
                    ListItem item = ddlParent.Items.FindByValue(cat["ParentID"].ToString());
                    if (item != null) item.Selected = true;
                }
            }
        }

        private void LoadCategories()
        {
            DataTable allCats = DatabaseHelper.GetAllCategories();
            rptCategories.DataSource = allCats;
            rptCategories.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtCategoryName.Text.Trim();
            string description = txtDescription.Text.Trim();
            int parentId = Convert.ToInt32(ddlParent.SelectedValue);
            string metaKeywords = txtMetaKeywords.Text.Trim();
            string metaDescription = txtMetaDescription.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                lblMessage.Text = "<div class='check'><div class='bad'><img src='images/x.gif' alt='error' class='icon' />Category name is required!</div></div>";
                return;
            }

            int editId = Convert.ToInt32(hdnEditId.Value);

            if (editId > 0)
            {
                DatabaseHelper.UpdateCategory(editId, name, description, parentId, metaKeywords, metaDescription);
                lblMessage.Text = "<div class='check'><div class='good'><img src='images/check.gif' alt='check' class='icon' />Category updated successfully!</div></div>";
            }
            else
            {
                DatabaseHelper.AddCategory(name, description, parentId, metaKeywords, metaDescription);
                lblMessage.Text = "<div class='check'><div class='good'><img src='images/check.gif' alt='check' class='icon' />Category added successfully!</div></div>";
            }

            // reset form
            txtCategoryName.Text = "";
            txtDescription.Text = "";
            txtMetaKeywords.Text = "";
            txtMetaDescription.Text = "";
            hdnEditId.Value = "0";
            btnSave.Text = "ADD CATEGORY";

            LoadParentDropdown();
            LoadCategories();
        }

        protected string GetParentName(object parentId)
        {
            int pid = Convert.ToInt32(parentId);
            if (pid == 0) return "(Top Level)";

            DataRow parent = DatabaseHelper.GetCategory(pid);
            if (parent != null) return parent["CategoryName"].ToString();
            return "";
        }
    }
}
