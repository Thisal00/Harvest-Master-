using System;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Map : Form
    {
        double lat;
        double lng;
        private static readonly HttpClient http = new HttpClient();

        public Map()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            themeapply();
        }

        private async void WebView_WebMessageReceived(object sender, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                var json = e.WebMessageAsJson;
                var doc = JsonDocument.Parse(json);
                lat = doc.RootElement.GetProperty("lat").GetDouble();
                lng = doc.RootElement.GetProperty("lng").GetDouble();

                txtLatitude.Content = lat.ToString("F6");
                txtLongitude.Content = lng.ToString("F6");

                await ReverseGeocode(lat, lng);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Web message error: " + ex.Message);
            }
        }

        private async Task ReverseGeocode(double lat, double lng)
        {
            try
            {
                string apiKey = "pk.c7f016f1b3f2173d61ee6691570b9112";
                string url = $"https://us1.locationiq.com/v1/reverse.php?key={apiKey}&lat={lat}&lon={lng}&format=json";

                var response = await http.GetStringAsync(url);
                var doc = JsonDocument.Parse(response);

                if (doc.RootElement.TryGetProperty("address", out var address))
                {
                    string district = address.TryGetProperty("state_district", out var d) ? d.GetString()?.Replace(" District", "") : "";
                    string province = address.TryGetProperty("state", out var s) ? s.GetString() : "";
                    string fullAddress = doc.RootElement.TryGetProperty("display_name", out var display) ? display.GetString() : "";

                    txtAddress.Content = fullAddress ?? "";
                    txtDistrict.Content = district ?? "";
                    txtProvince.Content = province ?? "";
                }
                else
                {
                    MessageBox.Show("No address found for these coordinates.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reverse geocode error: " + ex.Message);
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
                    txtLatitude.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    txtLongitude.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    txtAddress.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    txtDistrict.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    txtProvince.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    this.BackColor = Properties.Settings.Default.SecondaryDark;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Theme error: " + ex.Message);
            }
        }

        private async void Map_Load(object sender, EventArgs e)
        {
            try
            {
                await webView.EnsureCoreWebView2Async(null);
                string htmlPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "map.html");
                string url = new Uri(htmlPath).AbsoluteUri;
                webView.CoreWebView2.Navigate(url);
                webView.CoreWebView2.WebMessageReceived += WebView_WebMessageReceived;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Map load error: " + ex.Message);
            }
        }

        private void setbut_Click(object sender, EventArgs e)
        {
            try
            {
                string setdistrict = txtDistrict.Content;
                string setprovince = txtProvince.Content;
                string setaddress = txtAddress.Content;

                var fm = Application.OpenForms.OfType<Field_Manager>().FirstOrDefault();

                if (fm == null || fm.IsDisposed)
                {
                    MessageBox.Show("Field_Manager is not open.");
                    return;
                }

                fm.SetLocationData(setdistrict, setprovince, setaddress, lat, lng);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Set location error: " + ex.Message);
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
                MessageBox.Show("Exit error: " + ex.Message);
            }
        }
    }
}
