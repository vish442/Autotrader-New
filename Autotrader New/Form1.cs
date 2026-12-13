// =============================================================================
//  Autotrader price tracker  -  main form
// -----------------------------------------------------------------------------
//  Why this exists:
//    When I was looking for a car I couldn't tell whether the prices on
//    Autotrader were fair, or whether sellers dropped them over time. This app
//    collects the search results on a schedule, stores every sighting of every
//    car in MySQL, and lets me plot the price history of any car that has been
//    seen more than once.
//
//  Which language does what (the project deliberately uses several):
//    C#          - this desktop app (WinForms) and the browser automation
//                  (Selenium driving Firefox).
//    JavaScript  - run inside the Autotrader page by Selenium to scroll the
//                  "next page" link into view before clicking it.
//    SQL         - MySQL stores every listing; queries find repeat listings.
//    Python      - price_history.py, called from C# through pythonnet, reads
//                  the history for one car and plots it with matplotlib.
//
//  Machine-specific settings (database password, Python DLL path) live in
//  local.config, which is NOT committed to git. See local.example.config.
// =============================================================================

using MySql.Data.MySqlClient;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using Python.Runtime;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Autotrader_tracker
{
    public partial class Autotrader : Form
    {
        // ---------------------------------------------------------------------
        //  Settings (from App.config / local.config)
        // ---------------------------------------------------------------------

        // Full MySQL connection string, e.g.
        // "server=192.168.0.13;port=3306;database=autotrader;user=root;password=..."
        private static readonly string ConnectionString = Setting("MySqlConnection");

        // The Autotrader search to track (make, postcode, year etc. are in the URL).
        private static readonly string SearchUrl = Setting("SearchUrl");

        // Postcode typed in by the "Open Autotrader" button.
        private static readonly string Postcode = Setting("Postcode");

        // How many result pages to read per run.
        private static readonly int PagesToRead = int.Parse(Setting("PagesToRead"));

        // Path to python38.dll (or whichever Python version is installed).
        private static readonly string PythonDllPath = Setting("PythonDll");

        // Show the Firefox window while scraping (handy for debugging).
        private static readonly bool ShowBrowser = bool.Parse(Setting("ShowBrowser"));

        // Autotrader shows this many adverts on each results page.
        private const int ListingsPerPage = 14;

        private static string Setting(string key)
        {
            string value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrEmpty(value))
                throw new ConfigurationErrorsException(
                    "Missing setting '" + key + "'. Copy local.example.config to local.config and fill it in.");
            return value;
        }

        // ---------------------------------------------------------------------
        //  Page locations (XPaths)
        //
        //  NOTE: Autotrader's CSS class names are auto-generated (e.g. "bhYWPt")
        //  and change every time they redeploy, so I switched to XPaths. These
        //  are absolute paths, so they still break when the page layout
        //  changes - this is the part of the app that needs maintaining.
        //  {0} is replaced with the listing number on the page (1 to 14).
        // ---------------------------------------------------------------------

        private const string ListingRoot = "/html/body/div[1]/div[1]/main/article/div[2]/ul/li[{0}]/section/div/div";

        private const string XPathCarModel  = ListingRoot + "/div/section/section/a";
        private const string XPathEngine    = ListingRoot + "/div/section/section/p[1]";
        private const string XPathDetails   = ListingRoot + "/div/section/section/p[2]";
        private const string XPathSpec      = ListingRoot + "/div/section/section/ul";   // year, body, mileage, engine, power, gearbox, fuel - one per line
        private const string XPathDistance  = ListingRoot + "/div/div/p/span[5]";
        private const string XPathSeller    = ListingRoot + "/div/div/p/span[1]";
        private const string XPathPrice     = ListingRoot + "/div/section/section/div";

        // The pagination bar. On page 1 there is only a "next" link; after that
        // "previous" appears first, and from page 5 a "first page" link too, so
        // the "next" link moves along.
        private const string PaginationBar = "/html/body/div/div[1]/main/article/div[2]/div[2]";

        // The cookie banner sits in an iframe. Its "Accept" button is in a
        // slightly different place on the home page and on the search page.
        private static readonly string[] CookieAcceptButtons =
        {
            "/html/body/div/div[2]/div[4]/button[2]",          // search results page
            "/html/body/div/div[2]/div[3]/div[2]/button[2]",   // home page
        };

        // ---------------------------------------------------------------------
        //  Form setup
        // ---------------------------------------------------------------------

        public Autotrader()
        {
            InitializeComponent();
            SetStatus(false);
        }

        private void SetStatus(bool running)
        {
            // Called from a background thread during a scrape, so hop back to
            // the UI thread before touching the control.
            if (InvokeRequired)
            {
                Invoke(new Action<bool>(SetStatus), running);
                return;
            }
            txtStatus.Text = running ? "Running" : "Idle";
        }

        // =====================================================================
        //  1. SCRAPE  (C# + Selenium, with a little JavaScript)
        // =====================================================================

        // "AutoRun" button: read every page of the saved search into MySQL.
        private async void BtnAutoRun_Click(object sender, EventArgs e)
        {
            btnAutoRun.Enabled = false;
            SetStatus(true);
            try
            {
                // Run on a background thread so the window doesn't freeze.
                await Task.Run(() => ScrapeSearch());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Scrape stopped: " + ex.Message, "Autotrader tracker");
            }
            finally
            {
                SetStatus(false);
                btnAutoRun.Enabled = true;
            }
        }

        private void ScrapeSearch()
        {
            var options = new FirefoxOptions();
            if (!ShowBrowser)
                options.AddArgument("--headless");   // run Firefox without a window

            IWebDriver driver = new FirefoxDriver(options);
            try
            {
                driver.Url = SearchUrl;
                AcceptCookies(driver);

                for (int page = 1; page <= PagesToRead; page++)
                {
                    List<Listing> listings = ReadListingsOnPage(driver);
                    SaveListings(listings);

                    if (page < PagesToRead)
                        GoToNextPage(driver, page);
                }
            }
            finally
            {
                driver.Quit();   // always close Firefox, even if something failed
            }
        }

        // Clicks "Accept" on the cookie banner if it appears.
        private static void AcceptCookies(IWebDriver driver)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            try
            {
                // The banner's iframe id changes (sp_message_iframe_687971, _908484...),
                // so match on the start of the id instead of the full value.
                wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(
                    By.XPath("//iframe[contains(@id, 'sp_message_iframe')]")));
                wait.Until(ExpectedConditions.ElementIsVisible(By.Id("notice")));

                foreach (string xpath in CookieAcceptButtons)
                {
                    var buttons = driver.FindElements(By.XPath(xpath));
                    if (buttons.Count > 0)
                    {
                        buttons[0].Click();
                        break;
                    }
                }
            }
            catch (WebDriverTimeoutException)
            {
                // No banner this time - nothing to accept.
            }
            finally
            {
                driver.SwitchTo().DefaultContent();   // back to the main page
                Thread.Sleep(1500);                   // let the banner close
            }
        }

        // Clicks the "next page" link and waits for the new page to load.
        // pageJustRead is the page number we are leaving (1, 2, 3...).
        private static void GoToNextPage(IWebDriver driver, int pageJustRead)
        {
            string linkXPath;
            if (pageJustRead == 1)
                linkXPath = PaginationBar + "/a";        // only link is "next"
            else if (pageJustRead <= 4)
                linkXPath = PaginationBar + "/a[2]";     // "previous", "next"
            else
                linkXPath = PaginationBar + "/a[3]";     // "first", "previous", "next"

            IWebElement nextLink = driver.FindElement(By.XPath(linkXPath));

            // --- JavaScript -------------------------------------------------
            // Selenium can only click things that are on screen. Running this
            // JavaScript inside the page scrolls the link into view first.
            ((IJavaScriptExecutor)driver).ExecuteScript(
                "arguments[0].scrollIntoView({ block: 'start' });", nextLink);
            // -----------------------------------------------------------------

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
            wait.Until(ExpectedConditions.ElementToBeClickable(nextLink));
            Thread.Sleep(1000);

            string oldUrl = driver.Url;
            nextLink.Click();

            // The page number is in the URL, so wait for the URL to change,
            // then give the results a moment to draw.
            try { wait.Until(d => d.Url != oldUrl); }
            catch (WebDriverTimeoutException) { /* carry on and read what's there */ }
            Thread.Sleep(1500);
        }

        // One advert from the results page.
        private class Listing
        {
            public string CarModel, Engine, Details, Spec, Distance, Seller, Price;
        }

        private static List<Listing> ReadListingsOnPage(IWebDriver driver)
        {
            var listings = new List<Listing>();
            for (int n = 1; n <= ListingsPerPage; n++)
            {
                listings.Add(new Listing
                {
                    CarModel = ReadText(driver, XPathCarModel, n),
                    Engine   = ReadText(driver, XPathEngine, n),
                    Details  = ReadText(driver, XPathDetails, n),
                    Spec     = ReadText(driver, XPathSpec, n),
                    Distance = ReadText(driver, XPathDistance, n),
                    Seller   = ReadText(driver, XPathSeller, n),
                    Price    = ReadText(driver, XPathPrice, n),
                });
            }
            return listings;
        }

        // Returns the text at the XPath for listing n, or "" if it isn't there
        // (adverts and promoted slots don't all have every field).
        private static string ReadText(IWebDriver driver, string xpathTemplate, int n)
        {
            // FindElements (plural) returns an empty list instead of throwing
            // an exception when nothing matches.
            var found = driver.FindElements(By.XPath(string.Format(xpathTemplate, n)));
            return found.Count > 0 ? (found[0].Text ?? "") : "";
        }

        // =====================================================================
        //  2. STORE  (SQL)
        // =====================================================================

        private static void SaveListings(List<Listing> listings)
        {
            // Parameterised INSERT: values are sent separately from the SQL
            // text, so apostrophes in seller names can't break the query (and
            // it's safe against SQL injection).
            const string sql =
                "INSERT INTO `autotrader`.`autotrader` " +
                "(`Time`, `Car model`, `Car engine`, `Car Details`, `Car Spec`, `Distance`, `Seller`, `Price`, `Milage`, `Reg`, `Fuel type`, `Tranmission`) " +
                "VALUES (@time, @model, @engine, @details, @spec, @distance, @seller, @price, @mileage, @reg, @fuel, @gearbox)";

            string scrapedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                foreach (Listing car in listings)
                {
                    // Skip adverts and empty slots that are missing fields.
                    if (car.CarModel == "" || car.Engine == "" || car.Details == "" || car.Spec == "" ||
                        car.Distance == "" || car.Seller == "" || car.Price == "")
                        continue;

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@time", scrapedAt);
                        cmd.Parameters.AddWithValue("@model", car.CarModel);
                        cmd.Parameters.AddWithValue("@engine", car.Engine);
                        cmd.Parameters.AddWithValue("@details", car.Details);
                        cmd.Parameters.AddWithValue("@spec", car.Spec);
                        cmd.Parameters.AddWithValue("@distance", car.Distance);
                        cmd.Parameters.AddWithValue("@seller", car.Seller);
                        cmd.Parameters.AddWithValue("@price", car.Price.Replace("Save", ""));  // drop the "Save £x" badge text
                        // The spec list has one item per line: 1 = year/reg, 3 = mileage,
                        // 6 = gearbox, 7 = fuel.
                        cmd.Parameters.AddWithValue("@mileage", GetLine(car.Spec, 3));
                        cmd.Parameters.AddWithValue("@reg", GetLine(car.Spec, 1));
                        cmd.Parameters.AddWithValue("@fuel", GetLine(car.Spec, 7));
                        cmd.Parameters.AddWithValue("@gearbox", GetLine(car.Spec, 6));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        // Returns line number lineNo (1-based) of some multi-line text, or null.
        private static string GetLine(string text, int lineNo)
        {
            string[] lines = text.Replace("\r", "").Split('\n');
            return lines.Length >= lineNo ? lines[lineNo - 1] : null;
        }

        // "ReadDB" button: list every car that has been seen in more than one
        // run - these are the ones with a price history worth plotting.
        private void BtnReadDb_Click(object sender, EventArgs e)
        {
            // The same car = same model, seller, registration year and mileage.
            const string sql =
                "SELECT `Car model`, `Seller`, `Reg`, `Milage`, COUNT(*) AS `Times seen` " +
                "FROM `autotrader`.`autotrader` " +
                "GROUP BY `Car model`, `Seller`, `Reg`, `Milage` " +
                "HAVING COUNT(*) > 1";

            using (var conn = new MySqlConnection(ConnectionString))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);
                    gridRepeatListings.DataSource = table;
                }
            }
        }

        // Show the selected car in the text box so it's clear what will be plotted.
        private void GridRepeatListings_SelectionChanged(object sender, EventArgs e)
        {
            DataGridViewRow row = gridRepeatListings.CurrentRow;
            if (row == null || row.IsNewRow)
                return;

            var lines = new List<string>();
            foreach (DataGridViewCell cell in row.Cells)
                lines.Add(Convert.ToString(cell.Value));
            txtSelectedCar.Text = string.Join(Environment.NewLine, lines);
        }

        // =====================================================================
        //  3. ANALYSE  (Python, called from C#)
        // =====================================================================

        // "Price history" button: plot how the selected car's price has changed.
        private void BtnPriceHistory_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = gridRepeatListings.CurrentRow;
            if (row == null || row.IsNewRow)
            {
                MessageBox.Show("Click ReadDB, then pick a car from the list first.", "Autotrader tracker");
                return;
            }

            SetStatus(true);
            try
            {
                PlotPriceHistory(
                    carModel: Convert.ToString(row.Cells["Car model"].Value),
                    seller:   Convert.ToString(row.Cells["Seller"].Value),
                    reg:      Convert.ToString(row.Cells["Reg"].Value),
                    mileage:  Convert.ToString(row.Cells["Milage"].Value));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Python error: " + ex.Message, "Autotrader tracker");
            }
            finally
            {
                SetStatus(false);
            }
        }

        // Starts Python inside this process (pythonnet) the first time it's needed.
        private static void EnsurePythonStarted()
        {
            if (PythonEngine.IsInitialized)
                return;

            Runtime.PythonDLL = PythonDllPath;
            PythonEngine.Initialize();
            PythonEngine.BeginAllowThreads();   // let any thread take the Python lock (GIL) later
        }

        private static void PlotPriceHistory(string carModel, string seller, string reg, string mileage)
        {
            EnsurePythonStarted();

            // Give Python the database details from our own connection string,
            // so the password only lives in one place.
            var db = new MySqlConnectionStringBuilder(ConnectionString);

            using (Py.GIL())   // hold Python's lock while we call into it
            {
                // price_history.py is copied next to the .exe when building.
                dynamic sys = Py.Import("sys");
                sys.path.insert(0, AppDomain.CurrentDomain.BaseDirectory);

                dynamic priceHistory = Py.Import("price_history");
                priceHistory.plot_price_history(
                    db.Server, (int)db.Port, db.UserID, db.Password, db.Database,
                    carModel, seller, reg, mileage);
            }
        }

        // =====================================================================
        //  Other buttons
        // =====================================================================

        // "Open Autotrader" button: opens Autotrader in a visible Firefox window,
        // accepts cookies and runs a search for my postcode. The window is left
        // open so I can browse from there.
        private void BtnOpenAutotrader_Click(object sender, EventArgs e)
        {
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "https://www.autotrader.co.uk/";
            AcceptCookies(driver);

            driver.FindElement(By.Id("postcode")).SendKeys(Postcode);
            driver.FindElement(By.XPath(
                "/html/body/div[3]/main/div/section[1]/div/div/div[1]/form/div[2]/div[2]/button")).Submit();
        }

        private void BtnQuit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to close?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Close();
        }
    }
}
