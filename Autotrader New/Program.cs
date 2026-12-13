using Autotrader_tracker;
using System;
using System.Windows.Forms;

namespace Autotrader_New
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Application.Run(new Autotrader());
            }
            catch (TypeInitializationException ex) when (ex.InnerException != null)
            {
                // Usually a missing setting in local.config - show the real reason.
                MessageBox.Show(ex.InnerException.Message, "Autotrader tracker - setup problem");
            }
        }
    }
}
