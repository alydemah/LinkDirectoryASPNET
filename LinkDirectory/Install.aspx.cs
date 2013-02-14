using System;
using System.Web.UI;

namespace LinkDirectory
{
    public partial class InstallPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnInstall_Click(object sender, EventArgs e)
        {
            try
            {
                // initialize database tables
                DatabaseHelper.InitializeDatabase();

                // seed categories
                SeedCategories();

                lblStatus.Text = "<br/><p class='success'><strong>Installation complete!</strong> Database created and categories seeded successfully.</p>";
                lblStatus.Text += "<p>Default admin login: <strong>admin</strong> / <strong>admin123</strong></p>";
                lblStatus.Text += "<p>Please delete this Install.aspx file after installation for security.</p>";
                btnInstall.Visible = false;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "<br/><p class='error'><strong>Error:</strong> " + ex.Message + "</p>";
            }
        }

        private void SeedCategories()
        {
            // Arts
            int arts = AddParent("Arts", "Arts and creative works");
            AddSub(arts, "Animation");
            AddSub(arts, "Antiques");
            AddSub(arts, "Architecture");
            AddSub(arts, "Archives");
            AddSub(arts, "Art History");
            AddSub(arts, "Awards");
            AddSub(arts, "Bodyart");
            AddSub(arts, "Comics");
            AddSub(arts, "Costumes");
            AddSub(arts, "Crafts");
            AddSub(arts, "Dance");
            AddSub(arts, "Design");
            AddSub(arts, "Digital");
            AddSub(arts, "Graphic Design");
            AddSub(arts, "Humanities");
            AddSub(arts, "Illustration");
            AddSub(arts, "Literature");
            AddSub(arts, "Myths and Folktales");
            AddSub(arts, "Native and Tribal");
            AddSub(arts, "Performing Arts");
            AddSub(arts, "Photography");
            AddSub(arts, "Television");
            AddSub(arts, "Theatre");
            AddSub(arts, "Typography");
            AddSub(arts, "Video");
            AddSub(arts, "Visual Arts");
            AddSub(arts, "Writing");

            // Business
            int business = AddParent("Business", "Business and commerce");
            AddSub(business, "Accounting");
            AddSub(business, "Advertising");
            AddSub(business, "Aerospace");
            AddSub(business, "Agriculture and Forestry");
            AddSub(business, "Apparel");
            AddSub(business, "Arts and Entertainment");
            AddSub(business, "Associations");
            AddSub(business, "Aviation");
            AddSub(business, "Business Services");
            AddSub(business, "Classifieds");
            AddSub(business, "Computers");
            AddSub(business, "Construction and Maintenance");
            AddSub(business, "Consulting");
            AddSub(business, "Credit");
            AddSub(business, "Electronics");
            AddSub(business, "Energy and Utilities");
            AddSub(business, "Environmental and Safety");
            AddSub(business, "Finance");
            AddSub(business, "Financial Services");
            AddSub(business, "Food and Related Products");
            AddSub(business, "Gifts");
            AddSub(business, "Industrial Goods and Services");
            AddSub(business, "Insurance");
            AddSub(business, "Internet Services");
            AddSub(business, "Investing");
            AddSub(business, "Law");
            AddSub(business, "Management");
            AddSub(business, "Manufacturing");
            AddSub(business, "Marketing");
            AddSub(business, "Mining and Drilling");
            AddSub(business, "Printing");
            AddSub(business, "Publishing");
            AddSub(business, "Real Estate");
            AddSub(business, "Retail");
            AddSub(business, "Security");
            AddSub(business, "Small Business");
            AddSub(business, "Taxes");
            AddSub(business, "Telecommunications");
            AddSub(business, "Training and Schools");
            AddSub(business, "Transportation");
            AddSub(business, "Venture Capital");

            // Computers
            int computers = AddParent("Computers", "Computer technology and related topics");
            AddSub(computers, "CAD");
            AddSub(computers, "Computer Science");
            AddSub(computers, "Consultants");
            AddSub(computers, "Data Communications");
            AddSub(computers, "Data Formats");
            AddSub(computers, "Desktop Customization");
            AddSub(computers, "Desktop Publishing");
            AddSub(computers, "Education");
            AddSub(computers, "Emulators");
            AddSub(computers, "Ethics");
            AddSub(computers, "Fonts");
            AddSub(computers, "Games");
            AddSub(computers, "General");
            AddSub(computers, "Graphics");
            AddSub(computers, "Hardware");
            AddSub(computers, "History");
            AddSub(computers, "Internet");
            AddSub(computers, "Mobile Computing");
            AddSub(computers, "Multimedia");
            AddSub(computers, "Open Source");
            AddSub(computers, "Operating Systems");
            AddSub(computers, "Product Information and Reviews");
            AddSub(computers, "Programming");
            AddSub(computers, "Robotics");
            AddSub(computers, "Security");
            AddSub(computers, "Shopping");
            AddSub(computers, "Software");
            AddSub(computers, "Systems");

            // Entertainment
            int entertainment = AddParent("Entertainment", "Entertainment and leisure");
            AddSub(entertainment, "Actors and Celebrities");
            AddSub(entertainment, "Comics");
            AddSub(entertainment, "Gambling");
            AddSub(entertainment, "Games");
            AddSub(entertainment, "Movies");
            AddSub(entertainment, "Music");
            AddSub(entertainment, "Radio");
            AddSub(entertainment, "Television");
            AddSub(entertainment, "Trivia");

            // Health
            int health = AddParent("Health", "Health and wellness resources");
            AddSub(health, "Aging");
            AddSub(health, "Alternative Medicine");
            AddSub(health, "Beauty");
            AddSub(health, "Children's Health");
            AddSub(health, "Conditions and Diseases");
            AddSub(health, "Dentistry");
            AddSub(health, "Disabilities");
            AddSub(health, "Education");
            AddSub(health, "Eye Care");
            AddSub(health, "Fitness");
            AddSub(health, "General Information Resources");
            AddSub(health, "Health Insurance");
            AddSub(health, "Medicine");
            AddSub(health, "Men's Health");
            AddSub(health, "Mental Health");
            AddSub(health, "Nursing");
            AddSub(health, "Occupational Health and Safety");
            AddSub(health, "Pharmacy");
            AddSub(health, "Public Health and Safety");
            AddSub(health, "Reproductive Health");
            AddSub(health, "Seniors' Health");
            AddSub(health, "Services");
            AddSub(health, "Specialty Information Resources");
            AddSub(health, "Substance Abuse");
            AddSub(health, "Teen Health");
            AddSub(health, "Women's Health");

            // Home Life
            int homelife = AddParent("Home Life", "Home and family living");
            AddSub(homelife, "Apartment Living");
            AddSub(homelife, "Cooking");
            AddSub(homelife, "Do-It-Yourself");
            AddSub(homelife, "Emergency Preparation");
            AddSub(homelife, "Entertaining");
            AddSub(homelife, "Family");
            AddSub(homelife, "Gardens");
            AddSub(homelife, "Home Improvement");
            AddSub(homelife, "Homemaking");
            AddSub(homelife, "Moving and Relocating");
            AddSub(homelife, "Nursery");
            AddSub(homelife, "Personal Finance");
            AddSub(homelife, "Personal Organization");
            AddSub(homelife, "Pets");
            AddSub(homelife, "Relatives");
            AddSub(homelife, "Rural Living");
            AddSub(homelife, "Shopping");
            AddSub(homelife, "Urban Living");

            // Internet
            int internet = AddParent("Internet", "Internet resources and services");
            AddSub(internet, "Blogs");
            AddSub(internet, "Chat");
            AddSub(internet, "Directories");
            AddSub(internet, "Domains");
            AddSub(internet, "Email");
            AddSub(internet, "File Sharing");
            AddSub(internet, "Forums");
            AddSub(internet, "Games");
            AddSub(internet, "Hosting");
            AddSub(internet, "Internet Marketing");
            AddSub(internet, "Internet Service Providers");
            AddSub(internet, "MySpace Resources");
            AddSub(internet, "Other Resources");
            AddSub(internet, "Search Engine");
            AddSub(internet, "Web Design");
            AddSub(internet, "Web Development");

            // News and Media
            int news = AddParent("News and Media", "News sources and media outlets");
            AddSub(news, "Alternative Media");
            AddSub(news, "Columnists");
            AddSub(news, "Current Events");
            AddSub(news, "Entertainment");
            AddSub(news, "Magazines");
            AddSub(news, "Media");
            AddSub(news, "News");
            AddSub(news, "Newspapers");
            AddSub(news, "Online");
            AddSub(news, "Politics");
            AddSub(news, "Radio");
            AddSub(news, "Satire");
            AddSub(news, "Sports");
            AddSub(news, "Television");
            AddSub(news, "Weather");

            // Recreation
            int recreation = AddParent("Recreation", "Recreational activities and hobbies");
            AddSub(recreation, "Amateur Radio");
            AddSub(recreation, "Antiques");
            AddSub(recreation, "Audio");
            AddSub(recreation, "Aviation");
            AddSub(recreation, "Birdwatching");
            AddSub(recreation, "Boating");
            AddSub(recreation, "Bowling");
            AddSub(recreation, "Cars and Trucks");
            AddSub(recreation, "Climbing");
            AddSub(recreation, "Collecting");
            AddSub(recreation, "Crafts");
            AddSub(recreation, "Food and Drink");
            AddSub(recreation, "Games");
            AddSub(recreation, "Gardens");
            AddSub(recreation, "Genealogy");
            AddSub(recreation, "Hot Air Ballooning");
            AddSub(recreation, "Humor");
            AddSub(recreation, "Kites");
            AddSub(recreation, "Living History");
            AddSub(recreation, "Martial Arts");
            AddSub(recreation, "Models");
            AddSub(recreation, "Motorcycles");
            AddSub(recreation, "Outdoors");
            AddSub(recreation, "Parties");
            AddSub(recreation, "Pets");
            AddSub(recreation, "Scouting");
            AddSub(recreation, "Sports");
            AddSub(recreation, "Theme Parks");
            AddSub(recreation, "Trains and Railroads");
            AddSub(recreation, "Travel");

            // Reference and Education
            int reference = AddParent("Reference and Education", "Educational and reference resources");
            AddSub(reference, "Alumni");
            AddSub(reference, "Colleges and Universities");
            AddSub(reference, "Continuing Education");
            AddSub(reference, "Corporate Training");
            AddSub(reference, "Directories");
            AddSub(reference, "Distance Learning");
            AddSub(reference, "International");
            AddSub(reference, "K-12");
            AddSub(reference, "Languages");
            AddSub(reference, "Libraries");
            AddSub(reference, "Maps");
            AddSub(reference, "Museums");
            AddSub(reference, "Special Education");
            AddSub(reference, "Vocational Education");
            AddSub(reference, "World Records");

            // Science
            int science = AddParent("Science", "Scientific topics and research");
            AddSub(science, "Agriculture");
            AddSub(science, "Alternative Science");
            AddSub(science, "Astronomy");
            AddSub(science, "Biology");
            AddSub(science, "Chemistry");
            AddSub(science, "Earth Sciences");
            AddSub(science, "Environment");
            AddSub(science, "Mathematics");
            AddSub(science, "Science in Society");
            AddSub(science, "Social Sciences");
            AddSub(science, "Space");
            AddSub(science, "Technology");

            // Shopping
            int shopping = AddParent("Shopping", "Online shopping resources");
            AddSub(shopping, "Antiques and Collectibles");
            AddSub(shopping, "Auctions");
            AddSub(shopping, "Auto Accessories");
            AddSub(shopping, "Books");
            AddSub(shopping, "Children");
            AddSub(shopping, "Classifieds");
            AddSub(shopping, "Clothing");
            AddSub(shopping, "Computers");
            AddSub(shopping, "Consumer Electronics");
            AddSub(shopping, "Crafts");
            AddSub(shopping, "Directories");
            AddSub(shopping, "Entertainment");
            AddSub(shopping, "Ethnic and Regional");
            AddSub(shopping, "Flowers");
            AddSub(shopping, "Food and Drink");
            AddSub(shopping, "Free Offers");
            AddSub(shopping, "Furniture");
            AddSub(shopping, "Games");
            AddSub(shopping, "General Merchandise");
            AddSub(shopping, "Gifts");
            AddSub(shopping, "Health and Beauty");
            AddSub(shopping, "Holidays");
            AddSub(shopping, "Home and Garden");
            AddSub(shopping, "Jewelry");
            AddSub(shopping, "Music and Video");
            AddSub(shopping, "Niche");
            AddSub(shopping, "Office Products");
            AddSub(shopping, "Pets");
            AddSub(shopping, "Phones and Accessories");
            AddSub(shopping, "Photography");
            AddSub(shopping, "Recreation and Hobbies");
            AddSub(shopping, "Religious");
            AddSub(shopping, "Sports");
            AddSub(shopping, "Tools");
            AddSub(shopping, "Toys and Games");
            AddSub(shopping, "Travel");
            AddSub(shopping, "Vehicles");
            AddSub(shopping, "Visual Arts");
            AddSub(shopping, "Weddings");
            AddSub(shopping, "Wholesale");

            // Society
            int society = AddParent("Society", "Society and culture");
            AddSub(society, "Activism");
            AddSub(society, "Advice");
            AddSub(society, "Crime");
            AddSub(society, "Death");
            AddSub(society, "Disability");
            AddSub(society, "Ethnicity");
            AddSub(society, "Folklore");
            AddSub(society, "Future");
            AddSub(society, "Genealogy");
            AddSub(society, "Government");
            AddSub(society, "History");
            AddSub(society, "Holidays");
            AddSub(society, "Issues");
            AddSub(society, "Law");
            AddSub(society, "Lifestyle Choices");
            AddSub(society, "Military");
            AddSub(society, "Paranormal");
            AddSub(society, "People");
            AddSub(society, "Philosophy");
            AddSub(society, "Politics");
            AddSub(society, "Recovery and Support Groups");
            AddSub(society, "Relationships");
            AddSub(society, "Religion and Spirituality");
            AddSub(society, "Subcultures");
            AddSub(society, "Work");

            // Sports
            int sports = AddParent("Sports", "Sports and athletics");
            AddSub(sports, "Archery");
            AddSub(sports, "Badminton");
            AddSub(sports, "Baseball");
            AddSub(sports, "Basketball");
            AddSub(sports, "Billiards");
            AddSub(sports, "Boomerang");
            AddSub(sports, "Bowling");
            AddSub(sports, "Boxing");
            AddSub(sports, "Cheerleading");
            AddSub(sports, "Cricket");
            AddSub(sports, "Croquet");
            AddSub(sports, "Cycling");
            AddSub(sports, "Darts");
            AddSub(sports, "Equestrian");
            AddSub(sports, "Extreme Sports");
            AddSub(sports, "Fantasy");
            AddSub(sports, "Fencing");
            AddSub(sports, "Fishing");
            AddSub(sports, "Flying Discs");
            AddSub(sports, "Football");
            AddSub(sports, "Golf");
            AddSub(sports, "Greyhound Racing");
            AddSub(sports, "Gymnastics");
            AddSub(sports, "Handball");
            AddSub(sports, "Hockey");
            AddSub(sports, "Lacrosse");
            AddSub(sports, "Laser Games");
            AddSub(sports, "Lumberjack");
            AddSub(sports, "Martial Arts");
            AddSub(sports, "Motor Sports");
            AddSub(sports, "Orienteering");
            AddSub(sports, "Paintball");
            AddSub(sports, "Racquetball");
            AddSub(sports, "Rodeo");
            AddSub(sports, "Roller Derby");
            AddSub(sports, "Rope Skipping");
            AddSub(sports, "Rugby");
            AddSub(sports, "Running");
            AddSub(sports, "Sailing");
            AddSub(sports, "Shooting");
            AddSub(sports, "Shopping");
            AddSub(sports, "Skateboarding");
            AddSub(sports, "Skating");
            AddSub(sports, "Skiing");
            AddSub(sports, "Sled Dog Racing");
            AddSub(sports, "Sledding");
            AddSub(sports, "Snowboarding");
            AddSub(sports, "Soccer");
            AddSub(sports, "Softball");
            AddSub(sports, "Squash");
            AddSub(sports, "Strength Sports");
            AddSub(sports, "Table Tennis");
            AddSub(sports, "Tennis");
            AddSub(sports, "Track and Field");
            AddSub(sports, "Volleyball");
            AddSub(sports, "Water Sports");
            AddSub(sports, "Winter Sports");
            AddSub(sports, "Wrestling");

            // Webmaster
            int webmaster = AddParent("Webmaster", "Webmaster tools and resources");
            AddSub(webmaster, "Adsense");
            AddSub(webmaster, "Adwords");
            AddSub(webmaster, "Affiliate Networks");
            AddSub(webmaster, "Directory");
            AddSub(webmaster, "Domain");
            AddSub(webmaster, "Google");
            AddSub(webmaster, "Graphics");
            AddSub(webmaster, "Hosting");
            AddSub(webmaster, "Keywords");
            AddSub(webmaster, "Link Exchange");
            AddSub(webmaster, "Link Popularity");
            AddSub(webmaster, "Marketing");
            AddSub(webmaster, "Pagerank");
            AddSub(webmaster, "Programming");
            AddSub(webmaster, "Scripts");
            AddSub(webmaster, "SEO");
            AddSub(webmaster, "Sitemap");
            AddSub(webmaster, "Templates");
            AddSub(webmaster, "Web Tools");
            AddSub(webmaster, "Webmaster Forums");
            AddSub(webmaster, "Webmaster Tutorials");
        }

        private int AddParent(string name, string description)
        {
            DatabaseHelper.AddCategory(name, description, 0, "", "");
            // get the id back
            System.Data.DataTable dt = DatabaseHelper.GetParentCategories();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                if (row["CategoryName"].ToString() == name)
                    return Convert.ToInt32(row["CategoryID"]);
            }
            return 0;
        }

        private void AddSub(int parentId, string name)
        {
            DatabaseHelper.AddCategory(name, "", parentId, "", "");
        }
    }
}
