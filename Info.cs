using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Info : Form
    {
        string[] DevName = { "Induwara Hemachandra  - 36136", "Isumi Nethara - 36337", "Thisal Chathnuka - 36224", "Chethana Madushan - 36055", "Henuka Pathirana - 36209", "Banuka Bandara - 36275", "Anupama Jayawickrama - 36189", "Shafran Ahamed - 36728" };

        string[] DevTask = {
            "Crop Cycle Manager\r\nDashboard\r\nField Manager\r\nWeather",
            "Settings",                                                   
            "Assistant\r\nEmail Sender\r\nPassword Reset",                
            "Map\r\nAlerts",                                              
            "Admin Login\r\nIrrigation Manager",                          
            "Harvest Data Editor",                                        
            "Harvest Manager",                                            
            "Info"                                                        
        };

        Panel[] panels;
        string[] contacttypes = { "Phone Number", "WhatsApp Number", "Email Address", "FaceBook/Messenger", "Instagram", "Telegram", "Visit Us" };

        string[] contactinfo = {
            "+94 71 143 6938\r\n+94 76 829 1088\r\n+94 76 267 8293",
            "+94 71 143 6938\r\n+94 76 829 1088\r\n+94 76 267 8293",
            "nemeroz919@gmail.com\r\nthisalchathnuka@gmail.com\r\nchethanamadushan@gmail.com",
            "fb.me/InduwaraHemachandra\r\nfb.me/Henuka Pathirana\r\nfb.me/Banuka Sineth",
            "@shafranahamed\r\n@aijayawickrama\r\n@isuminethara",
            "t.me/nemeroz919\r\nt.me/chethanamadushan\r\nt.me/thisalchathnuka",
            "NSBM Green University\r\nMahenwaththa, Pitipana\r\nHomagama, Sri Lanka"
        };


        int currentdevindex = 0;
        int currentcontactindex = 0;
        int currentpanel = 0;

        public Info()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            themeapply();
            panels = new Panel[] { aboutpanel ,devspanel, contactuspanel };
        }

        private void buttexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void getdevdata(int i)
        {
            devpic.BackgroundImage = Image.FromFile(Path.Combine(Application.StartupPath, Properties.Settings.Default.DevPics[i].Trim()));
            name.Text = DevName[i];
            tasks.Text = DevTask[i];
            devprogressbar.Value = Convert.ToInt32(((currentdevindex + 1)*100) / DevName.Length);
        }
        private void getcontactdata(int i)
        {
            contactpic.BackgroundImage = Image.FromFile(Path.Combine(Application.StartupPath, Properties.Settings.Default.ContactPics[i].Trim()));
            contacttype.Text = contacttypes[i];
            contactdetails.Text = contactinfo[i];
            contactprogressbar.Value = Convert.ToInt32(((currentcontactindex + 1) * 100) / contacttypes.Length);
        }

        private void Info_Load(object sender, EventArgs e)
        {
            getdevdata(currentdevindex);
            getcontactdata(currentcontactindex);
            for (int x = 0; x < panels.Length; x++)
                panels[x].Visible = (x == 0);
        }
        private void themeapply()
        {
            try
            {
                logo.BackgroundImage = Image.FromFile(Properties.Settings.Default.Logo1Path);
                logo2.BackgroundImage = Image.FromFile(Properties.Settings.Default.Logo2Path);

                if (Properties.Settings.Default.ThemeSelect == 1)
                {
                    backgroundpanel.PanelColor1 = Properties.Settings.Default.PrimaryDark;
                    backgroundpanel.PanelColor2 = Properties.Settings.Default.SecondaryDark;
                    heading.ForeColor = Properties.Settings.Default.ForeDark;
                    heading2.ForeColor = Properties.Settings.Default.ForeDark;
                    heading3.ForeColor = Properties.Settings.Default.ForeDark;
                    tasks.ForeColor = Properties.Settings.Default.TextColor1;
                    name.ForeColor = Properties.Settings.Default.TextColor1;
                    nextdev.NormalImageTint = Properties.Settings.Default.Tint1;
                    previousdev.NormalImageTint = Properties.Settings.Default.Tint1;
                    nextcontact.NormalImageTint = Properties.Settings.Default.Tint1;
                    previouscontact.NormalImageTint = Properties.Settings.Default.Tint1;
                    nextpanel.NormalImageTint = Properties.Settings.Default.Tint1;
                    previouspanel.NormalImageTint = Properties.Settings.Default.Tint1;
                    version.ForeColor = Properties.Settings.Default.ForeDark;
                    devprogressbar.Foreground = Properties.Settings.Default.ForeDark;
                    contactprogressbar.Foreground = Properties.Settings.Default.ForeDark;
                    aboutpanel.PanelOutlineColor1 = Properties.Settings.Default.ForeDark;
                    aboutpanel.PanelOutlineColor2 = Properties.Settings.Default.ForeDark;
                    contactuspanel.PanelOutlineColor1 = Properties.Settings.Default.ForeDark;
                    contactuspanel.PanelOutlineColor2 = Properties.Settings.Default.ForeDark;
                    devspanel.PanelOutlineColor1 = Properties.Settings.Default.ForeDark;
                    devspanel.PanelOutlineColor2 = Properties.Settings.Default.ForeDark;
                    aboutinfo.ForeColor = Properties.Settings.Default.TextColor1;
                    contacttype.ForeColor = Properties.Settings.Default.TextColor1;
                    contactdetails.ForeColor = Properties.Settings.Default.TextColor1;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load theme.\n" + ex.Message,
                                "Theme Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void previousdev_Click(object sender, EventArgs e)
        {
            if (currentdevindex <= 0)
            {
                currentdevindex = DevName.Length - 1;
                getdevdata(currentdevindex);
            }
            else
            {
                currentdevindex--;
                getdevdata(currentdevindex);
            }
        }

        private void nextdev_Click(object sender, EventArgs e)
        {
            if (currentdevindex >= DevName.Length - 1)
            {
                currentdevindex = 0;
                getdevdata(currentdevindex);
            }
            else
            {
                currentdevindex++;
                getdevdata(currentdevindex);
            }
        }

        private void nextcontact_Click(object sender, EventArgs e)
        {
            if (currentcontactindex >= contacttypes.Length - 1)
            {
                currentcontactindex = 0;
                getcontactdata(currentcontactindex);
            }
            else
            {
                currentcontactindex++;
                getcontactdata(currentcontactindex);
            }
        }

        private void previouscontact_Click(object sender, EventArgs e)
        {
            if (currentcontactindex <= 0)
            {
                currentcontactindex = contacttypes.Length - 1;
                getcontactdata(currentcontactindex);
            }
            else
            {
                currentcontactindex--;
                getcontactdata(currentcontactindex);
            }
        }

        private void nextpanel_Click(object sender, EventArgs e)
        {
            panels[currentpanel].Visible = false;
            if (currentpanel >= panels.Length - 1)
            {
                currentpanel = 0;
            }
            else
            {
                currentpanel++;
            }
            panels[currentpanel].Visible = true;
            panels[currentpanel].BringToFront();
        }

        private void previouspanel_Click(object sender, EventArgs e)
        {
            panels[currentpanel].Visible = false;
            if (currentpanel <= 0)
            {
                currentpanel = panels.Length - 1;
            }
            else
            {
                currentpanel--;
            }
            panels[currentpanel].Visible = true;
            panels[currentpanel].BringToFront();
        }
    }
}
