using MySql.Data.MySqlClient;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using Python.Runtime;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using SeleniumExtras.WaitHelpers;

using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;

namespace Autotrader_tracker
{

    public partial class Autotrader : Form
    {
        
            bool Elementthere;
            bool Elementthere1;
            string line_toread;
            string textboxtext;






            public void richTextBox1_TextChanged(object sender, EventArgs e)
            {


            }





            public Autotrader()
            {
                InitializeComponent();
                Status.Text = "Idle";
                //this.line=line;
                //this.textboxtext = textboxtext;
            }

            string Status_box(bool Running)
            {
                if (Running == false)
                {
                    Status.Text = "Idle";
                    return null;
                }
                else
                {
                    Status.Text = "Running";
                    return null;
                }
            }
            string GetLine(string text, int lineNo)
            {
                string[] lines = text.Replace("\r", "").Split('\n');
                return lines.Length >= lineNo ? lines[lineNo - 1] : null;
            }
            private void button1_Click(object sender, EventArgs e)
            {


            }

            private string movepagedown(IWebDriver driver, int i)
            {
            By nextpageLocator;

            if (i == 0)
            {
               // nextpageLocator = By.XPath("html/body/div[3]/div[1]/main/article/div[2]/div[2]/a");
                nextpageLocator = By.XPath("/ html / body / div / div[1] / main / article / div[2] / div[2] / a");
               // / html / body / div / div[1] / main / article / div[2] / div[2] / a
            }
            else if (i >= 5)
            {
                nextpageLocator = By.XPath("/html/body/div/div[1]/main/article/div[2]/div[2]/a[3]");
            }
            else if (i == 4)
            {
                nextpageLocator = By.XPath("/html/body/div/div[1]/main/article/div[2]/div[2]/a[3]");
            }
            else
            {
                nextpageLocator = By.XPath("/html/body/div/div[1]/main/article/div[2]/div[2]/a[2]");
            }

            // Find the element
            IWebElement nextpage = driver.FindElement(nextpageLocator);

            // Scroll to the element using JavaScript
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView({ block: 'start' });", nextpage);
            // Wait after scrolling for a certain amount of time
            
            WebDriverWait clickableWait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
            IWebElement clickableElement = clickableWait.Until(ExpectedConditions.ElementToBeClickable(nextpage));
            System.Threading.Thread.Sleep(1000); // Adjust the time as needed
            // Click the element
            nextpage.Click();





            gatherdata(driver);
                return null;

            }

            int test()
            {
                return 0;
            }

            string gatherdata(IWebDriver driver)
            {
                string[,] CarDarray1 = new string[14, 8];
                int Counter = 0;

                for (int j = 0; j < 14; j++)
                {
                    for (int k = 0; k < 8; k++)
                    {
                        Counter = j + 1;
                        string Counter1 = Counter.ToString();
                        string[,] carclasstable1 = new string[8, 2]
                         {
                                                { "/html/body/div[1]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/section/section/a","Xpath"},// Car model
                                                { "/html/body/div[1]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/section/section/p[1]","Xpath"},// Car Engine
                                                { "/html/body/div[1]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/section/section/p[2]","Xpath"},//Extra Detais
                                                { "/html/body/div[1]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/section/section/ul","Xpath"},// Car specification
                                                { "/html/body/div[1]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/div/p/span[5]","Xpath"},// Distance from entered postcode
                                                { "/html/body/div[1]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/div/p/span[1]","Xpath"},//Seller
                                                { "/html/body/div[1]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/section/section/div","Xpath"},//Price
                                                { "/html/body/div[1]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/figure/div/img","Xpath-Image"}, //Image
                                               
                         };
                    CarDarray1[j, k] = Cardetailsfunc(carclasstable1[k, 0], carclasstable1[k, 1], driver);
                }
            }
                for (int j = 0; j < 14; j++)
                {

                    SQLupdate(CarDarray1[j, 0], CarDarray1[j, 1], CarDarray1[j, 2], CarDarray1[j, 3], CarDarray1[j, 4], CarDarray1[j, 5], CarDarray1[j, 6]);

                }
                return null;
            }

            string SQLupdate(string Car_model, string Car_engine, string Extra_details, string Car_Spec, string Distance, string Seller, string Price)

            {
                if (Car_model == "" | Car_Spec == "" | Car_engine == "" | Extra_details == "" | Distance == "" | Seller == "" | Price == "")
                {

                    return null;
                }
                else
                {
                    System.Threading.Thread.Sleep(500);
                    string Milage = GetLine(Car_Spec, 3);
                    string Reg = GetLine(Car_Spec, 1);
                    string fuel_type = GetLine(Car_Spec, 7);
                    string Tranmission = GetLine(Car_Spec, 6);
                    string connStr = "server=192.168.0.13;user=root;database=autotrader;port=3306;password=Laptop96";
                    MySqlConnection conn = new MySqlConnection(connStr);
                    conn.Open();
                    DateTime myDateTime = DateTime.Now;
                    Price = Price.Replace("Save", "");
                    string sqlFormattedDate = myDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    string sql = "INSERT INTO `autotrader`.`autotrader` (`Time`, `Car model`, `Car engine`, `Car Details`, `Car Spec`, `Distance`, `Seller`, `Price`, `Milage`, `Reg`,`Fuel type`, `Tranmission`) VALUES ('" + sqlFormattedDate + "','" + Car_model + "', '" + Car_engine + "', '" + Extra_details + "', '" + Car_Spec + "', '" + Distance + "', '" + Seller + "', '" + Price + "' ,'" + Milage + "','" + Reg + "','" + fuel_type + "','" + Tranmission + "')";
                    //sql += "+Price+";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    //MySqlDataReader rdr = cmd.ExecuteReader();
                    int value = cmd.ExecuteNonQuery();
                    conn.Close();
                    return null;
                    //create a function to check url?
                }
            }

            public string Cardetailsfunc(string HTMLCLASSName, string Type, IWebDriver driver)

            {
                string Car_Type = "";
                //string Car_Type1 = "";
                if (Type == "Class")
                //string Car_Type;
                {
                    for (int i = 0; i < 11; i++)
                    {
                        try
                        {


                            Car_Type = driver.FindElement(By.ClassName(HTMLCLASSName)).Text;
                            Car_Type = Car_Type.Replace("'", "''");


                            if (Car_Type != null)
                            {
                                return Car_Type;
                            }

                        }
                        catch (OpenQA.Selenium.NoSuchElementException)
                        {
                            return Car_Type;
                        }
                    }
                }
                if (Type == "Xpath")
                {

                    for (int i = 0; i < 11; i++)
                    {
                        try
                        {


                            Car_Type = driver.FindElement(By.XPath(HTMLCLASSName)).Text;
                            Car_Type = Car_Type.Replace("'", "''");


                            if (Car_Type != null)
                            {
                                return Car_Type;
                            }

                        }
                        catch (OpenQA.Selenium.NoSuchElementException)
                        {
                            return Car_Type;
                        }
                    }



                }
                if (Type == "Xpath-Image")
                {

                    return Car_Type;
                }

                return Car_Type;
            }

            private void button2_Click(object sender, EventArgs e)
            {
                Status_box(true);
            // Configure Firefox options with headless mode
            FirefoxOptions options = new FirefoxOptions();
            options.AddArgument("--headless"); // Enable headless mode
            IWebDriver driver = new FirefoxDriver(options);
            //IWebDriver driver = new FirefoxDriver();
            driver.Url = "https://www.autotrader.co.uk/car-search?postcode=ha80be&year-to=2023&make=Kia&include-delivery-option=on&advertising-location=at_cars&page=1";
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            //wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt("sp_message_iframe_908484"));
           // wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(By.XPath("//iframe[contains(@name, 'sp_message_iframe')]")));
            wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(By.XPath("//iframe[contains(@id, 'sp_message_iframe')]")));

            IWebElement noticeElement = null;
            try
                {
                System.Threading.Thread.Sleep(1500);
                //driver.SwitchTo().Frame("sp_message_iframe_687972");
                noticeElement = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("notice")));
            }
                catch (OpenQA.Selenium.NoSuchFrameException)
                {

                }
            if (noticeElement != null)
            {
                IWebElement childElement = noticeElement.FindElement(By.XPath("/html/body/div/div[2]/div[4]/button[2]"));
               // / html / body / div / div[2] / div[4] / button[2]
                childElement.Click();
            }
           // System.Threading.Thread.Sleep(1000);
               // IWebElement parentElement = driver.FindElement(By.Id("notice"));
                //IWebElement childElement = parentElement.FindElement(By.XPath("/html/body/div/div[2]/div[3]/div[2]/button[2]"));
               //childElement.Submit();

                System.Threading.Thread.Sleep(1500);

                driver.SwitchTo().ParentFrame();
                System.Threading.Thread.Sleep(500);
           // IList<IWebElement> iframes = driver.FindElements(By.TagName("iframe"));
           // if (iframes.Count > 0)
         //   {
          //      Console.WriteLine("There are iframes on the page.");
          //      foreach (var iframe in iframes)
           //     {
                    // Perform actions with the iframe if needed
             //       Console.WriteLine("Found iframe: " + iframe.GetAttribute("src"));
             //       IWebElement childElement = noticeElement.FindElement(By.Id("//*[@id=\"button\"]"));
             //       childElement.Click();
             //       System.Threading.Thread.Sleep(1500);

            //        driver.SwitchTo().ParentFrame();
             //   }
       //     }
          //  else
         //   {
          //      Console.WriteLine("No iframes found on the page.");
         //   }
           //*
            for (int i = 0; i < 11; i++)
                {
                    try
                    {
                        if (Elementthere == true)
                        {
                            string Car_Type = driver.FindElement(By.ClassName("bhYWPt")).Text;


                            if (Car_Type != null)
                            {
                                break;
                            }
                        }
                    }
                    catch (OpenQA.Selenium.NoSuchElementException)
                    {

                    }
                }
                //gatherdata(driver);


                for (int i = 0; i < 10; i++)
                {
                    movepagedown(driver, i);

                }



                Status_box(false);
                driver.Quit();
            }

            private void button3_Click(object sender, EventArgs e)
            {
                DialogResult dr = MessageBox.Show("Do you want to close?", "Confirm", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    this.Close();
                    //PythonEngine.Shutdown; 
                }
                else if (dr == DialogResult.No)
                {

                }
            }

            private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
            {

            }

            private void button1_Click_1(object sender, EventArgs e)
            {
                MySqlDataReader dataReader;
                string connStr = "server=192.168.0.13;user=root;database=autotrader;port=3306;password=Laptop96";
                MySqlConnection conn = new MySqlConnection(connStr);
                conn.Open();
                string sql = "(SELECT `Car model`, `Seller` ,`Reg` ,`Milage`,COUNT(*) from  `autotrader`.`autotrader` GROUP By `Car model`, `Seller` ,`Reg`,`Milage`  HAVING COUNT(*) > 1)";
                //sql += "+Price+";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                //MySqlDataReader rdr = cmd.ExecuteReader();
                //int value = cmd.ExecuteNonQuery();
                dataReader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dataReader);
                dataGridView1.DataSource = dt;
                conn.Close();

            }

            private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {

            }

            private void button4_Click(object sender, EventArgs e)
            {
                IWebDriver driver = new FirefoxDriver();
                driver.Url = "https://www.autotrader.co.uk/";
                Status_box(true);
                System.Threading.Thread.Sleep(1500);
                try
                {
                    driver.SwitchTo().Frame("sp_message_iframe_687971");

                }
                catch (OpenQA.Selenium.NoSuchFrameException)
                {

                }


                try
                {
                    driver.SwitchTo().Frame("sp_message_iframe_687972");

                }
                catch (OpenQA.Selenium.NoSuchFrameException)
                {

                }
                System.Threading.Thread.Sleep(250);
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            //wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt("sp_message_iframe_908484"));
            // wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(By.XPath("//iframe[contains(@name, 'sp_message_iframe')]")));
            wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(By.XPath("//iframe[contains(@id, 'sp_message_iframe')]")));

            IWebElement noticeElement = null;
            try
            {
                //driver.SwitchTo().Frame("sp_message_iframe_687972");
                noticeElement = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("notice")));
            }
            catch (OpenQA.Selenium.NoSuchFrameException)
            {

            }
            if (noticeElement != null)
            {
                IWebElement childElement = noticeElement.FindElement(By.XPath("/html/body/div/div[2]/div[3]/div[2]/button[2]"));
                childElement.Click();
            }
            System.Threading.Thread.Sleep(1500);

                driver.SwitchTo().ParentFrame();
                System.Threading.Thread.Sleep(500);
                IWebElement postcode = driver.FindElement(By.Id("postcode"));
                postcode.SendKeys("ha8 0be");
                IWebElement search = driver.FindElement(By.XPath("/html/body/div[3]/main/div/section[1]/div/div/div[1]/form/div[2]/div[2]/button"));
                search.Submit();

            }

            public string Python_view()
            {
                if (!PythonEngine.IsInitialized)
                {
                    Runtime.PythonDLL = @"C:\Users\Vish\AppData\Local\Programs\Python\Python38\python38.dll";
                    PythonEngine.Initialize();
                    PythonEngine.BeginAllowThreads();
                }
                string passover = "Im from c#";

            //var threadState = PythonEngine.BeginAllowThreads();
            using (Py.GIL())
            {
                //      "+ line_toread+"
                PythonEngine.Exec("import MySQLdb\r\nimport sys\r\nimport time\r\nimport matplotlib.dates\r\nfrom mysqlx import Row\r\nimport numpy as np\r\nimport random\r\nimport pandas as pd\r\nfrom matplotlib import pyplot as plt\r\nfrom datetime import datetime\r\nfrom collections import Counter\r\nfrom os.path import abspath, dirname, join\r\nimport MySQLdb as _mysql\r\nfrom tkinter import *\r\nfrom tkinter import messagebox\r\nconn = MySQLdb.connect(host='192.168.0.13',port=3306,user='root', password='Laptop96', db='autotrader')\r\ncur= conn.cursor()\r\ntime.sleep(3)\r\nprint(\"hello\")\r\nSQLselected_data=\"" + line_toread+"\" \" \"\r\n#SQLselected_data= \"KIA RIO;AH Cars - See all 4 cars;2013 (13 reg);165,494 miles;21\"\r\nprint(SQLselected_data)\r\nSQLarray1= SQLselected_data.split(\";\")\r\nprint(SQLarray1)\r\nSQLarray=SQLarray1\r\ncur.execute('''SELECT `Price`, `Time` from  `autotrader`.`autotrader` where `Car model`=%s AND `Seller`=%s and `Milage`=%s AND `Reg`=%s''', (SQLarray[0],SQLarray[1],SQLarray[3],SQLarray[2]))\r\nr=cur.fetchall()\r\nprint(r)\r\nx,y =zip(*r)\r\nx= [x.replace(\"\\r\\n\",\"\") for x in x]\r\nprint(x)\r\nprint(y)\r\nplt.plot_date(y,x)\r\nplt.show()\r\nconn.close()\r\n");
                //PythonEngine.Exec("from tkinter import *\r\nfrom tkinter import messagebox\r\n  \r\n     \r\n# object of TK()\r\nmain = Tk()\r\n \r\n# function to use the\r\n# askquestion() function\r\ndef Submit():\r\n    messagebox.askquestion(\"" + textboxtext + "\",\r\n                           \"Do you want to Submit\")\r\n     \r\n# setting geometry of window\r\n# instance\r\nmain.geometry(\"100x100\")\r\n \r\n# creating Window\r\nB1 = Button(main, text = \"Submit\", command = Submit)\r\n \r\n# Button positioning\r\nB1.pack()  \r\n \r\n# infinite loop till close\r\nmain.mainloop() ");
                //PythonEngine.Exec("import MySQLdb\r\nimport sys\r\nimport time\r\nimport matplotlib.dates\r\nfrom mysqlx import Row\r\nimport numpy as np\r\nimport random\r\nimport pandas as pd\r\nfrom matplotlib import pyplot as plt\r\nfrom datetime import datetime\r\nfrom collections import Counter\r\nfrom os.path import abspath, dirname, join\r\nimport MySQLdb as _mysql\r\nfrom tkinter import *\r\nfrom tkinter import messagebox\r\nmain = Tk()\r\ndef Submit():\r\n    messagebox.askquestion(\"Form\",\r\n                           \"Do you want to Submit\")\r\nmain.geometry(\"100x100\")\r\n \r\n# creating Window\r\nB1 = Button(main, text = \"Submit\", command = Submit)\r\n \r\n# Button positioning\r\nB1.pack()  \r\n \r\n# infinite loop till close\r\nmain.mainloop() \r\nconn = MySQLdb.connect(host='localhost',port=3306,user='root', password='Laptop96', db='zoopla data')\r\ncur= conn.cursor()\r\ntime.sleep(3)\r\nprint(\"hello\")\r\nSQLselected_data= \""+line_toread+"\"\r\n#SQLselected_data= \"KIA RIO;AH Cars - See all 4 cars;2013 (13 reg);165,494 miles;21\"\r\nprint(SQLselected_data)\r\nSQLarray1= SQLselected_data.split(\";\")\r\nprint(SQLarray1)\r\nSQLarray=SQLarray1\r\ncur.execute('''SELECT `Price`, `Time` from  `autotrader`.`autotrader` where `Car model`=%s AND `Seller`=%s and `Milage`=%s AND `Reg`=%s''', (SQLarray[0],SQLarray[1],SQLarray[3],SQLarray[2]))\r\nr=cur.fetchall()\r\nprint(r)\r\nx,y =zip(*r)\r\nx= [x.replace(\"\\r\\n\",\"\") for x in x]\r\nprint(x)\r\nprint(y)\r\nplt.plot_date(y,x)\r\nplt.show()\r\nconn.close()");
                //PythonEngine.Shutdown;           
                //PythonEngine.EndAllowThreads();//your actual Python script content goes here...    
            }
                return null;
            }
            public void button7_Click(object sender, EventArgs e)
            {
                Status_box(true);
                if (Status.Text == "Running")
                {
                DataGridView dtg = new DataGridView();
                dtg = dataGridView1;
                // dtg.A
                dtg.AutoResizeRows();
                int rowcount = dtg.ColumnCount;
                List<String> list = new List<String>();

                for (int i = 0; i < dtg.ColumnCount; i++)
                {
                    list.Add(dtg.CurrentRow.Cells[i].Value.ToString());
                }
                //myGrid.Items[0].Cells.Count


                textBox1.Text = string.Join(Environment.NewLine, list);
                textboxtext = textBox1.Text;
                //line_toread = textboxtext.Split(new string[] { "\r\n" }, StringSplitOptions.None);
                line_toread = textboxtext.Replace("\r\n", ";");
                Python_view();

                }
                Status_box(false);
            }
            private void button6_Click(object sender, EventArgs e)
            {
                DataGridView dtg = new DataGridView();
                dtg = dataGridView1;
                // dtg.A
                dtg.AutoResizeRows();
                int rowcount = dtg.ColumnCount;
                List<String> list = new List<String>();

                for (int i = 0; i < dtg.ColumnCount; i++)
                {
                    list.Add(dtg.CurrentRow.Cells[i].Value.ToString());
                }
                //myGrid.Items[0].Cells.Count


                textBox1.Text = string.Join(Environment.NewLine, list);
                textboxtext = textBox1.Text;
            //line_toread = textboxtext.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            line_toread = textboxtext.Replace("\r\n", ";");
            }

            private void button5_Click(object sender, EventArgs e)
            {

            }

            private void textBox1_TextChanged(object sender, EventArgs e)
            {

            }

            private void Status_TextChanged(object sender, EventArgs e)
            {

            }
        


    
    }
}