using System;
using System.Data;
using System.Net.Mail;
using System.Web.UI;

namespace LinkDirectory.Admin
{
    public partial class EmailerPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text.Trim();
            string body = txtBody.Text.Trim();
            string sendTo = ddlSendTo.SelectedValue;

            if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(body))
            {
                lblMessage.Text = "<div class='check'><div class='bad'><img src='images/x.gif' alt='error' class='icon' />Subject and Message are required!</div></div>";
                return;
            }

            try
            {
                string fromEmail = DatabaseHelper.GetSetting("AdminEmail");
                string siteName = DatabaseHelper.GetSetting("SiteName");
                if (string.IsNullOrEmpty(fromEmail)) fromEmail = "admin@linkdirectory.com";
                if (string.IsNullOrEmpty(siteName)) siteName = "Link Directory";

                DataTable users = DatabaseHelper.GetAllUsers();
                int sent = 0;

                foreach (DataRow user in users.Rows)
                {
                    if (sendTo == "admins" && user["Role"].ToString() != "admin")
                        continue;

                    string email = user["Email"].ToString();
                    if (string.IsNullOrEmpty(email)) continue;

                    try
                    {
                        MailMessage msg = new MailMessage();
                        msg.From = new MailAddress(fromEmail, siteName);
                        msg.To.Add(email);
                        msg.Subject = subject;
                        msg.Body = body;
                        msg.IsBodyHtml = false;

                        SmtpClient smtp = new SmtpClient();
                        smtp.Send(msg);
                        sent++;
                    }
                    catch
                    {
                        // skip failed emails
                    }
                }

                lblMessage.Text = "<div class='check'><div class='good'><img src='images/check.gif' alt='check' class='icon' />Email sent to " + sent + " user(s)!</div></div>";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "<div class='check'><div class='bad'><img src='images/x.gif' alt='error' class='icon' />Error: " + ex.Message + "</div></div>";
            }
        }
    }
}
