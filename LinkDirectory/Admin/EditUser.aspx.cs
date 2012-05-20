using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LinkDirectory.Admin
{
    public partial class EditUserPage : System.Web.UI.Page
    {
        private int userId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
                int.TryParse(Request.QueryString["id"], out userId);

            if (userId == 0)
            {
                Response.Redirect("Users.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUser();
            }
        }

        private void LoadUser()
        {
            DataRow user = DatabaseHelper.GetUser(userId);
            if (user == null)
            {
                Response.Redirect("Users.aspx");
                return;
            }

            txtUsername.Text = user["Login"].ToString();
            txtEmail.Text = user["Email"].ToString();

            string role = user["Role"].ToString();
            ListItem item = ddlRole.Items.FindByValue(role);
            if (item != null) item.Selected = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = ddlRole.SelectedValue;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email))
            {
                lblMessage.Text = "<div class='check'><div class='bad'><img src='images/x.gif' alt='error' class='icon' />Username and Email are required!</div></div>";
                return;
            }

            DatabaseHelper.UpdateUser(userId, username, email, role);

            // update password if they typed one
            if (!string.IsNullOrEmpty(password))
            {
                DatabaseHelper.UpdateUserPassword(userId, password);
            }

            lblMessage.Text = "<div class='check'><div class='good'><img src='images/check.gif' alt='check' class='icon' />User updated successfully!</div></div>";
        }
    }
}
