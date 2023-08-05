using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

using System.Linq;

using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;

using MySql.Data.MySqlClient;
using OpenQA.Selenium.Internal;
using System.Runtime.InteropServices;
using System.Data.SqlClient;
using static System.Collections.Specialized.BitVector32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
using System.Diagnostics.Metrics;
using IronOcr;
using System.Xml.Linq;
using IronOcr.Exceptions;
using System.Runtime.CompilerServices;

namespace Autotrader_tracker
{

    public partial class Autotrader : Form
    {

        bool Elementthere;
        bool Elementthere1; 
       // string Status_update = "Idle";
        public void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            
            
        }

        
           
        

        public Autotrader()
        {
            InitializeComponent();
            Status.Text = "Idle";
        }

        string Status_box()
        {
            Status.Text = "Idle";
            return null;
        }
        string GetLine(string text, int lineNo)
        {
            string[] lines = text.Replace("\r", "").Split('\n');
            return lines.Length >= lineNo ? lines[lineNo - 1] : null;
        }
        private void button1_Click(object sender, EventArgs e)
        {
           

        }
        private string SQLupdate(string Car_model, string Car_engine, string Extra_details, string Car_Spec, string Distance, string Seller, string Price )

        {
            if (Car_model == "" | Car_Spec == "" | Car_engine == "" | Extra_details == "" | Distance == "" | Seller == "" | Price == "")
            {

                return null;
            }
            else
            {
                System.Threading.Thread.Sleep(1000);
                string Milage= GetLine(Car_Spec, 3);
                string Reg=GetLine(Car_Spec, 1);
                string fuel_type=GetLine(Car_Spec, 7);
                string Tranmission=GetLine(Car_Spec, 6);
                string connStr = "server=localhost;user=root;database=zoopla data;port=3306;password=Laptop96";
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

                        // driver = new FirefoxDriver();
                        // string Car_Type = driver.FindElement(By.XPath("/html/body/div[3]/div[1]/main/article/div[2]/ul/li[1]/section/div/div/div/section/section/a")).Text;
                        Car_Type = driver.FindElement(By.ClassName(HTMLCLASSName)).Text;
                        Car_Type = Car_Type.Replace("'", "''");
                        //String Temp = driver.FindElement(By.XPath("/html/body/div[3]/div[1]/main/article/div[2]/ul/li[1]/section/div/div/div/section/section/a")).Text;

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

                            // driver = new FirefoxDriver();
                            // string Car_Type = driver.FindElement(By.XPath("/html/body/div[3]/div[1]/main/article/div[2]/ul/li[1]/section/div/div/div/section/section/a")).Text;
                            Car_Type = driver.FindElement(By.XPath(HTMLCLASSName)).Text;
                            Car_Type = Car_Type.Replace("'", "''");
                            //String Temp = driver.FindElement(By.XPath("/html/body/div[3]/div[1]/main/article/div[2]/ul/li[1]/section/div/div/div/section/section/a")).Text;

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
                try
                {
                    var images = driver.FindElement(By.XPath(HTMLCLASSName));
                    var ImageURl = images.GetAttribute("src");
                    var ImageName = images.GetAttribute("alt");
                    WebClient Downloader = new WebClient();
                    Downloader.DownloadFile(ImageURl, "C:\\Users\\Vish\\OneDrive\\Documents\\Image Downloads\\" + ".jpg");

                    var ocr = new IronTesseract();
                    using (var Input = new OcrInput(@"C:\Users\Vish\OneDrive\Documents\Image Downloads\.jpg"))
                    {
                        try
                        {
                            Input.DeNoise();
                            Input.Deskew();
                            Input.FindTextRegion();
                            OcrResult result = ocr.Read(Input);
                            var Result = ocr.Read(Input);
                            string LP = Result.Text;
                            //string imageText = new IronTesseract().Read(@"C:\Users\Vish\OneDrive\Documents\Image Downloads\closeup.jpg").Text;
                            Downloader.Dispose();
                        }
                        catch (System.DivideByZeroException)
                        {
                            return Car_Type;
                        }
                        catch(IronOcr.Exceptions.IronOcrNativeException)

                        { 
                            return Car_Type;
                        
                        }

                    }


                }
                catch (OpenQA.Selenium.NoSuchElementException)
                {
                    return Car_Type;
                }
                return Car_Type;
            }
                return Car_Type;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Status.Text = "Running";
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "https://www.autotrader.co.uk/car-search?postcode=ha80be&year-to=2023&make=Kia&include-delivery-option=on&advertising-location=at_cars&page=1";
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

            IWebElement parentElement = driver.FindElement(By.Id("notice"));
            IWebElement childElement = parentElement.FindElement(By.XPath("/html/body/div/div[2]/div[3]/div[2]/button[2]"));
            childElement.Submit();

            System.Threading.Thread.Sleep(1500);

            driver.SwitchTo().ParentFrame();
            System.Threading.Thread.Sleep(1500);

            //IWebElement element = driver.(By.Id("UserName"));
            //string Cardetails = driver.FindElement(By.Id("202307129557840")).Text;
            // IWebElement parentElement1 = driver.FindElement(By.ClassName("sc-dSbvwS"));
            // IWebElement childElement1 = parentElement1.FindElement(By.ClassName("sc-kPTPQs"));

            string Cardetails = driver.FindElement(By.ClassName("sc-dSbvwS")).Text;

            try
            {
                //Using Xpath sometime works, sometimes it doesnt, using classnames seems to work always
                Elementthere1 = driver.FindElement(By.XPath("/html/body/div[3]/div[1]/main/article/div[2]/ul/li[1]/section/div/div/div/section/section/a")).Displayed;

                Elementthere = driver.FindElement(By.ClassName("bhYWPt")).Displayed;
                //Elementthere2 = driver.FindElement(By.CssSelector("#\\32 02304096113221 > div:nth-child(2) > div:nth-child(1) > div:nth-child(2) > section:nth-child(2) > section:nth-child(1) > a:nth-child(2)")).Displayed;

            }
            catch (OpenQA.Selenium.NoSuchElementException)
            {

            }
            System.Threading.Thread.Sleep(1500);

            for (int i = 0; i < 11; i++)
            {
                try
                {
                    if (Elementthere == true)
                    {
                        // string Car_Type = driver.FindElement(By.XPath("/html/body/div[3]/div[1]/main/article/div[2]/ul/li[1]/section/div/div/div/section/section/a")).Text;
                        string Car_Type = driver.FindElement(By.ClassName("bhYWPt")).Text;
                        //String Temp = driver.FindElement(By.XPath("/html/body/div[3]/div[1]/main/article/div[2]/ul/li[1]/section/div/div/div/section/section/a")).Text;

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
            string[,] CarDarray1 = new string[14,8];
            int Counter = 0;

                for (int j = 0; j < 14; j++)
                {
                    for (int k = 0; k < 8; k++)
                    {
                        Counter = j + 1;
                        string Counter1 = Counter.ToString();
                        string[,] carclasstable1 = new string[8, 2]
                        {
                                                { "/html/body/div[3]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/section/section/a","Xpath"},// Car model
                                                { "/html/body/div[3]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/section/section/p[1]","Xpath"},// Car Engine
                                                { "/html/body/div[3]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/section/section/p[2]","Xpath"},//Extra Detais
                                                { "/html/body/div[3]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/section/section/ul","Xpath"},// Car specification
                                                { "/html/body/div[3]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/div/p/span[5]","Xpath"},// Distance from entered postcode
                                                { "/html/body/div[3]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/div/p/span[1]","Xpath"},//Seller
                                                { "/html/body/div[3]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/div/section/section/div","Xpath"},//Price
                                                { "/html/body/div[3]/div[1]/main/article/div[2]/ul/li[" + Counter1 + "]/section/div/div/figure/div/img","Xpath-Image"}, //Image
                        };
                        
                    

                        CarDarray1[j, k] = Cardetailsfunc(carclasstable1[k, 0], carclasstable1[k, 1], driver);
                    }
                }


               
                
            driver.Quit();
           /* string[,] carclasstablesql = new string[7, 1]
            {
                { "Car Model" },
                { "Car Engine" },
                { "Extra Detail" },
                { "Car Spec" },
                { "Distance from postcode" },
                { "Seller" },
                { "Price" },
            };*/
           for (int j = 0; j < 14; j++)
            {
               
               

                   
                    
                 SQLupdate(CarDarray1[j,0], CarDarray1[j, 1], CarDarray1[j, 2], CarDarray1[j, 3], CarDarray1[j, 4], CarDarray1[j, 5], CarDarray1[j, 6]);



                
            }

            Status_box();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Do you want to close?", "Confirm", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                this.Close();
            }
            else if (dr == DialogResult.No)
            {

            }
        }

       
    }
}