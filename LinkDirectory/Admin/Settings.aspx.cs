using System;
using System.Web.UI;

namespace LinkDirectory.Admin
{
    public partial class SettingsPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSettings();
            }
        }

        private void LoadSettings()
        {
            txtSiteName.Text = DatabaseHelper.GetSetting("SiteName");
            txtSiteURL.Text = DatabaseHelper.GetSetting("SiteURL");
            txtSiteDescription.Text = DatabaseHelper.GetSetting("SiteDescription");
            txtAdminEmail.Text = DatabaseHelper.GetSetting("AdminEmail");
            txtLinksPerPage.Text = DatabaseHelper.GetSetting("LinksPerPage");

            string autoApprove = DatabaseHelper.GetSetting("AutoApprove");
            chkAutoApprove.Checked = (autoApprove == "1" || autoApprove == "true");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            DatabaseHelper.UpdateSetting("SiteName", txtSiteName.Text.Trim());
            DatabaseHelper.UpdateSetting("SiteURL", txtSiteURL.Text.Trim());
            DatabaseHelper.UpdateSetting("SiteDescription", txtSiteDescription.Text.Trim());
            DatabaseHelper.UpdateSetting("AdminEmail", txtAdminEmail.Text.Trim());
            DatabaseHelper.UpdateSetting("LinksPerPage", txtLinksPerPage.Text.Trim());
            DatabaseHelper.UpdateSetting("AutoApprove", chkAutoApprove.Checked ? "1" : "0");

            lblMessage.Text = "<div class='check'><div class='good'><img src='images/check.gif' alt='check' class='icon' />Settings saved!</div></div>";
        }
    }
}
