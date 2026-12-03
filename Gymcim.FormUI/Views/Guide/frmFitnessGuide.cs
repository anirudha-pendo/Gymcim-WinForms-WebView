using Gymcim.FormUI.Utilities;
using System;

namespace Gymcim.FormUI.Views.Guide
{
    public partial class frmFitnessGuide : MetroFramework.Forms.MetroForm
    {
        public frmFitnessGuide()
        {
            InitializeComponent();
        }

        private void lnkHome_Click(object sender, EventArgs e)
        {
            NavigationTool.Open(this, new frmHome());
        }
    }
}
