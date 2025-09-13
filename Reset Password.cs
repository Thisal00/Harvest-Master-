using System;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Harvest_Master
{
    public partial class Reset_Password : Form
    {
        private string generatedOTP = "";
        private string savedPassword = "";
        private Timer otpTimer;
        private int remainingSeconds = 0;

        public Reset_Password()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            themeapply();
        }

        private void Reset_Password_Load(object sender, EventArgs e)
        {
            try
            {
                sendotp();
                timerstart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error on load: " + ex.Message);
            }
        }

        private void savepw_Click(object sender, EventArgs e)
        {
            try
            {
                if (otp.Content == generatedOTP && remainingSeconds > 0)
                {
                    if (newpw.Content == verifypw.Content)
                    {
                        savedPassword = newpw.Content;
                        Properties.Settings.Default.AdminPW = savedPassword;
                        Properties.Settings.Default.Save();
                        MessageBox.Show("Password updated successfully!");
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Passwords do not match! Try again.");
                    }
                }
                else
                {
                    MessageBox.Show("Invalid or expired OTP! Try again.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving password: " + ex.Message);
            }
        }

        private void resendotp_Click(object sender, EventArgs e)
        {
            try
            {
                generatedOTP = "";
                sendotp();
                savepw.Enabled = true;
                otp.Enabled = true;
                timerstart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resending OTP: " + ex.Message);
            }
        }

        private void sendotp()
        {
            try
            {
                Random rnd = new Random();
                generatedOTP = rnd.Next(100000, 999999).ToString();

                string myEmail = Properties.Settings.Default.UserEmail;
                string appPassword = Properties.Settings.Default.PassKey;

                if (string.IsNullOrEmpty(myEmail) || string.IsNullOrEmpty(appPassword))
                {
                    throw new Exception("Email or App Password is not configured in settings.");
                }

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(myEmail);
                    mail.To.Add(myEmail);
                    mail.Subject = "OTP Code for Password Reset";
                    mail.Body = $"Your verification code is: {generatedOTP}\n\n" +
                                "Please enter it before the timer expires.";

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential(myEmail, appPassword);
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }
                }

                MessageBox.Show("OTP sent successfully! Please check your email.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending mail: " + ex.Message);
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
                MessageBox.Show("Error closing form: " + ex.Message);
            }
        }

        private void OtpTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                remainingSeconds--;

                timer.Text = $"Time left: {remainingSeconds}s";
                if (remainingSeconds <= 0)
                {
                    otpTimer.Stop();
                    savepw.Enabled = false;
                    otp.Enabled = false;
                    timer.Text = "OTP expired! Click Resend OTP.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Timer error: " + ex.Message);
            }
        }

        private void timerstart()
        {
            try
            {
                if (otpTimer != null)
                {
                    otpTimer.Stop();
                    otpTimer.Dispose();
                }

                otpTimer = new Timer();
                otpTimer.Interval = 1000;
                otpTimer.Tick += OtpTimer_Tick;

                remainingSeconds = 100;
                savepw.Enabled = true;
                otp.Enabled = true;
                otpTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Timer start error: " + ex.Message);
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
                    foreach (Control ctrl in this.Controls)
                    {
                        if (ctrl is Label lbl)
                        {
                            lbl.ForeColor = Properties.Settings.Default.TextColor1;
                        }
                    }
                    timer.ForeColor = Color.Red;
                    otp.UnfocusedColor = Properties.Settings.Default.ItemColorDark;
                    newpw.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    verifypw.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    this.BackColor = Properties.Settings.Default.SecondaryDark;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Theme apply error: " + ex.Message);
            }
        }
    }
}
