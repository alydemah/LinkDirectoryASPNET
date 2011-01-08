using System;
using System.Web.UI;

namespace LinkDirectory
{
    public partial class ContactPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = txtBody.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(body))
            {
                lblMessage.Text = "<p style='color:red;'>Please fill in all required fields!</p>";
                return;
            }

            // in a real application we would send an email here
            lblMessage.Text = "<p style='color:green;'>Thank you! Your message has been sent. We will get back to you soon.</p>";
            txtName.Text = "";
            txtEmail.Text = "";
            txtSubject.Text = "";
            txtBody.Text = "";
        }
    }
}
