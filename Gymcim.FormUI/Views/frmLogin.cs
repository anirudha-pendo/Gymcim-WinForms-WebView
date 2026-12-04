
using Gymcim.Business.Abstract;
using Gymcim.Business.DependencyResolvers.Ninject;
using Gymcim.Entities.Concrete;
using Gymcim.FormUI.Utilities;
using MetroFramework;
using Pendo.Desktop;
using System.Collections.Generic;

namespace Gymcim.FormUI.Views
{
    public partial class frmLogin : MetroFramework.Forms.MetroForm
    {
        IUserService userService;

        public frmLogin()
        {
            InitializeComponent();
            userService = InstanceFactory.GetInstance<IUserService>();
        }

        private void btnReset_Click(object sender, System.EventArgs e)
        {
            tbxEmail.Text = "";
            tbxPassword.Text = "";
        }

        private void btnLogin_Click(object sender, System.EventArgs e)
        {
            User user = userService.LoginWithEmailAndPassword(tbxEmail.Text.Trim(), tbxPassword.Text.Trim());
            if (user != null)
            {
                Session.currentUser = user;
                Session.currentGym = user.Gym;
                PendoSdk.Identify(user.UserID.ToString(), Session.currentGym.GymID.ToString(),
                    visitorMetadata: new Dictionary<string, object>
                    {
                        { "userId", user.UserID },
                        { "userName", user.UserName },
                        { "userMail", user.UserMail },
                        { "accessFlags", user.AccessFlags },
                        { "gymId", user.GymID }
                    },
                    accountMetadata: new Dictionary<string, object>
                    {
                        { "gymId", Session.currentGym.GymID },
                        { "gymName", Session.currentGym.GymName }
                    });
                NavigationTool.Open(this, new frmHome());
            }
            else
            {
                // Track a failed sign-in attempt. Only flags are sent, never the email or password.
                PendoSdk.Track("login_failed", new Dictionary<string, object>
                {
                    { "email_provided", tbxEmail.Text.Trim() != "" },
                    { "password_provided", tbxPassword.Text.Trim() != "" }
                });
                MetroMessageBox.Show(this,
                    "Bu bilgilere ait bir kullanıcı bulunamadı.", 
                    "Hata!", 
                    System.Windows.Forms.MessageBoxButtons.OK, 
                    System.Windows.Forms.MessageBoxIcon.Error,
                    100);
            }
                
        }

        private void lbForgetPass_Click(object sender, System.EventArgs e)
        {
            MetroMessageBox.Show(this,
                    "Bu özellik aktif değil.",
                    "Uyarı!",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information,
                    100);
        }
    }
}
