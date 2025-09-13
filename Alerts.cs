using CuoreUI.Controls;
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
    public partial class Alerts : Form
    {
        List<string> stageMessages = new List<string>();
        int currentMessageIndex = 0;

        public Alerts()
        {
            try
            {
                InitializeComponent();
                FormHelper.DisableCloseAndMaximize(this);
                this.Icon = new Icon(Properties.Settings.Default.IconPath);
                themeapply();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing Alerts form.\n" + ex.Message,
                                "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void themeapply()
        {
            try
            {
                logo.Image = Image.FromFile(Properties.Settings.Default.Logo1Path);
                if (Properties.Settings.Default.ThemeSelect == 1)
                {
                    panel8.BackColor = Properties.Settings.Default.PrimaryDark;
                    this.BackColor = Properties.Settings.Default.SecondaryDark;
                    label2.ForeColor = Properties.Settings.Default.TextColor1;
                    label3.ForeColor = Properties.Settings.Default.TextColor1;
                    txtalert.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    txttitle.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    next.NormalImageTint = Properties.Settings.Default.Tint1;
                    previous.NormalImageTint = Properties.Settings.Default.Tint1;
                    txtalert.ForeColor = Properties.Settings.Default.TextColor1;
                    txttitle.ForeColor = Properties.Settings.Default.PrimaryColor;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error applying theme.\n" + ex.Message,
                                "Theme Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Alerts_Load(object sender, EventArgs e)
        {
            try
            {
                getcropstagealerts();
                if (stageMessages.Count > 0)
                    txtalert.Content = stageMessages[0];

                int alertCount = stageMessages.Count;
                txttitle.Content = "You have " + alertCount + " new alerts";
                UpdateAlertButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading alerts.\n" + ex.Message,
                                "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void getcropstagealerts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();

                    string query1 = @"SELECT FieldID, CropType, DaysSince 
                                      FROM CropCycles c 
                                      WHERE DaysSince = (SELECT MIN(DaysSince) FROM CropCycles WHERE FieldID = c.FieldID)";

                    using (SqlCommand cmd1 = new SqlCommand(query1, conn))
                    using (SqlDataReader reader = cmd1.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int fieldId = reader.GetInt32(0);
                            string cropType = reader.GetString(1);
                            int daysSince = reader.GetInt32(2);

                            int seedling = 0, growing = 0, flowering = 0, grainFilling = 0, harvesting = 0;

                            using (SqlCommand cmd2 = new SqlCommand(
                                "SELECT Seedling, Growing, Flowering, GrainFilling, Harvesting FROM CropStages WHERE CropType = @CropType", conn))
                            {
                                cmd2.Parameters.AddWithValue("@CropType", cropType);

                                using (SqlDataReader r2 = cmd2.ExecuteReader())
                                {
                                    if (r2.Read())
                                    {
                                        seedling = r2.GetInt32(0);
                                        growing = r2.GetInt32(1);
                                        flowering = r2.GetInt32(2);
                                        grainFilling = r2.GetInt32(3);
                                        harvesting = r2.GetInt32(4);
                                    }
                                    r2.Close();
                                }
                            }

                            string message = "";
                            int daysLeft = -1;

                            if (daysSince < seedling)
                                daysLeft = seedling - daysSince;
                            else if (daysSince < growing)
                                daysLeft = growing - daysSince;
                            else if (daysSince < flowering)
                                daysLeft = flowering - daysSince;
                            else if (daysSince < grainFilling)
                                daysLeft = grainFilling - daysSince;
                            else if (daysSince < harvesting)
                                daysLeft = harvesting - daysSince;

                            if (daysLeft > -1 && daysLeft <= 3)
                            {
                                if (daysSince < seedling) message = $"Field {fieldId} will reach Seedling in {daysLeft} days";
                                else if (daysSince < growing) message = $"Field {fieldId} will reach Growing in {daysLeft} days";
                                else if (daysSince < flowering) message = $"Field {fieldId} will reach Flowering in {daysLeft} days";
                                else if (daysSince < grainFilling) message = $"Field {fieldId} will reach Grain Filling in {daysLeft} days";
                                else if (daysSince < harvesting) message = $"Field {fieldId} will reach Harvesting in {daysLeft} days";

                                stageMessages.Add(message);
                            }
                        }
                        reader.Close();
                    }
                    conn.Close();
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database error while fetching alerts.\n" + sqlEx.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error while fetching alerts.\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateAlertButtons()
        {
            try
            {
                if (stageMessages.Count == 0)
                {
                    txtalert.Content = "";
                    previous.Enabled = false;
                    next.Enabled = false;
                    return;
                }

                txtalert.Content = stageMessages[currentMessageIndex];

                previous.Enabled = currentMessageIndex > 0;
                next.Enabled = currentMessageIndex < stageMessages.Count - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating alert navigation.\n" + ex.Message,
                                "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void previous_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentMessageIndex > 0)
                {
                    currentMessageIndex--;
                    UpdateAlertButtons();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error moving to previous alert.\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void next_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentMessageIndex < stageMessages.Count - 1)
                {
                    currentMessageIndex++;
                    UpdateAlertButtons();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error moving to next alert.\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Error while closing Alerts window.\n" + ex.Message,
                                "Close Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
