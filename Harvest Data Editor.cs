using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Harvest_Data_Editor : Form
    {
        Harvest harvest1;
        double acres;
        string croptype;
        double harvestkg;
        double totalcost;
        double pricekg;
        double harvestacre;
        double totalincome;
        double totalprofit;
        double costkg;
        double profitkg;
        double costprofit;

        public Harvest_Data_Editor()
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
                    year.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    season.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    harvest.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    cost.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    kgprice.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    this.BackColor = Properties.Settings.Default.SecondaryDark;
                    adddatabutt.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                    editdatabutt.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                    searchbut.NormalImageTint = Properties.Settings.Default.TextColor1;
                    adddatabutt.NormalForeColor = Properties.Settings.Default.TextColor2;
                    editdatabutt.NormalForeColor = Properties.Settings.Default.TextColor2;
                    adddatabutt.NormalImageTint = Properties.Settings.Default.TextColor2;
                    editdatabutt.NormalImageTint = Properties.Settings.Default.TextColor2;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error applying theme: " + ex.Message);
            }
        }

        private void searchbut_Click(object sender, EventArgs e)
        {
            try
            {
                harvest1 = new Harvest();
                harvest1.LoadData(int.Parse(fieldid.Content), year.Content, season.SelectedItem.ToString());
                harvest.Content = harvest1.HarvestKg.ToString();
                cost.Content = harvest1.TotalCost.ToString();
                kgprice.Content = harvest1.PricePerKg.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching data: " + ex.Message);
            }
        }

        private void deletebutt_Click(object sender, EventArgs e)
        {
            try
            {
                int fieldId1 = int.Parse(fieldid.Content);
                string year1 = year.Content;
                string season1 = season.SelectedItem.ToString();
                string query = "DELETE FROM Harvest WHERE FieldID = @FieldID AND Year = @Year AND Season = @Season";

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", fieldId1);
                    cmd.Parameters.AddWithValue("@Year", year1);
                    cmd.Parameters.AddWithValue("@Season", season1);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Data record deleted successfully!");
                    else
                        MessageBox.Show("No record found with that FieldID, Year, and Season.");
                    conn.Close();
                }

                string postquery = "UPDATE Fields SET CurrentlyUsed = 1 WHERE ID = @FieldID";

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(postquery, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", int.Parse(fieldid.Content));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ClearAllTextBoxes(this.Controls);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting data: " + ex.Message);
            }
        }

        private void exitbut_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void updbutt_Click(object sender, EventArgs e)
        {
            try
            {
                harvestkg = double.Parse(harvest.Content);
                totalcost = double.Parse(cost.Content);
                pricekg = double.Parse(kgprice.Content);
                harvestacre = harvestkg / harvest1.Acres;
                totalincome = pricekg * harvestkg;
                totalprofit = totalincome - totalcost;
                costkg = totalcost / harvestkg;
                profitkg = totalprofit / harvestkg;
                costprofit = (totalprofit / totalcost) * 100;

                string query = "UPDATE Harvest SET HarvestKg = @HarvestKg, HarvestAcre = @HarvestAcre, TotalCost   = @TotalCost, TotalIncome = @TotalIncome, TotalProfit = @TotalProfit, " +
                    "CostPerKg = @CostPerKg, PricePerKg  = @PricePerKg, ProfitPerKg = @ProfitPerKg, CostProfit  = @CostProfit WHERE FieldID = @FieldID AND Year = @Year AND Season = @Season";
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", int.Parse(fieldid.Content));
                    cmd.Parameters.AddWithValue("@Year", year.Content);
                    cmd.Parameters.AddWithValue("@Season", season.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@HarvestKg", harvestkg);
                    cmd.Parameters.AddWithValue("@HarvestAcre", harvestacre);
                    cmd.Parameters.AddWithValue("@TotalCost", totalcost);
                    cmd.Parameters.AddWithValue("@TotalIncome", totalincome);
                    cmd.Parameters.AddWithValue("@TotalProfit", totalprofit);
                    cmd.Parameters.AddWithValue("@CostPerKg", costkg);
                    cmd.Parameters.AddWithValue("@PricePerKg", pricekg);
                    cmd.Parameters.AddWithValue("@ProfitPerKg", profitkg);
                    cmd.Parameters.AddWithValue("@CostProfit", costprofit);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Data updated successfully!");
                    else
                        MessageBox.Show("No record found with that FieldID, Year, and Season.");
                    conn.Close();
                }
                ClearAllTextBoxes(this.Controls);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating data: " + ex.Message);
            }
        }

        private void adddatabutt_Click(object sender, EventArgs e)
        {
            adddataload();
        }

        private void adddataload()
        {
            try
            {
                ClearAllTextBoxes(this.Controls);
                searchbut.Hide();
                updbutt.Hide();
                deletebutt.Hide();
                adddatabutt.Hide();
                savebut.Show();
                clearbut.Show();
                editdatabutt.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error switching to add mode: " + ex.Message);
            }
        }
        private void editdataload()
        {
            try
            {
                ClearAllTextBoxes(this.Controls);
                searchbut.Show();
                updbutt.Show();
                deletebutt.Show();
                adddatabutt.Show();
                savebut.Hide();
                clearbut.Hide();
                editdatabutt.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error switching to edit mode: " + ex.Message);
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
            season.SelectedItem = "";
        }

        private void Harvest_Data_Editor_Load(object sender, EventArgs e)
        {
            adddataload();
        }

        private void editdatabutt_Click(object sender, EventArgs e)
        {
            editdataload();
        }

        private void savebut_Click(object sender, EventArgs e)
        {
            try
            {
                string prequery = "SELECT Acres, CropType FROM CropCycles WHERE FieldID = @FieldID AND Year = @Year AND Season = @Season";

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(prequery, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", int.Parse(fieldid.Content));
                    cmd.Parameters.AddWithValue("@Year", year.Content);
                    cmd.Parameters.AddWithValue("@Season", season.SelectedItem.ToString());

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            acres = reader.GetDouble(reader.GetOrdinal("Acres"));
                            croptype = reader["CropType"].ToString();
                        }
                    }
                    conn.Close();
                }

                harvestkg = double.Parse(harvest.Content);
                totalcost = double.Parse(cost.Content);
                pricekg = double.Parse(kgprice.Content);
                harvestacre = harvestkg / acres;
                totalincome = pricekg * harvestkg;
                totalprofit = totalincome - totalcost;
                costkg = totalcost / harvestkg;
                profitkg = totalprofit / harvestkg;
                costprofit = (totalprofit / totalcost) * 100;

                string query = "INSERT INTO Harvest (FieldID, Year, Season, CropType, Acres, HarvestKg, HarvestAcre, TotalCost, TotalIncome, TotalProfit, CostPerKg, PricePerKg, ProfitPerKg, CostProfit) " +
                   "VALUES (@FieldID, @Year, @Season, @CropType, @Acres, @HarvestKg, @HarvestAcre, @TotalCost, @TotalIncome, @TotalProfit, @CostPerKg, @PricePerKg, @ProfitPerKg, @CostProfit)";

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", int.Parse(fieldid.Content));
                    cmd.Parameters.AddWithValue("@Year", year.Content);
                    cmd.Parameters.AddWithValue("@Season", season.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@CropType", croptype);
                    cmd.Parameters.AddWithValue("@Acres", acres);
                    cmd.Parameters.AddWithValue("@HarvestKg", harvestkg);
                    cmd.Parameters.AddWithValue("@HarvestAcre", harvestacre);
                    cmd.Parameters.AddWithValue("@TotalCost", totalcost);
                    cmd.Parameters.AddWithValue("@TotalIncome", totalincome);
                    cmd.Parameters.AddWithValue("@TotalProfit", totalprofit);
                    cmd.Parameters.AddWithValue("@CostPerKg", costkg);
                    cmd.Parameters.AddWithValue("@PricePerKg", pricekg);
                    cmd.Parameters.AddWithValue("@ProfitPerKg", profitkg);
                    cmd.Parameters.AddWithValue("@CostProfit", costprofit);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Data inserted successfully!");
                    else
                        MessageBox.Show("Insert failed!");
                    conn.Close();
                }

                string postquery = "UPDATE Fields SET CurrentlyUsed = 0 WHERE ID = @FieldID";

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(postquery, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", int.Parse(fieldid.Content));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ClearAllTextBoxes(this.Controls);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data: " + ex.Message);
            }
        }

        private void clearbut_Click(object sender, EventArgs e)
        {
            try
            {
                ClearAllTextBoxes(this.Controls);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing fields: " + ex.Message);
            }
        }
    }
}
