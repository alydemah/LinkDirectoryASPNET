using System;
using System.Data;
using System.Web.UI;

namespace LinkDirectory.Admin
{
    public partial class LinksAdmin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // handle approve
                if (Request.QueryString["approve"] != null)
                {
                    int approveId;
                    if (int.TryParse(Request.QueryString["approve"], out approveId))
                    {
                        DatabaseHelper.ApproveLink(approveId);
                        lblMessage.Text = "<div class='in'><div class='check'><div class='good'><img src='images/check.gif' alt='check' class='icon' />Link approved!</div></div></div>";
                    }
                }

                // handle delete
                if (Request.QueryString["delete"] != null)
                {
                    int deleteId;
                    if (int.TryParse(Request.QueryString["delete"], out deleteId))
                    {
                        DatabaseHelper.DeleteLink(deleteId);
                        lblMessage.Text = "<div class='in'><div class='check'><div class='good'><img src='images/check.gif' alt='check' class='icon' />Link deleted!</div></div></div>";
                    }
                }

                LoadLinks();
            }
        }

        private void LoadLinks()
        {
            string filter = Request.QueryString["filter"];
            DataTable links;

            if (filter == "pending")
            {
                links = DatabaseHelper.GetPendingLinks();
            }
            else
            {
                links = DatabaseHelper.GetAllLinks(100, 0);
            }

            rptLinks.DataSource = links;
            rptLinks.DataBind();
        }
    }
}
