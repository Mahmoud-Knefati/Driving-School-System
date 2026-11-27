using System;
using System.Windows.Forms;
using PresentationLayer.Applications.Local_driving_license_application;
using PresentationLayer.Licenses.International_licenses;
using PresentationLayer.Tests;
using PresentationLayer.Tests.Test_type;

namespace PresentationLayer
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
            Application.Run(new frmLogin());
        }
    }
}
