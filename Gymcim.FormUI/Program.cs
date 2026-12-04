using Gymcim.FormUI.Views;
using Pendo.Desktop.WinForms;
using System;
using System.Windows.Forms;

namespace Gymcim.FormUI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            PendoWinForms.Initialize("e9e30add-5a03-4d54-bbc3-9fdfbad91e20", "https://data.pendo-dev.pendo-dev.com");
            Application.Run(new frmLogin());
        }
    }
}
