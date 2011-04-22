using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LinkDirectory
{
    public partial class SitemapPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataTable cats = DatabaseHelper.GetParentCategories();
                rptCategories.DataSource = cats;
                rptCategories.DataBind();
            }
        }

        protected void rptCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView row = (DataRowView)e.Item.DataItem;
                int catId = Convert.ToInt32(row["CategoryID"]);
                Repeater rptSubCats = (Repeater)e.Item.FindControl("rptSubCats");
                DataTable subs = DatabaseHelper.GetSubCategories(catId);
                rptSubCats.DataSource = subs;
                rptSubCats.DataBind();
            }
        }
    }
}
