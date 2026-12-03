using Gymcim.FormUI.Utilities;
using System;

namespace Gymcim.FormUI.Views.Guide
{
    public partial class frmFitnessGuide : MetroFramework.Forms.MetroForm
    {
        public frmFitnessGuide()
        {
            InitializeComponent();
            Pendo.Desktop.WebView2.PendoWebView2.Attach(webViewGuide, "https://cdn.pendo-dev.pendo-dev.com");
        }

        private void lnkHome_Click(object sender, EventArgs e)
        {
            NavigationTool.Open(this, new frmHome());
        }
    }
}
