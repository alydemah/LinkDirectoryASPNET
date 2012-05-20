using System;
using System.Data;
using System.Web.UI;

namespace LinkDirectory.Admin
{
    public partial class UsersAdmin : System.Web.UI.Page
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
                        // dont let them delete themselves
                        if (deleteId.ToString() == Session["UserID"].ToString())
                        {
                            lblMessage.Text = "<div class='in'><div class='check'><div class='bad'><img src='images/x.gif' alt='error' class='icon' />You cannot delete yourself!</div></div></div>";
                        }
                        else
                        {
                            DatabaseHelper.DeleteUser(deleteId);
                            lblMessage.Text = "<div class='in'><div class='check'><div class='good'><img src='images/check.gif' alt='check' class='icon' />User deleted!</div></div></div>";
                        }
                    }
                }

                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            DataTable users = DatabaseHelper.GetAllUsers();
            rptUsers.DataSource = users;
            rptUsers.DataBind();
        }
    }
}
