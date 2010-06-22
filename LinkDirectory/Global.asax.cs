using System;
using System.Web;
using System.Data.SQLite;
using System.IO;

namespace LinkDirectory
{
    public class Global : System.Web.HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // create database if it doesnt exist
            string dbPath = Server.MapPath("~/App_Data/LinkDirectory.db");
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
                DatabaseHelper.InitializeDatabase();
            }
        }

        void Application_Error(object sender, EventArgs e)
        {
        }

        void Session_Start(object sender, EventArgs e)
        {
        }
    }
}
