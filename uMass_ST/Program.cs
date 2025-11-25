using System;
using System.Diagnostics;
using System.Windows.Forms;

using uMass_ST.Forms;
using uMass_ST.Processes;
using uMass_ST.Forms;
using uMass_ST.Definitions;
using uMass_ST.Libraries;
using uMass_ST.Utilities;
using uMass_ST.Libraries.HirataLoadPort;

namespace uMass
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool createNew;
            System.Threading.Mutex mutex = new System.Threading.Mutex(true, Application.ProductName, out createNew);
            if (createNew)
            {
                Process process = new Process();
                try
                {
                    Application.EnableVisualStyles();

                    var frmMain = new FORM_MAIN();

                    Application.Run(frmMain);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                finally
                {
                    mutex.ReleaseMutex();
                    Application.Exit();
                    Environment.Exit(0);
                }
            }
            else
            {
                MessageBox.Show("Program Already Running. Please close program or end process of Machine.");
                Application.Exit();
            }
        }
    }
}