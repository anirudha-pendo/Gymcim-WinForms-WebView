using Gymcim.FormUI.Utilities;
using Microsoft.Web.WebView2.Core;
using System;
using System.IO;
using System.Windows.Forms;

namespace Gymcim.FormUI.Views.Guide
{
    public partial class frmFitnessGuide : MetroFramework.Forms.MetroForm
    {
        public frmFitnessGuide()
        {
            InitializeComponent();
            Pendo.Desktop.WebView2.PendoWebView2.Attach(webViewGuide, "https://cdn.pendo-dev.pendo-dev.com");
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await webViewGuide.EnsureCoreWebView2Async();
            webViewGuide.CoreWebView2.SetVirtualHostNameToFolderMapping("gymcim.app", Path.Combine(Application.StartupPath, "WebContent"), CoreWebView2HostResourceAccessKind.Allow);
            webViewGuide.CoreWebView2.Navigate("https://gymcim.app/index.html");
        }

        private void lnkHome_Click(object sender, EventArgs e)
        {
            NavigationTool.Open(this, new frmHome());
        }
    }
}
