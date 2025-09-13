using CuoreUI.Controls;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Crop_Cycle_Manager : Form
    {
        CropCycle cycle = new CropCycle();
        string cropstage;
        public Crop_Cycle_Manager()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            themeapply();
        }

        public void LoadData()
        {
            cycle.FieldID = int.Parse(fieldid.Content);
            cycle.Year = year.Content;
            cycle.Season = season.SelectedItem.ToString();
            cycle.Acres = double.Parse(acres.Content);
            cycle.CropType = croptype.SelectedItem.ToString();
            cycle.DatePlanted = dateplanted.Content;
        }

        private void themeapply()
        {
            logo.Image = System.Drawing.Image.FromFile(Properties.Settings.Default.Logo1Path);
            if (Properties.Settings.Default.ThemeSelect == 1)
            {
                panel8.BackColor = Properties.Settings.Default.PrimaryDark;
                this.BackColor = Properties.Settings.Default.SecondaryDark;
                fieldid.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                year.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                season.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                acres.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                croptype.BackColor = Properties.Settings.Default.ItemColorDark;
                dateplanted.Theme = CuoreUI.Controls.Forms.DatePicker.Themes.Dark;
                dayssince.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                stage.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                searchbut.NormalImageTint = Properties.Settings.Default.Tint1;
                dateplanted.NormalBackground = Properties.Settings.Default.ItemColorDark;
                exportbut.NormalBackground = System.Drawing.Color.White;
                exportbut.NormalForeColor = System.Drawing.Color.Black;
                editbutt.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                addnewbutt.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                addnewbutt.NormalImageTint = Properties.Settings.Default.TextColor2;
                addnewbutt.NormalForeColor = Properties.Settings.Default.TextColor2;
                editbutt.NormalImageTint = Properties.Settings.Default.TextColor2;
                editbutt.NormalForeColor = Properties.Settings.Default.TextColor2;
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is Label lbl)
                    {
                        lbl.ForeColor = Properties.Settings.Default.TextColor1;
                    }
                }
            }
        }

        private void addbutt_Click(object sender, EventArgs e)
        {
            try
            {
                LoadData();
                string query = "INSERT INTO CropCycles (FieldID, Year, Season, Acres, CropType, DatePlanted) " +
                               "VALUES (@FieldID, @Year, @Season, @Acres, @CropType, @DatePlanted)";

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", cycle.FieldID);
                    cmd.Parameters.AddWithValue("@Year", cycle.Year);
                    cmd.Parameters.AddWithValue("@Season", cycle.Season);
                    cmd.Parameters.AddWithValue("@Acres", cycle.Acres);
                    cmd.Parameters.AddWithValue("@CropType", cycle.CropType);
                    cmd.Parameters.AddWithValue("@DatePlanted", cycle.DatePlanted);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Crop cycle inserted successfully!");
                    else
                        MessageBox.Show("Insert failed!");
                    conn.Close();
                }

                string postquery = "UPDATE Fields SET CurrentlyUsed = 1 WHERE ID = @FieldID";
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(postquery, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", cycle.FieldID);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ClearAllTextBoxes(this.Controls);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Invalid input format!\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error!\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error!\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void delbut_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "DELETE FROM CropCycles WHERE FieldID = @FieldID AND Year = @Year AND Season = @Season";

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", cycle.FieldID);
                    cmd.Parameters.AddWithValue("@Year", cycle.Year);
                    cmd.Parameters.AddWithValue("@Season", cycle.Season);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Crop cycle deleted successfully!");
                    else
                        MessageBox.Show("No record found!");
                    conn.Close();
                }

                string postquery = "UPDATE Fields SET CurrentlyUsed = 0 WHERE ID = @FieldID";
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(postquery, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", cycle.FieldID);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ClearAllTextBoxes(this.Controls);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error!\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error!\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updbut_Click(object sender, EventArgs e)
        {
            try
            {
                LoadData();
                string query = @"UPDATE CropCycles 
                                 SET Acres = @Acres, CropType = @CropType, DatePlanted = @DatePlanted 
                                 WHERE FieldID = @FieldID AND Year = @Year AND Season = @Season";

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", cycle.FieldID);
                    cmd.Parameters.AddWithValue("@Year", cycle.Year);
                    cmd.Parameters.AddWithValue("@Season", cycle.Season);
                    cmd.Parameters.AddWithValue("@Acres", cycle.Acres);
                    cmd.Parameters.AddWithValue("@CropType", cycle.CropType);
                    cmd.Parameters.AddWithValue("@DatePlanted", cycle.DatePlanted);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Crop cycle updated successfully!");
                    else
                        MessageBox.Show("No matching crop cycle found.");
                    conn.Close();
                }

                ClearAllTextBoxes(this.Controls);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error!\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error!\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void adddataload()
        {
            ClearAllTextBoxes(this.Controls);
            searchbut.Hide();
            updbut.Hide();
            delbut.Hide();
            addnewbutt.Hide();
            addbutt.Show();
            clearbut.Show();
            editbutt.Show();
            exportbut.Hide();
            dayssince.Hide();
            stage.Hide();
            label15.Hide();
            label13.Hide();
        }

        private void editdataload()
        {
            ClearAllTextBoxes(this.Controls);
            searchbut.Show();
            updbut.Show();
            delbut.Show();
            addnewbutt.Show();
            addbutt.Hide();
            clearbut.Hide();
            editbutt.Hide();
            exportbut.Show();
            dayssince.Show();
            stage.Show();
            label15.Show();
            label13.Show();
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
            croptype.SelectedItem = "";
            dateplanted.Content = DateTime.Today;
        }

        private void clearbut_Click(object sender, EventArgs e)
        {
            ClearAllTextBoxes(this.Controls);
        }

        private void exitbut_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void addnewbutt_Click(object sender, EventArgs e)
        {
            adddataload();
        }

        private void editbutt_Click(object sender, EventArgs e)
        {
            editdataload();
        }

        private void Crop_Cycle_Manager_Load(object sender, EventArgs e)
        {
            adddataload();
            LoadCropTypes();
        }

        private void LoadCropTypes()
        {
            string query = "SELECT CropType FROM CropStages ORDER BY CropType";

            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        croptype.Items.Clear();
                        while (reader.Read())
                        {
                            croptype.Items.Add(reader["CropType"].ToString());
                        }
                    }
                    conn.Close();
                }

                if (croptype.Items.Count > 0)
                    croptype.SelectedIndex = 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading crop types!\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void GetStage(int daysSince, string cropType)
        {
            string query = @"SELECT Seedling, Growing, Flowering, GrainFilling, Harvesting 
                             FROM CropStages WHERE CropType = @CropType";

            try
            {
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
            catch (SqlException ex)
            {
                MessageBox.Show("Error fetching crop stage!\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cropstage = "Error";
            }
        }

        private void searchbut_Click(object sender, EventArgs e)
        {
            try
            {
                int fieldid1 = int.Parse(fieldid.Content);
                string year1 = year.Content.ToString();
                string season1 = season.SelectedItem.ToString();

                string query = @"SELECT Acres, CropType, DatePlanted, DaysSince 
                                 FROM CropCycles 
                                 WHERE FieldID = @FieldID AND Year = @Year AND Season = @Season";

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FieldID", fieldid1);
                    cmd.Parameters.AddWithValue("@Year", year1);
                    cmd.Parameters.AddWithValue("@Season", season1);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            acres.Content = reader.GetDouble(reader.GetOrdinal("Acres")).ToString();
                            croptype.SelectedItem = reader["CropType"].ToString();
                            dateplanted.Content = reader.GetDateTime(reader.GetOrdinal("DatePlanted"));
                            dayssince.Content = reader.GetInt32(reader.GetOrdinal("DaysSince")).ToString();
                            GetStage(int.Parse(dayssince.Content), croptype.SelectedItem.ToString());
                            stage.Content = cropstage;
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("No record found for the given FieldID, Year, and Season.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    conn.Close();
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Invalid number format in one of the fields.\n\n" + ex.Message, "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error occurred.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exportbut_Click(object sender, EventArgs e)
        {
            var report = new CropReportDocument
            {
                BusinessName = Properties.Settings.Default.BusinessName,
                LogoPath = Properties.Settings.Default.Logo1Path,
                Logo2Path = Properties.Settings.Default.Logo2Path,
                FieldID = cycle.FieldID.ToString(),
                Year = cycle.Year,
                Season = cycle.Season,
                Acres = cycle.Acres.ToString(),
                CropType = cycle.CropType,
                DatePlanted = cycle.DatePlanted.ToString(),
                CurrentStage = cropstage
            };

            string projectPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\"));
            string reportsPath = Path.Combine(projectPath, "Reports");

            if (!Directory.Exists(reportsPath))
                Directory.CreateDirectory(reportsPath);

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Save Report As";
                saveDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                saveDialog.FileName = $"CropCycleReport_Field{cycle.FieldID}_{cycle.Year}_{cycle.Season}.pdf";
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

    public class CropCycle
    {
        public int FieldID { get; set; }
        public string Year { get; set; }
        public string Season { get; set; }
        public double Acres { get; set; }
        public string CropType { get; set; }
        public DateTime DatePlanted { get; set; }
    }
}
