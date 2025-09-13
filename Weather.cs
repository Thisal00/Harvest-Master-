using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Weather : Form
    {
        double latitude;
        double longitude;

        public Weather()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            themeapply();
        }

        private async Task Weather_Update(int i, double lati, double longi)
        {
            try
            {
                using (var http = new HttpClient())
                {
                    string url = $"https://api.open-meteo.com/v1/forecast?latitude={lati}&longitude={longi}&daily=temperature_2m_max,temperature_2m_min,weather_code,sunrise,sunset,uv_index_max,uv_index_clear_sky_max,rain_sum,showers_sum,wind_speed_10m_max,wind_gusts_10m_max&timezone=Asia/Colombo";
                    var json = await http.GetStringAsync(url);

                    var document = JsonDocument.Parse(json);
                    var daily = document.RootElement.GetProperty("daily");

                    var dates = daily.GetProperty("time").EnumerateArray().ToArray();
                    var maxTemps = daily.GetProperty("temperature_2m_max").EnumerateArray().ToArray();
                    var minTemps = daily.GetProperty("temperature_2m_min").EnumerateArray().ToArray();
                    var weatherCodes = daily.GetProperty("weather_code").EnumerateArray().ToArray();
                    var uvmax = daily.GetProperty("uv_index_max").EnumerateArray().ToArray();
                    var uvclearskymax = daily.GetProperty("uv_index_clear_sky_max").EnumerateArray().ToArray();
                    var rain_sum = daily.GetProperty("rain_sum").EnumerateArray().ToArray();
                    var showers_sum = daily.GetProperty("showers_sum").EnumerateArray().ToArray();
                    var wind_speed_10m_max = daily.GetProperty("wind_speed_10m_max").EnumerateArray().ToArray();
                    var wind_gusts_10m_max = daily.GetProperty("wind_gusts_10m_max").EnumerateArray().ToArray();

                    string[] dateStrings = dates.Select(d => d.GetString()).Take(7).ToArray();

                    dateselect.Items.Clear();
                    dateselect.Items.AddRange(dateStrings);

                    if (i < 0 || i >= dateselect.Items.Count)
                        i = 0;

                    dateselect.SelectedIndex = i;

                    label9.Text = dates[i].ToString();
                    label8.Text = weatherCodes[i].ToString();
                    label0.Text = $"Max Temp : {maxTemps[i]}°C";
                    label1.Text = $"Min Temp : {minTemps[i]}°C";
                    label2.Text = $"UV Max : {uvmax[i]}";
                    label3.Text = $"Clear Sky UV : {uvclearskymax[i]}";
                    label4.Text = $"Rain : {rain_sum[i]} mm";
                    label5.Text = $"Showers : {showers_sum[i]} mm";
                    label6.Text = $"Wind : {wind_speed_10m_max[i]} km/h";
                    label7.Text = $"Gusts : {wind_gusts_10m_max[i]} km/h";

                    getcode(int.Parse(label8.Text));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching weather data: " + ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void getcode(int wcode)
        {
            try
            {
                Dictionary<int, string> wmo = new Dictionary<int, string>()
                {
                    {0, "No cloud development observed"},
                    {1, "Clouds dissolving"},
                    {2, "Sky unchanged"},
                    {3, "Clouds forming"},
                    {4, "Smoke in atmosphere"},
                    {5, "Haze"},
                    {6, "Widespread dust"},
                    {7, "Dust or sand raised by wind"},
                    {8, "Dust or sand whirl"},
                    {9, "Duststorm or sandstorm near"},
                    {10, "Mist"},
                    {11, "Patches of shallow fog"},
                    {12, "Continuous shallow fog"},
                    {13, "Distant lightning"},
                    {14, "Precipitation in sight not reaching ground"},
                    {15, "Distant precipitation reaching ground"},
                    {16, "Nearby precipitation"},
                    {17, "Thunderstorm without precipitation"},
                    {18, "Squalls observed"},
                    {19, "Funnel cloud"},
                    {20, "Recent drizzle or snow grains"},
                    {21, "Recent rain"},
                    {22, "Recent snow"},
                    {23, "Recent rain and snow"},
                    {24, "Recent freezing drizzle or rain"},
                    {25, "Recent rain showers"},
                    {26, "Recent snow or mixed showers"},
                    {27, "Recent hail showers"},
                    {28, "Recent fog"},
                    {29, "Recent thunderstorm"},
                    {30, "Decreasing slight duststorm"},
                    {31, "Steady slight duststorm"},
                    {32, "Increasing slight duststorm"},
                    {33, "Decreasing severe duststorm"},
                    {34, "Steady severe duststorm"},
                    {35, "Increasing severe duststorm"},
                    {36, "Low drifting snow"},
                    {37, "Heavy drifting snow"},
                    {38, "High blowing snow"},
                    {39, "Heavy blowing snow"},
                    {40, "Fog at a distance"},
                    {41, "Fog in patches"},
                    {42, "Thinning fog, sky visible"},
                    {43, "Thinning fog, sky obscured"},
                    {44, "No change fog, sky visible"},
                    {45, "No change fog, sky obscured"},
                    {46, "Thickening fog, sky visible"},
                    {47, "Thickening fog, sky obscured"},
                    {48, "Fog depositing rime, sky visible"},
                    {49, "Fog depositing rime, sky obscured"},
                    {50, "Slight intermittent drizzle"},
                    {51, "Slight continuous drizzle"},
                    {52, "Moderate intermittent drizzle"},
                    {53, "Moderate continuous drizzle"},
                    {54, "Heavy intermittent drizzle"},
                    {55, "Heavy continuous drizzle"},
                    {56, "Slight freezing drizzle"},
                    {57, "Heavy freezing drizzle"},
                    {58, "Slight drizzle and rain"},
                    {59, "Heavy drizzle and rain"},
                    {60, "Slight intermittent rain"},
                    {61, "Slight continuous rain"},
                    {62, "Moderate intermittent rain"},
                    {63, "Moderate continuous rain"},
                    {64, "Heavy intermittent rain"},
                    {65, "Heavy continuous rain"},
                    {66, "Slight freezing rain"},
                    {67, "Heavy freezing rain"},
                    {68, "Slight rain and snow"},
                    {69, "Heavy rain and snow"},
                    {70, "Slight intermittent snow"},
                    {71, "Slight continuous snow"},
                    {72, "Moderate intermittent snow"},
                    {73, "Moderate continuous snow"},
                    {74, "Heavy intermittent snow"},
                    {75, "Heavy continuous snow"},
                    {76, "Diamond dust"},
                    {77, "Snow grains"},
                    {78, "Star-like snow crystals"},
                    {79, "Ice pellets"},
                    {80, "Slight rain showers"},
                    {81, "Moderate rain showers"},
                    {82, "Violent rain showers"},
                    {83, "Slight mixed showers"},
                    {84, "Heavy mixed showers"},
                    {85, "Slight snow showers"},
                    {86, "Heavy snow showers"},
                    {87, "Slight snow pellets or small hail"},
                    {88, "Heavy snow pellets or small hail"},
                    {89, "Slight hail showers"},
                    {90, "Heavy hail showers"},
                    {91, "Thunderstorm with slight rain"},
                    {92, "Thunderstorm with heavy rain"},
                    {93, "Thunderstorm with slight snow or hail"},
                    {94, "Thunderstorm with heavy snow or hail"},
                    {95, "Moderate thunderstorm with rain or snow"},
                    {96, "Moderate thunderstorm with hail"},
                    {97, "Heavy thunderstorm without hail"},
                    {98, "Thunderstorm with duststorm or sandstorm"},
                    {99, "Heavy thunderstorm with hail"}
                };

                wmo.TryGetValue(wcode, out string description);
                label10.Text = description;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error interpreting weather code: " + ex.Message);
            }
        }

        private void themeapply()
        {
            try
            {
                logo.Image = Image.FromFile(Properties.Settings.Default.Logo1Path);
                if (Properties.Settings.Default.ThemeSelect == 1)
                {
                    this.BackColor = Properties.Settings.Default.SecondaryDark;
                    panel8.BackColor = Properties.Settings.Default.PrimaryDark;
                    fieldselect.BackColor = Properties.Settings.Default.Button1DarkNormal;
                    dateselect.BackColor = Properties.Settings.Default.Button1DarkNormal;
                    fieldselect.ForeColor = Properties.Settings.Default.TextColor2;
                    dateselect.ForeColor = Properties.Settings.Default.TextColor2;
                }
            }
            catch { }
        }

        private async void fieldselect_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (fieldselect.SelectedItem is Place selectedPlace)
                {
                    latitude = selectedPlace.Latitude;
                    longitude = selectedPlace.Longitude;

                    if (dateselect.Items.Count > 0)
                    {
                        dateselect.SelectedIndex = 0;
                        await Weather_Update(0, latitude, longitude);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error changing field: " + ex.Message);
            }
        }

        private async void searchbutt_Click(object sender, EventArgs e)
        {
            try
            {
                int i = dateselect.SelectedIndex;
                await Weather_Update(i, latitude, longitude);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating weather: " + ex.Message);
            }
        }

        private async void Weather_Load(object sender, EventArgs e)
        {
            try
            {
                List<Place> places = new List<Place>();

                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT Name, Latitude, Longitude FROM Fields";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            places.Add(new Place
                            {
                                Name = reader["Name"].ToString(),
                                Latitude = Convert.ToDouble(reader["Latitude"]),
                                Longitude = Convert.ToDouble(reader["Longitude"])
                            });
                        }
                    }
                }

                if (places.Count > 0)
                {
                    fieldselect.DataSource = places;
                    fieldselect.SelectedItem = places[0].Name;
                    latitude = places[0].Latitude;
                    longitude = places[0].Longitude;
                    await Weather_Update(0, latitude, longitude);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading weather form: " + ex.Message);
            }
        }

        private void exitbut_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }

    public class Place
    {
        public string Name;
        public double Latitude;
        public double Longitude;
        public override string ToString()
        {
            return Name;
        }
    }
}
