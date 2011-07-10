using System;
using System.Web;
using System.Web.UI;

namespace LinkDirectory.Admin
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // check if user is admin
            if (Session["UserID"] == null || Session["UserRole"] == null || Session["UserRole"].ToString() != "admin")
            {
                Response.Redirect("~/Account/Login.aspx");
            }
        }

        protected string GetActiveClass(string pageName)
        {
            string currentPage = System.IO.Path.GetFileNameWithoutExtension(Request.Url.AbsolutePath);
            if (currentPage.Equals(pageName, StringComparison.OrdinalIgnoreCase))
                return "active";
            return "";
        }
    }
}
