using System;
using System.Windows.Forms;

namespace Student_Clearance_1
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

            // Start the application with LoginForm
            Application.Run(new LoginForm());
        }
    }
}