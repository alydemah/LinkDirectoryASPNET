using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LinkDirectory
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadRecentLinks();
                LoadSidebarLinks();
            }
        }

        private void LoadCategories()
        {
            DataTable categories = DatabaseHelper.GetParentCategories();

            // split into two columns
            int half = (int)Math.Ceiling(categories.Rows.Count / 2.0);

            DataTable leftTable = categories.Clone();
            DataTable rightTable = categories.Clone();

            for (int i = 0; i < categories.Rows.Count; i++)
            {
                if (i < half)
                    leftTable.ImportRow(categories.Rows[i]);
                else
                    rightTable.ImportRow(categories.Rows[i]);
            }

            rptCategoriesLeft.DataSource = leftTable;
            rptCategoriesLeft.DataBind();

            rptCategoriesRight.DataSource = rightTable;
            rptCategoriesRight.DataBind();
        }

        protected void rptCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView row = (DataRowView)e.Item.DataItem;
                int catId = Convert.ToInt32(row["CategoryID"]);

                Literal litSubcategories = (Literal)e.Item.FindControl("litSubcategories");
                DataTable subcats = DatabaseHelper.GetSubCategories(catId);

                string subcatHtml = "";
                int count = 0;
                foreach (DataRow sub in subcats.Rows)
                {
                    if (count >= 4) break;
                    if (count > 0) subcatHtml += ", ";
                    subcatHtml += "<a href='Category.aspx?id=" + sub["CategoryID"] + "'>" + sub["CategoryName"] + "</a>";
                    count++;
                }
                litSubcategories.Text = subcatHtml;
            }
        }

        private void LoadRecentLinks()
        {
            DataTable recent = DatabaseHelper.GetRecentLinks(10);

            int half = (int)Math.Ceiling(recent.Rows.Count / 2.0);

            DataTable leftTable = recent.Clone();
            DataTable rightTable = recent.Clone();

            for (int i = 0; i < recent.Rows.Count; i++)
            {
                if (i < half)
                    leftTable.ImportRow(recent.Rows[i]);
                else
                    rightTable.ImportRow(recent.Rows[i]);
            }

            rptRecentLeft.DataSource = leftTable;
            rptRecentLeft.DataBind();

            rptRecentRight.DataSource = rightTable;
            rptRecentRight.DataBind();
        }

        private void LoadSidebarLinks()
        {
            DataTable recent = DatabaseHelper.GetRecentLinks(15);
            rptRecentSidebar.DataSource = recent;
            rptRecentSidebar.DataBind();

            DataTable popular = DatabaseHelper.GetPopularLinks(15);
            rptPopularSidebar.DataSource = popular;
            rptPopularSidebar.DataBind();
        }

        protected string GetTagClass(int index)
        {
            string[] classes = { "h-02", "l-02", "", "h-01", "h-02" };
            return classes[index % classes.Length];
        }
    }
}
