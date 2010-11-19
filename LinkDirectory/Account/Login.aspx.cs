using System;
using System.Data;
using System.Web;
using System.Web.UI;

namespace LinkDirectory.Account
{
    public partial class LoginPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // redirect if already logged in
            if (Session["UserID"] != null)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "<p style='color:red;'>Please enter both username and password!</p>";
                return;
            }

            DataRow user = DatabaseHelper.AuthenticateUser(username, password);
            if (user != null)
            {
                Session["UserID"] = user["UserID"];
                Session["UserLogin"] = user["Login"];
                Session["UserRole"] = user["Role"];
                Session["UserEmail"] = user["Email"];

                // redirect to return url or default
                string returnUrl = Request.QueryString["ReturnUrl"];
                if (!string.IsNullOrEmpty(returnUrl))
                    Response.Redirect(returnUrl);
                else
                    Response.Redirect("~/Default.aspx");
            }
            else
            {
                lblMessage.Text = "<p style='color:red;'>Invalid username or password!</p>";
            }
        }
    }
}
