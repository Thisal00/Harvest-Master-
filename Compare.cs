using CuoreUI.Controls;
using Harvest_Master;
using QuestPDF.Fluent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Compare : Form
    {
        string fid;
        public Compare()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            try
            {
                themeapply();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error applying theme: " + ex.Message,
                                "Theme Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void themeapply()
        {
            logo.Image = Image.FromFile(Properties.Settings.Default.Logo1Path);
            if (Properties.Settings.Default.ThemeSelect == 1)
            {
                panel8.BackColor = Properties.Settings.Default.PrimaryDark;
                id1.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                id2.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                id3.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                year1.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                year2.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                year3.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                season1.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                season2.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                season3.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                searchbut1.NormalImageTint = Properties.Settings.Default.Tint1;
                searchbut2.NormalImageTint = Properties.Settings.Default.Tint1;
                searchbut3.NormalImageTint = Properties.Settings.Default.Tint1;
                this.BackColor = Properties.Settings.Default.SecondaryDark;
                exportbut.NormalBackground = Properties.Settings.Default.TextColor1;
                exportbut.NormalForeColor = Properties.Settings.Default.TextColor2;
            }
        }

        private void searchbut1_Click(object sender, EventArgs e)
        {
            try
            {
                Harvest harvest1 = new Harvest();
                harvest1.LoadData(int.Parse(id1.Content), year1.Content, season1.SelectedItem?.ToString() ?? "");
                LoadControls(harvest1, 1);
                LoadName(int.Parse(id1.Content));
                name1.Text = fid;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data for search 1: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadControls(Harvest harvest, int x)
        {
            try
            {
                (Controls.Find($"acres{x}", true).FirstOrDefault() as CuoreUI.Controls.cuiTextBox).Content = harvest.Acres.ToString();
                (Controls.Find($"harvest{x}", true).FirstOrDefault() as CuoreUI.Controls.cuiTextBox).Content = harvest.HarvestKg.ToString();
                (Controls.Find($"acreharvest{x}", true).FirstOrDefault() as CuoreUI.Controls.cuiTextBox).Content = harvest.HarvestAcre.ToString();
                (Controls.Find($"type{x}", true).FirstOrDefault() as CuoreUI.Controls.cuiTextBox).Content = harvest.CropType;
                (Controls.Find($"cost{x}", true).FirstOrDefault() as CuoreUI.Controls.cuiTextBox).Content = harvest.TotalCost.ToString();
                (Controls.Find($"income{x}", true).FirstOrDefault() as CuoreUI.Controls.cuiTextBox).Content = harvest.TotalIncome.ToString();
                (Controls.Find($"profit{x}", true).FirstOrDefault() as CuoreUI.Controls.cuiTextBox).Content = harvest.TotalProfit.ToString();
                (Controls.Find($"kgcost{x}", true).FirstOrDefault() as CuoreUI.Controls.cuiTextBox).Content = harvest.CostPerKg.ToString();
                (Controls.Find($"kgprice{x}", true).FirstOrDefault() as CuoreUI.Controls.cuiTextBox).Content = harvest.PricePerKg.ToString();
                (Controls.Find($"kgprofit{x}", true).FirstOrDefault() as CuoreUI.Controls.cuiTextBox).Content = harvest.ProfitPerKg.ToString();
                (Controls.Find($"costprofit{x}", true).FirstOrDefault() as CuoreUI.Controls.cuiTextBox).Content = harvest.CostProfit.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading controls: " + ex.Message,
                                "UI Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void searchbut2_Click(object sender, EventArgs e)
        {
            try
            {
                Harvest harvest2 = new Harvest();
                harvest2.LoadData(int.Parse(id2.Content), year2.Content, season2.SelectedItem?.ToString() ?? "");
                LoadControls(harvest2, 2);
                LoadName(int.Parse(id2.Content));
                name2.Text = fid;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data for search 2: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void searchbut3_Click(object sender, EventArgs e)
        {
            try
            {
                Harvest harvest3 = new Harvest();
                harvest3.LoadData(int.Parse(id3.Content), year3.Content, season3.SelectedItem?.ToString() ?? "");
                LoadControls(harvest3, 3);
                LoadName(int.Parse(id3.Content));
                name3.Text = fid;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data for search 3: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Error closing form: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearbut_Click(object sender, EventArgs e)
        {
            try
            {
                season1.SelectedItem = "";
                season2.SelectedItem = "";
                season3.SelectedItem = "";
                ClearAllTextBoxes(this.Controls);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing data: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void exportbut_Click(object sender, EventArgs e)
        {
            try
            {
                var report = new HarvestComparisonDocument
                {
                    BusinessName = Properties.Settings.Default.BusinessName,
                    LogoPath = Properties.Settings.Default.Logo1Path,
                    Logo2Path = Properties.Settings.Default.Logo2Path,

                    FieldID = new[] { id1.Content, id2.Content, id3.Content },
                    Year = new[] { year1.Content, year2.Content, year3.Content },
                    Season = new[] { season1.SelectedItem, season2.SelectedItem, season3.SelectedItem },
                    Name = new[] { name1.Text, name2.Text, name3.Text },
                    Acres = new[] { acres1.Content, acres2.Content, acres3.Content },
                    CropType = new[] { type1.Content, type2.Content, type3.Content },
                    HarvestKg = new[] { harvest1.Content, harvest2.Content, harvest3.Content },
                    HarvestPerAcre = new[] { acreharvest1.Content, acreharvest2.Content, acreharvest3.Content },
                    TotalCost = new[] { cost1.Content, cost2.Content, cost3.Content },
                    TotalIncome = new[] { income1.Content, income2.Content, income3.Content },
                    TotalProfit = new[] { profit1.Content, profit2.Content, profit3.Content },
                    CostPerKg = new[] { kgcost1.Content, kgcost2.Content, kgcost3.Content },
                    PricePerKg = new[] { kgprice1.Content, kgprice2.Content, kgprice3.Content },
                    ProfitPerKg = new[] { kgprofit1.Content, kgprofit2.Content, kgprofit3.Content },
                    ProfitForCost = new[] { costprofit1.Content, costprofit2.Content, costprofit3.Content }
                };

                string projectPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\"));
                string reportsPath = Path.Combine(projectPath, "Reports");

                if (!Directory.Exists(reportsPath))
                    Directory.CreateDirectory(reportsPath);

                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Title = "Save Report As";
                    saveDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                    saveDialog.FileName = $"CompareHarvestReport_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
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
            catch (Exception ex)
            {
                MessageBox.Show("Error occured : " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadName(int fieldid)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT Name FROM Fields WHERE ID = @ID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", fieldid);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                fid = reader["Name"].ToString();
                            }
                        }
                    }
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading field name: " + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
