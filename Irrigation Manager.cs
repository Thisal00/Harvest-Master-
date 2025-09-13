using QuestPDF.Fluent;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Irrigation_Manager : Form
    {
        int fieldID;
        string fieldName;
        string soilType;
        bool currentlyUsed;
        string cropType;
        double acresused;
        DateTime datePlanted;
        int daysSince;
        string cropstage;
        double latitude;
        double longitude;
        double avgTemps;
        double avgShowers;
        double baseWaterNeed;
        double soilMultiplier;
        double weatherAdj;
        double irrigationNeed;

        private static readonly HttpClient http = new HttpClient();

        public Irrigation_Manager()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            themeapply();
        }

        private void themeapply()
        {
            try
            {
                logo.Image = Image.FromFile(Properties.Settings.Default.Logo1Path);
                if (Properties.Settings.Default.ThemeSelect == 1)
                {
                    panel1.BackColor = Properties.Settings.Default.PrimaryDark;
                    foreach (Control ctrl in this.Controls)
                    {
                        if (ctrl is Label lbl)
                        {
                            lbl.ForeColor = Properties.Settings.Default.TextColor1;
                        }
                    }
                    fieldid.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    name.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    soiltype.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    avgrain.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    acres.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    dateplanted.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    stage.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    irrigation.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    croptype.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    this.BackColor = Properties.Settings.Default.SecondaryDark;
                    searchbut.NormalImageTint = Properties.Settings.Default.TextColor1;
                    exportbut.NormalBackground = Properties.Settings.Default.TextColor1;
                    exportbut.NormalForeColor = Properties.Settings.Default.TextColor2;
                    avgtemp.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Theme apply error: " + ex.Message);
            }
        }

        private void exitbut_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void clearbut_Click(object sender, EventArgs e)
        {
            try
            {
                ClearAllTextBoxes(this.Controls);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Clear error: " + ex.Message);
            }
        }

        private void ClearAllTextBoxes(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is CuoreUI.Controls.cuiTextBox textBox)
                {
                    textBox.Content = "";
                }
                if (control.HasChildren)
                {
                    ClearAllTextBoxes(control.Controls);
                }
            }
        }

        private async void searchbut_Click(object sender, EventArgs e)
        {
            try
            {
                fieldID = int.Parse(fieldid.Content);
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    await conn.OpenAsync();

                    string queryField = "SELECT Name, SoilType, CurrentlyUsed, Latitude, Longitude FROM Fields WHERE ID = @FieldID";
                    using (SqlCommand cmd = new SqlCommand(queryField, conn))
                    {
                        cmd.Parameters.AddWithValue("@FieldID", fieldID);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                fieldName = reader["Name"].ToString();
                                soilType = reader["SoilType"].ToString();
                                currentlyUsed = Convert.ToBoolean(reader["CurrentlyUsed"]);
                                latitude = Convert.ToDouble(reader["Latitude"]);
                                longitude = Convert.ToDouble(reader["Longitude"]);
                            }
                            else
                            {
                                MessageBox.Show("No field found with that FieldID.");
                                return;
                            }
                        }
                    }

                    if (!currentlyUsed)
                    {
                        MessageBox.Show("This field is not currently used.");
                        return;
                    }

                    string queryCycle = "SELECT TOP 1 CropType, Acres, DatePlanted, DaysSince FROM CropCycles WHERE FieldID = @FieldID ORDER BY DaysSince ASC";
                    using (SqlCommand cmd = new SqlCommand(queryCycle, conn))
                    {
                        cmd.Parameters.AddWithValue("@FieldID", int.Parse(fieldid.Content));

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                cropType = reader["CropType"].ToString();
                                acresused = Convert.ToDouble(reader["Acres"]);
                                datePlanted = Convert.ToDateTime(reader["DatePlanted"]);
                                daysSince = Convert.ToInt32(reader["DaysSince"]);

                                name.Content = fieldName;
                                soiltype.Content = soilType;
                                croptype.Content = cropType;
                                acres.Content = acresused.ToString("F2");
                                dateplanted.Content = datePlanted.ToShortDateString();

                                GetStage(daysSince, cropType);
                                stage.Content = cropstage;

                                await GetWeatherAverages(latitude, longitude);
                                calculateirrigation();

                                irrigation.Content = $"{Math.Round(irrigationNeed, 2)} Litres";
                            }
                            else
                            {
                                MessageBox.Show("No crop cycle found for this field.");
                            }
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }
        }

        public void GetStage(int daysSince, string cropType)
        {
            try
            {
                string query = @"SELECT Seedling, Growing, Flowering, GrainFilling, Harvesting 
                                 FROM CropStages WHERE CropType = @CropType";

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CropType", cropType);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int seedlingEnd = reader.GetInt32(reader.GetOrdinal("Seedling"));
                            int growingEnd = reader.GetInt32(reader.GetOrdinal("Growing"));
                            int floweringEnd = reader.GetInt32(reader.GetOrdinal("Flowering"));
                            int grainFillingEnd = reader.GetInt32(reader.GetOrdinal("GrainFilling"));
                            int harvestingEnd = reader.GetInt32(reader.GetOrdinal("Harvesting"));

                            if (daysSince <= seedlingEnd)
                                cropstage = "Seedling";
                            else if (daysSince <= growingEnd)
                                cropstage = "Growing";
                            else if (daysSince <= floweringEnd)
                                cropstage = "Flowering";
                            else if (daysSince <= grainFillingEnd)
                                cropstage = "Grain Filling";
                            else if (daysSince <= harvestingEnd)
                                cropstage = "Harvesting";
                            else
                                cropstage = "Harvested";
                        }
                        else
                        {
                            cropstage = "Unknown";
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                cropstage = "Error";
                MessageBox.Show("Stage calculation error: " + ex.Message);
            }
        }

        public async Task GetWeatherAverages(double lati, double longi)
        {
            try
            {
                string url = $"https://api.open-meteo.com/v1/forecast?latitude={lati}&longitude={longi}&daily=temperature_2m_max,temperature_2m_min,showers_sum&timezone=Asia/Colombo";
                var json = await http.GetStringAsync(url);

                var document = JsonDocument.Parse(json);
                var daily = document.RootElement.GetProperty("daily");

                var maxTemps = daily.GetProperty("temperature_2m_max").EnumerateArray().ToArray();
                var minTemps = daily.GetProperty("temperature_2m_min").EnumerateArray().ToArray();
                var showers = daily.GetProperty("showers_sum").EnumerateArray().ToArray();

                double tempSum = 0;
                double showerSum = 0;

                for (int i = 0; i < 7; i++)
                {
                    double max = maxTemps[i].GetDouble();
                    double min = minTemps[i].GetDouble();
                    double avg = (max + min) / 2.0;
                    tempSum += avg;

                    showerSum += showers[i].GetDouble();
                }

                avgTemps = tempSum / 7;
                avgShowers = showerSum / 7;

                avgrain.Content = $"{Math.Round(avgShowers, 2).ToString()} mm";
                avgtemp.Content = $"{Math.Round(avgTemps, 2).ToString()} °C";
            }
            catch (Exception ex)
            {
                avgTemps = 28; 
                avgShowers = 0;
                MessageBox.Show("Weather API error: " + ex.Message);
            }
        }

        private void calculateirrigation()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();

                    string query1 = "SELECT BaseWaterNeedPerAcre FROM WaterNeeds WHERE CropType = @CropType AND Stage = @Stage";
                    using (SqlCommand cmd1 = new SqlCommand(query1, conn))
                    {
                        cmd1.Parameters.AddWithValue("@CropType", cropType);
                        cmd1.Parameters.AddWithValue("@Stage", cropstage);

                        object result1 = cmd1.ExecuteScalar();
                        if (result1 != null && result1 != DBNull.Value)
                            baseWaterNeed = Convert.ToDouble(result1);
                        else
                            baseWaterNeed = 1200;
                    }

                    string query2 = "SELECT Multiplier FROM SoilTypes WHERE SoilType = @SoilType";
                    using (SqlCommand cmd2 = new SqlCommand(query2, conn))
                    {
                        cmd2.Parameters.AddWithValue("@SoilType", soilType);

                        object result2 = cmd2.ExecuteScalar();
                        if (result2 != null && result2 != DBNull.Value)
                            soilMultiplier = Convert.ToDouble(result2);
                        else
                            soilMultiplier = 1.0;
                    }
                    conn.Close();

                    if (avgShowers > 15)
                        weatherAdj = 0.0;
                    else if (avgShowers >= 5 && avgShowers <= 15)
                        weatherAdj = 0.5;
                    else
                        weatherAdj = 1.0;

                    if (avgTemps > 32)
                        weatherAdj *= 1.2;
                    else if (avgTemps < 25)
                        weatherAdj *= 0.8;

                    irrigationNeed = baseWaterNeed * soilMultiplier * weatherAdj * acresused;
                }
            }
            catch (Exception ex)
            {
                irrigationNeed = 0;
                MessageBox.Show("Irrigation calculation error: " + ex.Message);
            }
        }

        private void exportbut_Click(object sender, EventArgs e)
        {
            var report = new IrrigationReport
            {
                BusinessName = Properties.Settings.Default.BusinessName,
                LogoPath = Properties.Settings.Default.Logo1Path,
                Logo2Path = Properties.Settings.Default.Logo2Path,

                FieldId = fieldID,
                FieldName = fieldName,
                SoilType = soilType,
                CropType = cropType,
                AcresUsed = acresused,
                DatePlanted = datePlanted,
                CropStage = cropstage,
                AvgTemps = avgTemps,
                AvgShowers = avgShowers,
                IrrigationNeed = irrigationNeed
            };

            string projectPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\"));
            string reportsPath = Path.Combine(projectPath, "Reports");

            if (!Directory.Exists(reportsPath))
                Directory.CreateDirectory(reportsPath);

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Save Report As";
                saveDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                saveDialog.FileName = $"IrrigationReport_Field{fieldID}_{DateTime.Today:yyyyMMdd}.pdf";
                saveDialog.InitialDirectory = reportsPath;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveDialog.FileName;

                    try
                    {
                        report.GeneratePdf(filePath);

                        MessageBox.Show("PDF generated successfully:\n" + filePath,
                                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error generating PDF:\n" + ex.Message,
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }
    }
}
