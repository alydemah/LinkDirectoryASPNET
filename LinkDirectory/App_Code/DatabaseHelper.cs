using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Web;
using System.Web.Configuration;

namespace LinkDirectory
{
    // helper class for all database operations
    public class DatabaseHelper
    {
        // get connection string
        public static string GetConnectionString()
        {
            string dbPath = HttpContext.Current.Server.MapPath("~/App_Data/LinkDirectory.db");
            return "Data Source=" + dbPath + ";Version=3;";
        }

        // create a new connection
        public static SQLiteConnection GetConnection()
        {
            SQLiteConnection conn = new SQLiteConnection(GetConnectionString());
            return conn;
        }

        // initialize database tables
        public static void InitializeDatabase()
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();

                // create categories table
                string sql = @"CREATE TABLE IF NOT EXISTS Categories (
                    CategoryID INTEGER PRIMARY KEY AUTOINCREMENT,
                    CategoryName TEXT NOT NULL,
                    Description TEXT,
                    ParentID INTEGER DEFAULT 0,
                    Hits INTEGER DEFAULT 0,
                    MetaKeywords TEXT,
                    MetaDescription TEXT
                )";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();

                // create users table
                sql = @"CREATE TABLE IF NOT EXISTS Users (
                    UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Login TEXT NOT NULL UNIQUE,
                    FirstName TEXT,
                    LastName TEXT,
                    Password TEXT NOT NULL,
                    Confirmed INTEGER DEFAULT 0,
                    Address TEXT,
                    City TEXT,
                    State TEXT,
                    ZIP TEXT,
                    Country TEXT,
                    Active INTEGER DEFAULT 1,
                    Role TEXT DEFAULT 'user',
                    LastLogin TEXT,
                    RegistrationDate TEXT,
                    Email TEXT NOT NULL,
                    Website TEXT,
                    Language TEXT DEFAULT 'en',
                    ICQ TEXT,
                    MSN TEXT,
                    YIM TEXT,
                    GTALK TEXT,
                    SKYPE TEXT,
                    Facebook TEXT
                )";
                cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();

                // create links table
                sql = @"CREATE TABLE IF NOT EXISTS Links (
                    LinkID INTEGER PRIMARY KEY AUTOINCREMENT,
                    CategoryID INTEGER NOT NULL,
                    Title TEXT NOT NULL,
                    Description TEXT,
                    URL TEXT NOT NULL,
                    RecprURL TEXT,
                    Approved INTEGER DEFAULT 0,
                    Valid INTEGER DEFAULT 1,
                    LastChecked TEXT,
                    LastModified TEXT,
                    DateAdded TEXT,
                    Rating REAL DEFAULT 0,
                    Hits INTEGER DEFAULT 0,
                    RecprValid INTEGER DEFAULT 0,
                    RecprLastChecked TEXT,
                    PageRank INTEGER DEFAULT 0,
                    RecprPageRank INTEGER DEFAULT 0,
                    Featured INTEGER DEFAULT 0,
                    FeaturedExpiryDate TEXT,
                    Domain TEXT,
                    MetaKeywords TEXT,
                    MetaDescription TEXT,
                    UserID INTEGER,
                    Email TEXT,
                    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID),
                    FOREIGN KEY (UserID) REFERENCES Users(UserID)
                )";
                cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();

                // create settings table
                sql = @"CREATE TABLE IF NOT EXISTS Settings (
                    SettingID INTEGER PRIMARY KEY AUTOINCREMENT,
                    SettingName TEXT NOT NULL UNIQUE,
                    SettingValue TEXT
                )";
                cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();

                // create ratings table
                sql = @"CREATE TABLE IF NOT EXISTS Ratings (
                    RatingID INTEGER PRIMARY KEY AUTOINCREMENT,
                    LinkID INTEGER NOT NULL,
                    UserIP TEXT,
                    RatingValue INTEGER,
                    DateRated TEXT,
                    FOREIGN KEY (LinkID) REFERENCES Links(LinkID)
                )";
                cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();

                // insert default settings
                InsertSetting(conn, "site_name", "Link Directory");
                InsertSetting(conn, "site_description", "A quality web directory for the best websites");
                InsertSetting(conn, "admin_email", "admin@linkdirectory.com");
                InsertSetting(conn, "links_per_page", "10");
                InsertSetting(conn, "require_approval", "1");
                InsertSetting(conn, "allow_registration", "1");

                // create default admin user (password: admin123)
                string adminHash = HashPassword("admin123");
                sql = "INSERT OR IGNORE INTO Users (Login, FirstName, LastName, Password, Confirmed, Active, Role, RegistrationDate, Email) VALUES (@login, @fname, @lname, @pass, 1, 1, 'admin', @date, @email)";
                cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", "admin");
                cmd.Parameters.AddWithValue("@fname", "Admin");
                cmd.Parameters.AddWithValue("@lname", "User");
                cmd.Parameters.AddWithValue("@pass", adminHash);
                cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@email", "admin@linkdirectory.com");
                cmd.ExecuteNonQuery();

                conn.Close();
            }
        }

        private static void InsertSetting(SQLiteConnection conn, string name, string value)
        {
            string sql = "INSERT OR IGNORE INTO Settings (SettingName, SettingValue) VALUES (@name, @value)";
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@value", value);
            cmd.ExecuteNonQuery();
        }

        // hash password using MD5 (common in 2010 era)
        public static string HashPassword(string password)
        {
            System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(password);
            byte[] hashBytes = md5.ComputeHash(inputBytes);
            string hash = "";
            for (int i = 0; i < hashBytes.Length; i++)
            {
                hash += hashBytes[i].ToString("x2");
            }
            return hash;
        }

        // ======== CATEGORY METHODS ========

        // get all parent categories
        public static DataTable GetParentCategories()
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Categories WHERE ParentID = 0 ORDER BY CategoryName";
                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }

        // get subcategories
        public static DataTable GetSubCategories(int parentId)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Categories WHERE ParentID = @parentId ORDER BY CategoryName";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@parentId", parentId);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // get category by id
        public static DataRow GetCategory(int categoryId)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Categories WHERE CategoryID = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", categoryId);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
            }
            if (dt.Rows.Count > 0)
                return dt.Rows[0];
            return null;
        }

        // count links in category
        public static int CountLinksInCategory(int categoryId)
        {
            int count = 0;
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Links WHERE CategoryID = @catId AND Approved = 1";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@catId", categoryId);
                count = Convert.ToInt32(cmd.ExecuteScalar());

                // also count subcategory links
                sql = "SELECT CategoryID FROM Categories WHERE ParentID = @parentId";
                cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@parentId", categoryId);
                SQLiteDataReader reader = cmd.ExecuteReader();
                List<int> subCatIds = new List<int>();
                while (reader.Read())
                {
                    subCatIds.Add(reader.GetInt32(0));
                }
                reader.Close();

                foreach (int subId in subCatIds)
                {
                    sql = "SELECT COUNT(*) FROM Links WHERE CategoryID = @catId AND Approved = 1";
                    cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@catId", subId);
                    count += Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return count;
        }

        // get all categories for dropdown
        public static DataTable GetAllCategories()
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Categories ORDER BY ParentID, CategoryName";
                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }

        // add category
        public static void AddCategory(string name, string description, int parentId, string metaKeywords, string metaDescription)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Categories (CategoryName, Description, ParentID, MetaKeywords, MetaDescription) VALUES (@name, @desc, @parent, @keywords, @metadesc)";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@desc", description);
                cmd.Parameters.AddWithValue("@parent", parentId);
                cmd.Parameters.AddWithValue("@keywords", metaKeywords);
                cmd.Parameters.AddWithValue("@metadesc", metaDescription);
                cmd.ExecuteNonQuery();
            }
        }

        // update category
        public static void UpdateCategory(int categoryId, string name, string description, int parentId, string metaKeywords, string metaDescription)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Categories SET CategoryName=@name, Description=@desc, ParentID=@parent, MetaKeywords=@keywords, MetaDescription=@metadesc WHERE CategoryID=@id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", categoryId);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@desc", description);
                cmd.Parameters.AddWithValue("@parent", parentId);
                cmd.Parameters.AddWithValue("@keywords", metaKeywords);
                cmd.Parameters.AddWithValue("@metadesc", metaDescription);
                cmd.ExecuteNonQuery();
            }
        }

        // delete category
        public static void DeleteCategory(int categoryId)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                // delete subcategories first
                string sql = "DELETE FROM Categories WHERE ParentID = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", categoryId);
                cmd.ExecuteNonQuery();

                // delete the category
                sql = "DELETE FROM Categories WHERE CategoryID = @id";
                cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", categoryId);
                cmd.ExecuteNonQuery();
            }
        }

        // ======== LINK METHODS ========

        // get links in category with pagination
        public static DataTable GetLinksInCategory(int categoryId, int limit, int offset)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Links WHERE CategoryID = @catId AND Approved = 1 ORDER BY DateAdded DESC LIMIT @limit OFFSET @offset";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@catId", categoryId);
                cmd.Parameters.AddWithValue("@limit", limit);
                cmd.Parameters.AddWithValue("@offset", offset);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // get featured links in category
        public static DataTable GetFeaturedLinks(int categoryId, int limit)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Links WHERE CategoryID = @catId AND Approved = 1 AND Featured = 1 ORDER BY DateAdded DESC LIMIT @limit";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@catId", categoryId);
                cmd.Parameters.AddWithValue("@limit", limit);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // get link by id
        public static DataRow GetLink(int linkId)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT l.*, c.CategoryName FROM Links l LEFT JOIN Categories c ON l.CategoryID = c.CategoryID WHERE l.LinkID = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", linkId);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
            }
            if (dt.Rows.Count > 0)
                return dt.Rows[0];
            return null;
        }

        // get recent links
        public static DataTable GetRecentLinks(int limit)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT l.*, c.CategoryName FROM Links l LEFT JOIN Categories c ON l.CategoryID = c.CategoryID WHERE l.Approved = 1 ORDER BY l.DateAdded DESC LIMIT @limit";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@limit", limit);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // get popular links
        public static DataTable GetPopularLinks(int limit)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT l.*, c.CategoryName FROM Links l LEFT JOIN Categories c ON l.CategoryID = c.CategoryID WHERE l.Approved = 1 ORDER BY l.Hits DESC LIMIT @limit";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@limit", limit);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // search links
        public static DataTable SearchLinks(string query, int limit, int offset)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string searchTerm = "%" + query + "%";
                string sql = "SELECT l.*, c.CategoryName FROM Links l LEFT JOIN Categories c ON l.CategoryID = c.CategoryID WHERE l.Approved = 1 AND (l.Title LIKE @q OR l.Description LIKE @q2 OR l.URL LIKE @q3) ORDER BY l.DateAdded DESC LIMIT @limit OFFSET @offset";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@q", searchTerm);
                cmd.Parameters.AddWithValue("@q2", searchTerm);
                cmd.Parameters.AddWithValue("@q3", searchTerm);
                cmd.Parameters.AddWithValue("@limit", limit);
                cmd.Parameters.AddWithValue("@offset", offset);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // count search results
        public static int CountSearchResults(string query)
        {
            int count = 0;
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string searchTerm = "%" + query + "%";
                string sql = "SELECT COUNT(*) FROM Links WHERE Approved = 1 AND (Title LIKE @q OR Description LIKE @q2 OR URL LIKE @q3)";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@q", searchTerm);
                cmd.Parameters.AddWithValue("@q2", searchTerm);
                cmd.Parameters.AddWithValue("@q3", searchTerm);
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return count;
        }

        // add link
        public static void AddLink(string title, string description, string url, int categoryId, string email, int userId)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string domain = "";
                try
                {
                    Uri uri = new Uri(url);
                    domain = uri.Host;
                }
                catch { domain = url; }

                string sql = "INSERT INTO Links (CategoryID, Title, Description, URL, DateAdded, Domain, Email, UserID, Approved) VALUES (@catId, @title, @desc, @url, @date, @domain, @email, @userId, 0)";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@catId", categoryId);
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@desc", description);
                cmd.Parameters.AddWithValue("@url", url);
                cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@domain", domain);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.ExecuteNonQuery();
            }
        }

        // update link
        public static void UpdateLink(int linkId, string title, string description, string url, int categoryId, int approved, int featured)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Links SET Title=@title, Description=@desc, URL=@url, CategoryID=@catId, Approved=@approved, Featured=@featured, LastModified=@modified WHERE LinkID=@id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", linkId);
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@desc", description);
                cmd.Parameters.AddWithValue("@url", url);
                cmd.Parameters.AddWithValue("@catId", categoryId);
                cmd.Parameters.AddWithValue("@approved", approved);
                cmd.Parameters.AddWithValue("@featured", featured);
                cmd.Parameters.AddWithValue("@modified", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }

        // delete link
        public static void DeleteLink(int linkId)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Links WHERE LinkID = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", linkId);
                cmd.ExecuteNonQuery();
            }
        }

        // approve link
        public static void ApproveLink(int linkId)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Links SET Approved = 1 WHERE LinkID = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", linkId);
                cmd.ExecuteNonQuery();
            }
        }

        // increment link hits
        public static void IncrementLinkHits(int linkId)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Links SET Hits = Hits + 1 WHERE LinkID = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", linkId);
                cmd.ExecuteNonQuery();
            }
        }

        // increment category hits
        public static void IncrementCategoryHits(int categoryId)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Categories SET Hits = Hits + 1 WHERE CategoryID = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", categoryId);
                cmd.ExecuteNonQuery();
            }
        }

        // get all links (admin)
        public static DataTable GetAllLinks(int limit, int offset)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT l.*, c.CategoryName FROM Links l LEFT JOIN Categories c ON l.CategoryID = c.CategoryID ORDER BY l.DateAdded DESC LIMIT @limit OFFSET @offset";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@limit", limit);
                cmd.Parameters.AddWithValue("@offset", offset);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // get pending links (admin)
        public static DataTable GetPendingLinks()
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT l.*, c.CategoryName FROM Links l LEFT JOIN Categories c ON l.CategoryID = c.CategoryID WHERE l.Approved = 0 ORDER BY l.DateAdded DESC";
                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }

        // count total links
        public static int CountTotalLinks()
        {
            int count = 0;
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Links WHERE Approved = 1";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return count;
        }

        // count all links (admin)
        public static int CountAllLinks()
        {
            int count = 0;
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Links";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return count;
        }

        // ======== USER METHODS ========

        // authenticate user
        public static DataRow AuthenticateUser(string login, string password)
        {
            DataTable dt = new DataTable();
            string hash = HashPassword(password);
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Users WHERE Login = @login AND Password = @pass AND Active = 1";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@pass", hash);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);

                // update last login
                if (dt.Rows.Count > 0)
                {
                    sql = "UPDATE Users SET LastLogin = @date WHERE UserID = @id";
                    cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@id", dt.Rows[0]["UserID"]);
                    cmd.ExecuteNonQuery();
                }
            }
            if (dt.Rows.Count > 0)
                return dt.Rows[0];
            return null;
        }

        // register user
        public static bool RegisterUser(string login, string password, string email, string firstName, string lastName)
        {
            try
            {
                using (SQLiteConnection conn = GetConnection())
                {
                    conn.Open();
                    string hash = HashPassword(password);
                    string sql = "INSERT INTO Users (Login, Password, Email, FirstName, LastName, RegistrationDate, Confirmed, Active, Role) VALUES (@login, @pass, @email, @fname, @lname, @date, 1, 1, 'user')";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pass", hash);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@fname", firstName);
                    cmd.Parameters.AddWithValue("@lname", lastName);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // get all users (admin)
        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Users ORDER BY RegistrationDate DESC";
                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }

        // get user by id
        public static DataRow GetUser(int userId)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Users WHERE UserID = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", userId);
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
            }
            if (dt.Rows.Count > 0)
                return dt.Rows[0];
            return null;
        }

        // update user (admin)
        public static void UpdateUser(int userId, string firstName, string lastName, string email, string role, int active)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Users SET FirstName=@fname, LastName=@lname, Email=@email, Role=@role, Active=@active WHERE UserID=@id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.Parameters.AddWithValue("@fname", firstName);
                cmd.Parameters.AddWithValue("@lname", lastName);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@role", role);
                cmd.Parameters.AddWithValue("@active", active);
                cmd.ExecuteNonQuery();
            }
        }

        // update user basic info (admin edit page)
        public static void UpdateUser(int userId, string login, string email, string role)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Users SET Login=@login, Email=@email, Role=@role WHERE UserID=@id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@role", role);
                cmd.ExecuteNonQuery();
            }
        }

        // update user password
        public static void UpdateUserPassword(int userId, string password)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string hash = HashPassword(password);
                string sql = "UPDATE Users SET Password=@pass WHERE UserID=@id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.Parameters.AddWithValue("@pass", hash);
                cmd.ExecuteNonQuery();
            }
        }

        // delete user
        public static void DeleteUser(int userId)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Users WHERE UserID = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        // count users
        public static int CountUsers()
        {
            int count = 0;
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Users";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return count;
        }

        // ======== SETTINGS METHODS ========

        // get setting value
        public static string GetSetting(string name)
        {
            string value = "";
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT SettingValue FROM Settings WHERE SettingName = @name";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", name);
                object result = cmd.ExecuteScalar();
                if (result != null)
                    value = result.ToString();
            }
            return value;
        }

        // update setting
        public static void UpdateSetting(string name, string value)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Settings SET SettingValue = @value WHERE SettingName = @name";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@value", value);
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    sql = "INSERT INTO Settings (SettingName, SettingValue) VALUES (@name, @value)";
                    cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@value", value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ======== RATING METHODS ========

        // rate a link
        public static void RateLink(int linkId, int rating, string userIP)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                // check if already rated from this IP
                string sql = "SELECT COUNT(*) FROM Ratings WHERE LinkID = @linkId AND UserIP = @ip";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@linkId", linkId);
                cmd.Parameters.AddWithValue("@ip", userIP);
                int existing = Convert.ToInt32(cmd.ExecuteScalar());

                if (existing == 0)
                {
                    // insert rating
                    sql = "INSERT INTO Ratings (LinkID, UserIP, RatingValue, DateRated) VALUES (@linkId, @ip, @rating, @date)";
                    cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@linkId", linkId);
                    cmd.Parameters.AddWithValue("@ip", userIP);
                    cmd.Parameters.AddWithValue("@rating", rating);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();

                    // update average rating on link
                    sql = "UPDATE Links SET Rating = (SELECT AVG(RatingValue) FROM Ratings WHERE LinkID = @linkId) WHERE LinkID = @linkId2";
                    cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@linkId", linkId);
                    cmd.Parameters.AddWithValue("@linkId2", linkId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
