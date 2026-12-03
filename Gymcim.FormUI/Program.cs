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
            PendoWinForms.Initialize("b33ee108-e3ae-480e-8c89-880377345829", "https://data.pendo-dev.pendo-dev.com");
            Application.Run(new frmLogin());
        }
    }
}
