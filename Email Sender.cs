using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Email_Sender : Form
    {
        public Email_Sender()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);
            this.Icon = new Icon(Properties.Settings.Default.IconPath);
            try
            {
                themeapply();
                txtFrom.Content = Properties.Settings.Default.UserEmail;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing form: " + ex.Message,
                                "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    txtFrom.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    txtTo.BackColor = Properties.Settings.Default.ItemColorDark;
                    lstAttachments.BackColor = Properties.Settings.Default.ItemColorDark;
                    attachbutt.NormalImageTint = Properties.Settings.Default.Tint1;
                    txtSubject.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    txtBody.BackgroundColor = Properties.Settings.Default.ItemColorDark;
                    this.BackColor = Properties.Settings.Default.SecondaryDark;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error applying theme: " + ex.Message,
                                "Theme Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                string myEmail = Properties.Settings.Default.UserEmail;
                string appPassword = Properties.Settings.Default.PassKey;

                if (string.IsNullOrWhiteSpace(txtTo.Text))
                {
                    MessageBox.Show("Please enter a recipient email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtSubject.Content))
                {
                    MessageBox.Show("Please enter a subject.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtBody.Content))
                {
                    MessageBox.Show("Please enter a message body.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(myEmail);
                    mail.To.Add(txtTo.Text.Trim());
                    mail.Subject = txtSubject.Content.Trim();
                    mail.Body = txtBody.Content;
                    mail.IsBodyHtml = false;

                    if (lstAttachments.Items.Count > 0)
                    {
                        foreach (string filePath in lstAttachments.Items)
                        {
                            if (System.IO.File.Exists(filePath))
                            {
                                mail.Attachments.Add(new Attachment(filePath));
                            }
                            else
                            {
                                MessageBox.Show($"Attachment not found: {filePath}", "Attachment Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential(myEmail, appPassword);
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }
                }

                MessageBox.Show("Email sent successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                SaveRecipientEmail(txtTo.Text.Trim());
            }
            catch (SmtpException ex)
            {
                MessageBox.Show("SMTP Error: " + ex.Message, "Email Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Invalid email format: " + ex.Message, "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveRecipientEmail(string email)
        {
            try
            {
                if (!string.IsNullOrEmpty(email))
                {
                    if (Properties.Settings.Default.SavedEmails == null)
                        Properties.Settings.Default.SavedEmails = new StringCollection();

                    if (!Properties.Settings.Default.SavedEmails.Contains(email))
                    {
                        Properties.Settings.Default.SavedEmails.Add(email);
                        Properties.Settings.Default.Save();
                        txtTo.Items.Add(email);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving recipient email: " + ex.Message, "Settings Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Email_Sender_Load(object sender, EventArgs e)
        {
            try
            {
                if (Properties.Settings.Default.SavedEmails != null)
                {
                    foreach (string email in Properties.Settings.Default.SavedEmails)
                        txtTo.Items.Add(email);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading saved emails: " + ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void attachbutt_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    string projectPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\"));
                    string reportsPath = Path.Combine(projectPath, "Reports");

                    if (!Directory.Exists(reportsPath))
                        Directory.CreateDirectory(reportsPath);

                    ofd.InitialDirectory = reportsPath;  
                    ofd.Filter = "All files (*.*)|*.*";
                    ofd.Multiselect = true;

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        foreach (string file in ofd.FileNames)
                        {
                            lstAttachments.Items.Add(file);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error attaching files: " + ex.Message, "Attachment Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error closing form: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
