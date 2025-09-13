using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            try
            {
                InitializeComponent();
                FormHelper.DisableCloseAndMaximize(this);
                this.Icon = new Icon(Properties.Settings.Default.IconPath);
                GetGreeting();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while initializing the form.\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AdminLogin_Load(object sender, EventArgs e)
        {
            themeapply();
        }

        public void GetGreeting()
        {
            try
            {
                int hour = DateTime.Now.Hour;
                string greeting;

                if (hour >= 5 && hour < 12)
                    greeting = "Good Morning!";
                else if (hour >= 12 && hour < 15)
                    greeting = "Good Afternoon!";
                else if (hour >= 15 && hour < 19)
                    greeting = "Good Evening!";
                else
                    greeting = "Welcome!";

                this.greeting.Text = greeting;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while setting greeting.\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttexit_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while exiting.\n" + ex.Message,
                                "Exit Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttlogin_Click(object sender, EventArgs e)
        {
            try
            {
                string un = this.username.Content.Trim();
                string pw = this.password.Content.Trim();

                if (un == Properties.Settings.Default.AdminUN && pw == Properties.Settings.Default.AdminPW)
                {
                    MessageBox.Show("Login Successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Incorrect Username or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    username.Content = "";
                    password.Content = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while logging in.\n" + ex.Message,
                                "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void themeapply()
        {
            try
            {
                logo.BackgroundImage = Image.FromFile(Properties.Settings.Default.Logo1Path);
                logo2.BackgroundImage = Image.FromFile(Properties.Settings.Default.Logo2Path);

                if (Properties.Settings.Default.ThemeSelect == 1)
                {
                    cuiGradientPanel1.PanelColor1 = Properties.Settings.Default.PrimaryDark;
                    cuiGradientPanel1.PanelColor2 = Properties.Settings.Default.SecondaryDark;
                    greeting.ForeColor = Properties.Settings.Default.ForeDark;
                    label1.ForeColor = Properties.Settings.Default.ForeDark;
                    label2.ForeColor = Properties.Settings.Default.ForeDark;
                    forgotpassword.LinkColor = Properties.Settings.Default.ForeDark;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load theme.\n" + ex.Message,
                                "Theme Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void forgotpassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Reset_Password reset_Password = new Reset_Password();
                reset_Password.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Reset Password form.\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
