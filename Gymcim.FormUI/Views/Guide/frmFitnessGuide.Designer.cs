namespace Gymcim.FormUI.Views.Guide
{
    partial class frmFitnessGuide
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lnkHome = new MetroFramework.Controls.MetroLink();
            this.webViewGuide = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.SuspendLayout();
            // 
            // lnkHome
            // 
            this.lnkHome.BackColor = System.Drawing.Color.White;
            this.lnkHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkHome.FontSize = MetroFramework.MetroLinkSize.Tall;
            this.lnkHome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(26)))), ((int)(((byte)(66)))));
            this.lnkHome.Location = new System.Drawing.Point(23, 33);
            this.lnkHome.Name = "lnkHome";
            this.lnkHome.Size = new System.Drawing.Size(103, 24);
            this.lnkHome.TabIndex = 0;
            this.lnkHome.Text = "Ana Sayfa";
            this.lnkHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lnkHome.UseCustomForeColor = true;
            this.lnkHome.UseSelectable = true;
            this.lnkHome.Click += new System.EventHandler(this.lnkHome_Click);
            // 
            // webViewGuide
            // 
            this.webViewGuide.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webViewGuide.Location = new System.Drawing.Point(23, 63);
            this.webViewGuide.Name = "webViewGuide";
            this.webViewGuide.Size = new System.Drawing.Size(754, 364);
            this.webViewGuide.Source = new System.Uri("https://www.who.int/news-room/fact-sheets/detail/physical-activity", System.UriKind.Absolute);
            this.webViewGuide.TabIndex = 1;
            // 
            // frmFitnessGuide
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.webViewGuide);
            this.Controls.Add(this.lnkHome);
            this.Name = "frmFitnessGuide";
            this.Text = "Fitness Rehberi";
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroLink lnkHome;
        private Microsoft.Web.WebView2.WinForms.WebView2 webViewGuide;
    }
}
