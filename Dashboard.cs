using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            try
            {
                applytheme();
                loaddashboarddata();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error applying theme: " + ex.Message,
                                "Theme Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void alertbutt_Click(object sender, EventArgs e)
        {
            try
            {
                Alerts alerts = new Alerts();
                alerts.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Alerts: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void weatherbutt_Click(object sender, EventArgs e)
        {
            try
            {
                Weather weather = new Weather();
                weather.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Weather: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void emailbutt_Click(object sender, EventArgs e)
        {
            try
            {
                Email_Sender email = new Email_Sender();
                email.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Email Sender: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void managebutt_Click(object sender, EventArgs e)
        {
            try
            {
                Field_Manager field_Manager = new Field_Manager();
                field_Manager.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Field Manager: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cyclebutt_Click(object sender, EventArgs e)
        {
            try
            {
                Crop_Cycle_Manager crop_Cycle_Manager = new Crop_Cycle_Manager();
                crop_Cycle_Manager.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Crop Cycle Manager: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void harvestbutt_Click(object sender, EventArgs e)
        {
            try
            {
                Harvest_Manager harvest_Manager = new Harvest_Manager();
                harvest_Manager.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Harvest Manager: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void irrigationbutt_Click(object sender, EventArgs e)
        {
            try
            {
                Irrigation_Manager irrigation_Manager = new Irrigation_Manager();
                irrigation_Manager.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Irrigation Manager: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void settingsbutt_Click(object sender, EventArgs e)
        {
            try
            {
                Settings settings = new Settings();
                settings.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Settings: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void logoutbutt_Click(object sender, EventArgs e)
        {
            try
            {
                AdminLogin adminLogin = new AdminLogin();
                adminLogin.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error logging out: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void assistant_Click(object sender, EventArgs e)
        {
            try
            {
                Assistant assistant = new Assistant();
                assistant.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Assistant: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void applytheme()
        {
            try
            {
                logo.BackgroundImage = Image.FromFile(Properties.Settings.Default.Logo1Path);
                logo2.BackgroundImage = Image.FromFile(Properties.Settings.Default.Logo2Path);

                if (Properties.Settings.Default.ThemeSelect == 1)
                {
                    cuiGradientPanel7.PanelColor1 = Properties.Settings.Default.PrimaryDark;
                    cuiGradientPanel7.PanelColor2 = Properties.Settings.Default.SecondaryDark;
                    emailbutt.NormalImageTint = Color.White;
                    weatherbutt.NormalImageTint = Color.White;
                    infobutt.NormalImageTint = Color.White;
                    alertbutt.NormalImageTint = Color.White;
                    assistant.NormalImageTint = Color.White;
                    managebutt.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                    cyclebutt.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                    harvestbutt.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                    irrigationbutt.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                    settingsbutt.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                    managebutt.NormalForeColor = Properties.Settings.Default.TextColor2;
                    cyclebutt.NormalForeColor = Properties.Settings.Default.TextColor2;
                    harvestbutt.NormalForeColor = Properties.Settings.Default.TextColor2;
                    irrigationbutt.NormalForeColor = Properties.Settings.Default.TextColor2;
                    settingsbutt.NormalForeColor = Properties.Settings.Default.TextColor2;
                    managebutt.NormalImageTint = Properties.Settings.Default.TextColor2;
                    cyclebutt.NormalImageTint = Properties.Settings.Default.TextColor2;
                    harvestbutt.NormalImageTint = Properties.Settings.Default.TextColor2;
                    irrigationbutt.NormalImageTint = Properties.Settings.Default.TextColor2;
                    settingsbutt.NormalImageTint = Properties.Settings.Default.TextColor2;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Theme apply error: " + ex.Message,
                                "Theme Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void loaddashboarddata()
        {
            double allCropAcres = 0;
            double usedacres = 0;
            double totalacres = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();

                    string queryFields = @"
                    SELECT 
                        COUNT(*) AS TotalRecords,
                        SUM(Acres) AS TotalAcres,
                        SUM(CASE WHEN CurrentlyUsed = 1 THEN Acres ELSE 0 END) AS TotalAcresCurrentlyUsed
                    FROM Fields";

                    using (SqlCommand cmd = new SqlCommand(queryFields, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            nfields.Content =  reader["TotalRecords"].ToString();
                            totalacres = Convert.ToDouble(reader["TotalAcres"]);
                            usedacres = Convert.ToDouble(reader["TotalAcresCurrentlyUsed"]);
                        }
                    }

                    string queryAcres = "SELECT SUM(Acres) FROM CropCycles";
                    using (SqlCommand cmd = new SqlCommand(queryAcres, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        allCropAcres = Convert.ToDouble(result);
                    }

                    string queryUniqueCrop = "SELECT COUNT(DISTINCT CropType) AS UniqueCropTypes FROM CropCycles";
                    using (SqlCommand cmd = new SqlCommand(queryUniqueCrop, conn))
                    {
                        int uniqueCropTypes = (int)cmd.ExecuteScalar();
                        ntypes.Content = uniqueCropTypes.ToString();
                    }


                    string queryCropStats = @";WITH CropSummary AS (SELECT CropType, SUM(Acres) AS TotalAcres FROM CropCycles GROUP BY CropType) SELECT 
                                                (SELECT TOP 1 CropType FROM CropSummary ORDER BY TotalAcres ASC) AS LeastCrop,
                                                (SELECT TOP 1 TotalAcres FROM CropSummary ORDER BY TotalAcres ASC) AS LeastAcres,
                                                (SELECT TOP 1 CropType FROM CropSummary ORDER BY TotalAcres DESC) AS MostCrop,
                                                (SELECT TOP 1 TotalAcres FROM CropSummary ORDER BY TotalAcres DESC) AS MostAcres;";

                    using (SqlCommand cmd = new SqlCommand(queryCropStats, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        string leastCrop = null;
                        double leastAcres = 0;
                        string mostCrop = null;
                        double mostAcres = 0;

                        if (reader.Read())
                        {
                            leastCrop = reader["LeastCrop"].ToString();
                            leastAcres = Convert.ToDouble(reader["LeastAcres"]);

                            mostCrop = reader["MostCrop"].ToString();
                            mostAcres = Convert.ToDouble(reader["MostAcres"]);
                        }

                        leastcroptxt.Content = leastCrop.ToString();
                        mostcroptxt.Content = mostCrop.ToString();
                        usedacrestxt.Content = usedacres.ToString();
                        totalacrestxt.Content = totalacres.ToString();

                        try
                        {
                            double mostcroppctg = (mostAcres / allCropAcres) * 100;
                            double leastcroppctg = (leastAcres / allCropAcres) * 100;
                            double usedacrespctg = (usedacres / totalacres) * 100;

                            leastcropchart.ProgressValue = Convert.ToInt32(leastcroppctg);
                            mostcropchart.ProgressValue = Convert.ToInt32(mostcroppctg);
                            usedacreschart.ProgressValue = Convert.ToInt32(usedacrespctg);

                            pctgleastcrop.Text = $"{leastcropchart.ProgressValue.ToString()}%";
                            pctgmostcrop.Text = $"{mostcropchart.ProgressValue.ToString()}%";
                            pctgusedacres.Text = $"{usedacreschart.ProgressValue.ToString()}%";
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        private void infobutt_Click(object sender, EventArgs e)
        {
            Info info = new Info();
            info.Show();
        }
    }
}


