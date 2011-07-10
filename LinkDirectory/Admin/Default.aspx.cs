using System;
using System.Data;
using System.Web.UI;

namespace LinkDirectory.Admin
{
    public partial class AdminDefault : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                litTotalCategories.Text = DatabaseHelper.GetAllCategories().Rows.Count.ToString();
                litTotalLinks.Text = DatabaseHelper.CountAllLinks().ToString();
                litPendingLinks.Text = DatabaseHelper.GetPendingLinks().Rows.Count.ToString();
                litTotalUsers.Text = DatabaseHelper.CountUsers().ToString();

                // recent links
                DataTable recent = DatabaseHelper.GetAllLinks(10, 0);
                rptRecentLinks.DataSource = recent;
                rptRecentLinks.DataBind();
            }
        }
    }
}
