using System;
using System.Data;
using System.Text;
using System.Web;

namespace LinkDirectory
{
    public partial class RssPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.ContentType = "text/xml";
            Response.ContentEncoding = Encoding.UTF8;

            string siteName = DatabaseHelper.GetSetting("site_name");
            string siteUrl = DatabaseHelper.GetSetting("site_url");
            string siteDesc = DatabaseHelper.GetSetting("site_description");
            if (string.IsNullOrEmpty(siteName)) siteName = "Link Directory";
            if (string.IsNullOrEmpty(siteUrl)) siteUrl = "http://www.linkdirectory.com";
            if (string.IsNullOrEmpty(siteDesc)) siteDesc = "Latest links from our directory";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<rss version=\"2.0\">");
            sb.AppendLine("<channel>");
            sb.AppendLine("<title>" + HttpUtility.HtmlEncode(siteName) + "</title>");
            sb.AppendLine("<link>" + HttpUtility.HtmlEncode(siteUrl) + "</link>");
            sb.AppendLine("<description>" + HttpUtility.HtmlEncode(siteDesc) + "</description>");
            sb.AppendLine("<language>en-us</language>");

            DataTable links = DatabaseHelper.GetRecentLinks(20);
            foreach (DataRow link in links.Rows)
            {
                sb.AppendLine("<item>");
                sb.AppendLine("<title>" + HttpUtility.HtmlEncode(link["Title"].ToString()) + "</title>");
                sb.AppendLine("<link>" + HttpUtility.HtmlEncode(link["URL"].ToString()) + "</link>");
                string desc = link["Description"] != DBNull.Value ? link["Description"].ToString() : "";
                sb.AppendLine("<description>" + HttpUtility.HtmlEncode(desc) + "</description>");
                if (link["DateAdded"] != DBNull.Value)
                    sb.AppendLine("<pubDate>" + link["DateAdded"].ToString() + "</pubDate>");
                sb.AppendLine("</item>");
            }

            sb.AppendLine("</channel>");
            sb.AppendLine("</rss>");

            Response.Write(sb.ToString());
            Response.End();
        }
    }
}
