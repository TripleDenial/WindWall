using System;
using System.Windows.Forms;
using WWCoreLib;

namespace WindWallServerApp
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                WW.DuplicateCheck();
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new WindWallServerApp());
            }
            catch (Exception ex)
            {
                if (ex.Data.Contains("duplicate") && (bool)ex.Data["duplicate"] == true)
                    MessageBox.Show(ex.Message);
                else
                    MessageBox.Show(ex.Message + "\r\n" + ex.StackTrace);
                WWLogger.LogThis("WindWallServerApp", ex.Message, ex.StackTrace);
            }
        }
    }
}
