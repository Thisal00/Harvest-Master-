using QuestPDF.Fluent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Harvest_Master
{
    public partial class Harvest_Manager : Form
    {
        Harvest harvest = new Harvest();
        public Harvest_Manager()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            themeapply();
        }

        private void inputeditbutt_Click(object sender, EventArgs e)
        {
            try
            {
                Harvest_Data_Editor harvest_Data_Editor = new Harvest_Data_Editor();
                harvest_Data_Editor.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening data editor: " + ex.Message);
            }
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
                    year.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    season.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    totalharvest.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    acres.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    acreharvest.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    cost.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    income.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    profit.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    kgcost.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    kgprice.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    kgprofit.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    croptype.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    costprofit.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    this.BackColor = Properties.Settings.Default.SecondaryDark;
                    inputeditbutt.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                    searchbut.NormalImageTint = Properties.Settings.Default.TextColor1;
                    inputeditbutt.NormalForeColor = Properties.Settings.Default.TextColor2;
                    exportbut.NormalBackground = Properties.Settings.Default.TextColor1;
                    exportbut.NormalForeColor = Properties.Settings.Default.TextColor2;
                    inputeditbutt.NormalImageTint = Properties.Settings.Default.TextColor2;
                    inputeditbutt.NormalForeColor = Properties.Settings.Default.TextColor2;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error applying theme: " + ex.Message);
            }
        }

        private void comparebutt_Click(object sender, EventArgs e)
        {
            try
            {
                Compare compare = new Compare();
                compare.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening compare window: " + ex.Message);
            }
        }

        private void exitbut_Click(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error closing window: " + ex.Message);
            }
        }

        private void searchbut_Click(object sender, EventArgs e)
        {
            try
            {
                harvest.LoadData(int.Parse(fieldid.Content), year.Content, season.SelectedItem);

                acres.Content = harvest.Acres.ToString();
                this.totalharvest.Content = harvest.HarvestKg.ToString();
                acreharvest.Content = harvest.HarvestAcre.ToString();
                croptype.Content = harvest.CropType;
                cost.Content = harvest.TotalCost.ToString();
                income.Content = harvest.TotalIncome.ToString();
                profit.Content = harvest.TotalProfit.ToString();
                kgcost.Content = harvest.CostPerKg.ToString();
                kgprice.Content = harvest.PricePerKg.ToString();
                kgprofit.Content = harvest.ProfitPerKg.ToString();
                costprofit.Content = harvest.CostProfit.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input! Please check FieldID, Year, or Season values.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving harvest data: " + ex.Message);
            }
        }

        private void exportbut_Click(object sender, EventArgs e)
        {
            var report = new HarvestDataReport
            {
                BusinessName = Properties.Settings.Default.BusinessName,
                LogoPath = Properties.Settings.Default.Logo1Path,
                Logo2Path = Properties.Settings.Default.Logo2Path,

                FieldId = harvest.FieldId,
                Year = harvest.Year,
                Season = harvest.Season,
                CropType = harvest.CropType,
                Acres = harvest.Acres,
                HarvestKg = harvest.HarvestKg,
                HarvestAcre = harvest.HarvestAcre,
                TotalCost = harvest.TotalCost,
                TotalIncome = harvest.TotalIncome,
                TotalProfit = harvest.TotalProfit,
                CostPerKg = harvest.CostPerKg,
                PricePerKg = harvest.PricePerKg,
                ProfitPerKg = harvest.ProfitPerKg,
                CostProfit = harvest.CostProfit
            };

            string projectPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\"));
            string reportsPath = Path.Combine(projectPath, "Reports");

            if (!Directory.Exists(reportsPath))
                Directory.CreateDirectory(reportsPath);

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Save Report As";
                saveDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                saveDialog.FileName = $"HarvestDataReport_Field{harvest.FieldId}_{harvest.Year}_{harvest.Season}.pdf";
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

        private void clearbut_Click(object sender, EventArgs e)
        {
            try
            {
                ClearAllTextBoxes(this.Controls);
                season.SelectedItem = "";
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
    }

    public class Harvest
    {
        public int FieldId { get; set; }
        public string Year { get; set; }
        public string Season { get; set; }
        public string CropType { get; set; }
        public double Acres { get; set; }
        public double HarvestKg { get; set; }
        public double HarvestAcre { get; set; }
        public double TotalCost { get; set; }
        public double TotalIncome { get; set; }
        public double TotalProfit { get; set; }
        public double CostPerKg { get; set; }
        public double PricePerKg { get; set; }
        public double ProfitPerKg { get; set; }
        public double CostProfit { get; set; }

        public void LoadData(int id, string year, string season)
        {
            try
            {
                string query = @"SELECT FieldID, Year, Season, CropType, Acres, HarvestKg, HarvestAcre, TotalCost, TotalIncome, TotalProfit, CostPerKg, PricePerKg, ProfitPerKg, CostProfit 
                                 FROM Harvest 
                                 WHERE FieldID = @FieldID AND Year = @Year AND Season = @Season";

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", id);
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@Season", season);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            this.FieldId = reader.GetInt32(reader.GetOrdinal("FieldID"));
                            this.Year = reader["Year"].ToString();
                            this.Season = reader["Season"].ToString();
                            this.CropType = reader["CropType"].ToString();
                            this.Acres = reader.GetDouble(reader.GetOrdinal("Acres"));
                            this.HarvestKg = reader.GetDouble(reader.GetOrdinal("HarvestKg"));
                            this.HarvestAcre = reader.GetDouble(reader.GetOrdinal("HarvestAcre"));
                            this.TotalCost = reader.GetDouble(reader.GetOrdinal("TotalCost"));
                            this.TotalIncome = reader.GetDouble(reader.GetOrdinal("TotalIncome"));
                            this.TotalProfit = reader.GetDouble(reader.GetOrdinal("TotalProfit"));
                            this.CostPerKg = reader.GetDouble(reader.GetOrdinal("CostPerKg"));
                            this.PricePerKg = reader.GetDouble(reader.GetOrdinal("PricePerKg"));
                            this.ProfitPerKg = reader.GetDouble(reader.GetOrdinal("ProfitPerKg"));
                            this.CostProfit = reader.GetDouble(reader.GetOrdinal("CostProfit"));
                        }
                        else
                        {
                            MessageBox.Show("No record found for this FieldID, Year, and Season!");
                        }
                    }
                    conn.Close();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error while loading harvest data: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error while loading harvest data: " + ex.Message);
            }
        }
    }
}
