using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Field_Manager : Form
    {
        double lat;
        double lon;

        public Field_Manager()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            logo.Image = Image.FromFile(Properties.Settings.Default.Logo1Path);
            if (Properties.Settings.Default.ThemeSelect == 1)
            {
                panel1.BackColor = Properties.Settings.Default.PrimaryDark;
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is Label lbl) lbl.ForeColor = Properties.Settings.Default.TextColor1;
                }
                fieldid.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                provincetxt.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                districttxt.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                assignedname.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                address.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                acres.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                ownership.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                soiltype.BackColor = Properties.Settings.Default.ItemColorDark;
                dateregistered.NormalBackground = Properties.Settings.Default.ItemColorDark;
                notes.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                mapbutton.NormalBackground = Properties.Settings.Default.ItemColorDark;
                this.BackColor = Properties.Settings.Default.SecondaryDark;
                buttadd.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                buttmanage.NormalBackground = Properties.Settings.Default.Button1DarkNormal;
                searchbut.NormalImageTint = Properties.Settings.Default.TextColor1;
                buttadd.NormalForeColor = Properties.Settings.Default.TextColor2;
                buttmanage.NormalForeColor = Properties.Settings.Default.TextColor2;
                buttadd.NormalImageTint = Properties.Settings.Default.TextColor2;
                buttmanage.NormalImageTint = Properties.Settings.Default.TextColor2;
                dateregistered.Theme = CuoreUI.Controls.Forms.DatePicker.Themes.Dark;
            }
        }

        public void SetLocationData(string setDistrict, string setProvince, string setAddress, double latitude, double longitude)
        {
            districttxt.Content = setDistrict;
            provincetxt.Content = setProvince;
            address.Content = setAddress;
            this.lat = latitude;
            this.lon = longitude;
        }

        private void mapbutton_Click(object sender, EventArgs e)
        {
            Map map = new Map();
            map.Show();
        }

        private void AddFieldLoad()
        {
            ResetAll();
            buttadd.Hide();
            searchbut.Hide();
            buttmanage.Show();
            regbut.Show();
            delbut.Hide();
            updbut.Hide();
            fieldid.Enabled = false;
        }

        private void ManageFieldLoad()
        {
            ResetAll();
            buttmanage.Hide();
            regbut.Hide();
            buttadd.Show();
            updbut.Show();
            searchbut.Show();
            delbut.Show();
            fieldid.Content = "";
            fieldid.Enabled = true;
        }

        private void ResetAll()
        {
            foreach (Control control in this.Controls)
            {
                if (control is CuoreUI.Controls.cuiTextBox textBox) textBox.Content = "";
            }
            ownership.SelectedItem = "Owned";
            soiltype.SelectedItem = "";
            dateregistered.Content = DateTime.Today;
            this.lat = 0;
            this.lon = 0;
        }

        private void LoadSoilTypes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT SoilType FROM SoilTypes ORDER BY SoilType";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        soiltype.Items.Clear();
                        while (reader.Read())
                            soiltype.Items.Add(reader["SoilType"].ToString());
                    }
                    conn.Close();
                }
                if (soiltype.Items.Count > 0) soiltype.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading soil types: " + ex.Message);
            }
        }

        private Field LoadFieldData()
        {
            if (string.IsNullOrWhiteSpace(fieldid.Content) ||
                string.IsNullOrWhiteSpace(provincetxt.Content) ||
                string.IsNullOrWhiteSpace(districttxt.Content) ||
                string.IsNullOrWhiteSpace(assignedname.Content) ||
                string.IsNullOrWhiteSpace(address.Content) ||
                string.IsNullOrWhiteSpace(acres.Content) ||
                ownership.SelectedItem == null ||
                soiltype.SelectedItem == null ||
                string.IsNullOrWhiteSpace(notes.Content))
            {
                MessageBox.Show("All fields must be filled.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            if (!double.TryParse(acres.Content, out double acresValue))
            {
                MessageBox.Show("Acres must be a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return new Field
            {
                ID = fieldid.Content.Trim(),
                Province = provincetxt.Content.Trim(),
                District = districttxt.Content.Trim(),
                Name = assignedname.Content.Trim(),
                Address = address.Content.Trim(),
                Acres = acresValue,
                ownership = ownership.SelectedItem.ToString(),
                soiltype = soiltype.SelectedItem.ToString(),
                RegisteredDate = dateregistered.Content,
                notes = notes.Content.Trim(),
                latitude = this.lat,
                longitude = this.lon,
                currentlyused = false
            };
        }

        private void SaveData()
        {
            Field field = LoadFieldData();
            if (field == null) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Fields 
                        (ID, Province, District, Name, Address, Acres, Ownership, SoilType, RegisteredDate, Notes, Latitude, Longitude, CurrentlyUsed) 
                        VALUES 
                        (@ID, @Province, @District, @Name, @Address, @Acres, @Ownership, @SoilType, @RegisteredDate, @Notes, @Latitude, @Longitude, @CurrentlyUsed)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", field.ID);
                        cmd.Parameters.AddWithValue("@Province", field.Province);
                        cmd.Parameters.AddWithValue("@District", field.District);
                        cmd.Parameters.AddWithValue("@Name", field.Name);
                        cmd.Parameters.AddWithValue("@Address", field.Address);
                        cmd.Parameters.AddWithValue("@Acres", field.Acres);
                        cmd.Parameters.AddWithValue("@Ownership", field.ownership);
                        cmd.Parameters.AddWithValue("@SoilType", field.soiltype);
                        cmd.Parameters.AddWithValue("@RegisteredDate", field.RegisteredDate);
                        cmd.Parameters.AddWithValue("@Notes", field.notes);
                        cmd.Parameters.AddWithValue("@Latitude", field.latitude);
                        cmd.Parameters.AddWithValue("@Longitude", field.longitude);
                        cmd.Parameters.AddWithValue("@CurrentlyUsed", field.currentlyused);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetAll();
                        NextFieldID();
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving field: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateData()
        {
            Field field = LoadFieldData();
            if (field == null) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Fields SET 
                        Province=@Province, District=@District, Name=@Name, Address=@Address,
                        Acres=@Acres, Ownership=@Ownership, SoilType=@SoilType, RegisteredDate=@RegisteredDate,
                        Notes=@Notes, Latitude=@Latitude, Longitude=@Longitude, CurrentlyUsed=@CurrentlyUsed
                        WHERE ID=@ID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", field.ID);
                        cmd.Parameters.AddWithValue("@Province", field.Province);
                        cmd.Parameters.AddWithValue("@District", field.District);
                        cmd.Parameters.AddWithValue("@Name", field.Name);
                        cmd.Parameters.AddWithValue("@Address", field.Address);
                        cmd.Parameters.AddWithValue("@Acres", field.Acres);
                        cmd.Parameters.AddWithValue("@Ownership", field.ownership);
                        cmd.Parameters.AddWithValue("@SoilType", field.soiltype);
                        cmd.Parameters.AddWithValue("@RegisteredDate", field.RegisteredDate);
                        cmd.Parameters.AddWithValue("@Notes", field.notes);
                        cmd.Parameters.AddWithValue("@Latitude", field.latitude);
                        cmd.Parameters.AddWithValue("@Longitude", field.longitude);
                        cmd.Parameters.AddWithValue("@CurrentlyUsed", field.currentlyused);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            MessageBox.Show("Field updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("No field found with that ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating field: " + ex.Message);
            }
        }

        private void DeleteData()
        {
            string id = fieldid.Content;
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Please enter a valid Field ID to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Fields WHERE ID=@ID";
                    string query2 = "DELETE FROM CropCycles WHERE FieldID=@ID";
                    using (SqlCommand cmd2 = new SqlCommand(query2, conn))
                    {
                        cmd2.Parameters.AddWithValue("@ID", id);
                        int rowsAffected = cmd2.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            MessageBox.Show("Crop Cycles data related to the Field deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            MessageBox.Show("Field deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("No field found with that ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    conn.Close();
                    ResetAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting field: " + ex.Message);
            }
        }

        private void SelectData()
        {
            string id = fieldid.Content;
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Please enter a valid Field ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Fields WHERE ID=@ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                provincetxt.Content = reader["Province"].ToString();
                                districttxt.Content = reader["District"].ToString();
                                assignedname.Content = reader["Name"].ToString();
                                address.Content = reader["Address"].ToString();
                                acres.Content = reader["Acres"].ToString();
                                ownership.SelectedItem = reader["Ownership"].ToString();
                                soiltype.SelectedItem = reader["SoilType"].ToString();
                                dateregistered.Content = Convert.ToDateTime(reader["RegisteredDate"]);
                                notes.Content = reader["Notes"].ToString();
                                lat = Convert.ToDouble(reader["Latitude"]);
                                lon = Convert.ToDouble(reader["Longitude"]);
                            }
                            else
                            {
                                MessageBox.Show("No field found with that ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting field: " + ex.Message);
            }
        }

        private void NextFieldID()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT TOP 1 ID FROM Fields ORDER BY ID DESC";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        int nextId = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) + 1 : 1;
                        fieldid.Content = nextId.ToString();
                    }
                    conn.Close();   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching next Field ID: " + ex.Message);
            }
        }

        private void buttadd_Click(object sender, EventArgs e) => AddFieldLoad();
        private void buttmanage_Click(object sender, EventArgs e) => ManageFieldLoad();
        private void regbut_Click(object sender, EventArgs e) => SaveData();
        private void updbut_Click(object sender, EventArgs e) => UpdateData();
        private void delbut_Click(object sender, EventArgs e) => DeleteData();
        private void searchbut_Click(object sender, EventArgs e) => SelectData();
        private void clearbut_Click(object sender, EventArgs e) { ResetAll(); NextFieldID(); }
        private void exitbut_Click(object sender, EventArgs e) => this.Hide();

        private void Field_Manager_Load(object sender, EventArgs e)
        {
            AddFieldLoad();
            NextFieldID();
            LoadSoilTypes();
        }
    }

    public class Field
    {
        public string ID;
        public string Name;
        public string Address;
        public string Province;
        public string District;
        public double Acres;
        public DateTime RegisteredDate;
        public string soiltype;
        public string ownership;
        public string notes;
        public double latitude;
        public double longitude;
        public bool currentlyused;
    }
}
