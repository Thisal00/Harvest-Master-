using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Settings : Form
    {
        public Settings()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            themeapply();
        }

        private void savebutt_Click(object sender, EventArgs e)
        {
            try
            {
                string dbcs = "";
                if (dbstring.Content.Contains("MultipleActiveResultSets=True"))
                {
                    dbcs = dbstring.Content.Trim();
                }
                else
                {
                    dbcs = $"{dbstring.Content.Trim()}MultipleActiveResultSets=True";
                }
                Properties.Settings.Default.UserEmail = email.Content.Trim();
                Properties.Settings.Default.ThemeSelect = themeselect.SelectedIndex;
                Properties.Settings.Default.BusinessName = businessname.Content.Trim();
                Properties.Settings.Default.PassKey = passkey.Content.Trim();
                Properties.Settings.Default.ConnectionString = dbcs;
                Properties.Settings.Default.Logo1Path = logo1path.Content.Trim();
                Properties.Settings.Default.Logo2Path = logo2path.Content.Trim();
                Properties.Settings.Default.Save();

                MessageBox.Show("Settings saved successfully!", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving settings: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void themeapply()
        {
            try
            {
                logo.Image = Image.FromFile(Properties.Settings.Default.Logo1Path);
                if (Properties.Settings.Default.ThemeSelect == 1)
                {
                    foreach (Control ctrl in cuiGradientPanel1.Controls)
                    {
                        if (ctrl is Label lbl)
                        {
                            lbl.ForeColor = Properties.Settings.Default.ForeDark;
                        }
                    }

                    currentpw.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    newpw.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    verifypw.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    email.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    passkey.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    logo1path.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    logo2path.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    dbstring.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    businessname.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    themeselect.BackgroundColor = Properties.Settings.Default.ItemColorDark;

                    this.BackColor = Properties.Settings.Default.SecondaryDark;
                    pick1butt.NormalBackground = Properties.Settings.Default.TextColor1;
                    pick2butt.NormalBackground = Properties.Settings.Default.TextColor1;
                    pick1butt.NormalForeColor = Properties.Settings.Default.TextColor2;
                    pick2butt.NormalForeColor = Properties.Settings.Default.TextColor2;
                    cuiGradientPanel1.PanelColor1 = Properties.Settings.Default.PrimaryDark;
                    cuiGradientPanel1.PanelColor2 = Properties.Settings.Default.SecondaryDark;
                    autodb.NormalBackground = Properties.Settings.Default.TextColor1;
                    autodb.NormalImageTint = Properties.Settings.Default.TextColor2;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error applying theme: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void changepwbut_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentpw.Content.Trim() == Properties.Settings.Default.AdminPW &&
                    newpw.Content.Trim() == verifypw.Content.Trim())
                {
                    Properties.Settings.Default.AdminPW = newpw.Content.Trim();
                    Properties.Settings.Default.Save();

                    MessageBox.Show("Password Updated Successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Passwords do not match or current password is wrong",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating password: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exitbutt_Click(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error closing form: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pick1butt_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = "Select an Image";
                    ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string selectedImagePath = ofd.FileName;
                        logo1path.Content = selectedImagePath;
                        Properties.Settings.Default.Logo1Path = selectedImagePath;
                        Properties.Settings.Default.Save();

                        MessageBox.Show("Selected Path: " + selectedImagePath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting logo 1: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pick2butt_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = "Select an Image";
                    ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string selectedImagePath = ofd.FileName;
                        logo2path.Content = selectedImagePath;
                        Properties.Settings.Default.Logo2Path = selectedImagePath;
                        Properties.Settings.Default.Save();

                        MessageBox.Show("Selected Path: " + selectedImagePath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting logo 2: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            try
            {
                if (Properties.Settings.Default.ThemeSelect == 0)
                {
                    themeselect.SelectedItem = "Light";
                }
                else
                {
                    themeselect.SelectedItem = "Dark";
                }

                email.Content = Properties.Settings.Default.UserEmail;
                passkey.Content = Properties.Settings.Default.PassKey;
                logo1path.Content = Properties.Settings.Default.Logo1Path;
                logo2path.Content = Properties.Settings.Default.Logo2Path;
                dbstring.Content = Properties.Settings.Default.ConnectionString;
                businessname.Content = Properties.Settings.Default.BusinessName;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading settings: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void autodb_Click(object sender, EventArgs e)
        {
            string projectPath = Directory.GetParent(Directory.GetParent(Application.StartupPath).FullName).FullName;
            string dbPath = Path.Combine(projectPath, "HarvestMaster.mdf");
            if (File.Exists(dbPath))
            {
                MessageBox.Show($"Database found at {dbPath}");
                string connStr = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={dbPath};Integrated Security=True;MultipleActiveResultSets=True";
                Properties.Settings.Default.ConnectionString = connStr;
                Properties.Settings.Default.Save();
                dbstring.Content = Properties.Settings.Default.ConnectionString;
            }
            else
            {
                MessageBox.Show("Could not find Database");
            }
        }
    }
}
