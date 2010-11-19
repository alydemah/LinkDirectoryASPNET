using System;
using System.Web.UI;

namespace LinkDirectory.Account
{
    public partial class RegisterPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // validation
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "<p style='color:red;'>Please fill in all required fields (Username, Email, Password)!</p>";
                return;
            }

            if (password.Length < 6)
            {
                lblMessage.Text = "<p style='color:red;'>Password must be at least 6 characters!</p>";
                return;
            }

            if (password != confirmPassword)
            {
                lblMessage.Text = "<p style='color:red;'>Passwords do not match!</p>";
                return;
            }

            bool success = DatabaseHelper.RegisterUser(username, password, email, firstName, lastName);
            if (success)
            {
                lblMessage.Text = "<p style='color:green;'>Registration successful! You can now <a href='Login.aspx'>login</a>.</p>";
                // clear form
                txtUsername.Text = "";
                txtEmail.Text = "";
                txtFirstName.Text = "";
                txtLastName.Text = "";
            }
            else
            {
                lblMessage.Text = "<p style='color:red;'>Username already exists or registration failed. Please try again.</p>";
            }
        }
    }
}
