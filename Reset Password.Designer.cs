namespace Harvest_Master
{
    partial class Reset_Password
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel8 = new System.Windows.Forms.Panel();
            this.logo = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.newpw = new CuoreUI.Controls.cuiTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.verifypw = new CuoreUI.Controls.cuiTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.resendotp = new CuoreUI.Controls.cuiButton();
            this.exitbut = new CuoreUI.Controls.cuiButton();
            this.savepw = new CuoreUI.Controls.cuiButton();
            this.timer = new System.Windows.Forms.Label();
            this.otp = new CuoreUI.Controls.cuiOTPasswordBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.ForestGreen;
            this.panel8.Controls.Add(this.logo);
            this.panel8.Location = new System.Drawing.Point(0, 0);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(562, 72);
            this.panel8.TabIndex = 111;
            // 
            // logo
            // 
            this.logo.Image = global::Harvest_Master.Properties.Resources.logo1;
            this.logo.Location = new System.Drawing.Point(9, 9);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(116, 54);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 100;
            this.logo.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(52, 104);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 25);
            this.label6.TabIndex = 130;
            this.label6.Text = "Enter OTP";
            // 
            // newpw
            // 
            this.newpw.BackColor = System.Drawing.Color.Transparent;
            this.newpw.BackgroundColor = System.Drawing.Color.White;
            this.newpw.Content = "";
            this.newpw.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.newpw.FocusBackgroundColor = System.Drawing.Color.White;
            this.newpw.FocusImageTint = System.Drawing.Color.White;
            this.newpw.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.newpw.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newpw.ForeColor = System.Drawing.Color.Black;
            this.newpw.Image = null;
            this.newpw.ImageExpand = new System.Drawing.Point(0, 0);
            this.newpw.ImageOffset = new System.Drawing.Point(0, 0);
            this.newpw.Location = new System.Drawing.Point(57, 235);
            this.newpw.Margin = new System.Windows.Forms.Padding(4);
            this.newpw.Multiline = false;
            this.newpw.Name = "newpw";
            this.newpw.NormalImageTint = System.Drawing.Color.White;
            this.newpw.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.newpw.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.newpw.PasswordChar = true;
            this.newpw.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.newpw.PlaceholderText = "";
            this.newpw.Rounding = new System.Windows.Forms.Padding(8);
            this.newpw.Size = new System.Drawing.Size(201, 36);
            this.newpw.TabIndex = 1;
            this.newpw.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.newpw, "Enter a new Password");
            this.newpw.UnderlinedStyle = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(52, 206);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 25);
            this.label1.TabIndex = 132;
            this.label1.Text = "New Password";
            // 
            // verifypw
            // 
            this.verifypw.BackColor = System.Drawing.Color.Transparent;
            this.verifypw.BackgroundColor = System.Drawing.Color.White;
            this.verifypw.Content = "";
            this.verifypw.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.verifypw.FocusBackgroundColor = System.Drawing.Color.White;
            this.verifypw.FocusImageTint = System.Drawing.Color.White;
            this.verifypw.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.verifypw.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.verifypw.ForeColor = System.Drawing.Color.Black;
            this.verifypw.Image = null;
            this.verifypw.ImageExpand = new System.Drawing.Point(0, 0);
            this.verifypw.ImageOffset = new System.Drawing.Point(0, 0);
            this.verifypw.Location = new System.Drawing.Point(295, 235);
            this.verifypw.Margin = new System.Windows.Forms.Padding(4);
            this.verifypw.Multiline = false;
            this.verifypw.Name = "verifypw";
            this.verifypw.NormalImageTint = System.Drawing.Color.White;
            this.verifypw.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.verifypw.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.verifypw.PasswordChar = true;
            this.verifypw.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.verifypw.PlaceholderText = "";
            this.verifypw.Rounding = new System.Windows.Forms.Padding(8);
            this.verifypw.Size = new System.Drawing.Size(201, 36);
            this.verifypw.TabIndex = 2;
            this.verifypw.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.verifypw, "Verify the new Password by entering it again");
            this.verifypw.UnderlinedStyle = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(290, 206);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 25);
            this.label2.TabIndex = 134;
            this.label2.Text = "Verify Password";
            // 
            // resendotp
            // 
            this.resendotp.BackColor = System.Drawing.Color.Transparent;
            this.resendotp.CheckButton = false;
            this.resendotp.Checked = false;
            this.resendotp.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.resendotp.CheckedForeColor = System.Drawing.Color.White;
            this.resendotp.CheckedImageTint = System.Drawing.Color.White;
            this.resendotp.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.resendotp.Content = "Resend";
            this.resendotp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.resendotp.DialogResult = System.Windows.Forms.DialogResult.None;
            this.resendotp.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resendotp.ForeColor = System.Drawing.Color.White;
            this.resendotp.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(64)))), ((int)(((byte)(4)))));
            this.resendotp.HoverForeColor = System.Drawing.Color.White;
            this.resendotp.HoverImageTint = System.Drawing.Color.White;
            this.resendotp.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.resendotp.Image = null;
            this.resendotp.ImageAutoCenter = false;
            this.resendotp.ImageExpand = new System.Drawing.Point(0, 0);
            this.resendotp.ImageOffset = new System.Drawing.Point(0, 0);
            this.resendotp.Location = new System.Drawing.Point(386, 140);
            this.resendotp.Name = "resendotp";
            this.resendotp.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.resendotp.NormalForeColor = System.Drawing.Color.White;
            this.resendotp.NormalImageTint = System.Drawing.Color.White;
            this.resendotp.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.resendotp.OutlineThickness = 1F;
            this.resendotp.PressedBackground = System.Drawing.Color.White;
            this.resendotp.PressedForeColor = System.Drawing.Color.Black;
            this.resendotp.PressedImageTint = System.Drawing.Color.Black;
            this.resendotp.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.resendotp.Rounding = new System.Windows.Forms.Padding(12);
            this.resendotp.Size = new System.Drawing.Size(110, 40);
            this.resendotp.TabIndex = 148;
            this.resendotp.TextAlignment = System.Drawing.StringAlignment.Center;
            this.resendotp.TextOffset = new System.Drawing.Point(0, -2);
            this.toolTip1.SetToolTip(this.resendotp, "Resend an OTP");
            this.resendotp.Click += new System.EventHandler(this.resendotp_Click);
            // 
            // exitbut
            // 
            this.exitbut.BackColor = System.Drawing.Color.Transparent;
            this.exitbut.CheckButton = false;
            this.exitbut.Checked = false;
            this.exitbut.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.exitbut.CheckedForeColor = System.Drawing.Color.White;
            this.exitbut.CheckedImageTint = System.Drawing.Color.White;
            this.exitbut.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.exitbut.Content = "Exit";
            this.exitbut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exitbut.DialogResult = System.Windows.Forms.DialogResult.None;
            this.exitbut.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitbut.ForeColor = System.Drawing.Color.White;
            this.exitbut.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.exitbut.HoverForeColor = System.Drawing.Color.White;
            this.exitbut.HoverImageTint = System.Drawing.Color.White;
            this.exitbut.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.exitbut.Image = null;
            this.exitbut.ImageAutoCenter = false;
            this.exitbut.ImageExpand = new System.Drawing.Point(0, 0);
            this.exitbut.ImageOffset = new System.Drawing.Point(0, 0);
            this.exitbut.Location = new System.Drawing.Point(295, 359);
            this.exitbut.Name = "exitbut";
            this.exitbut.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.exitbut.NormalForeColor = System.Drawing.Color.White;
            this.exitbut.NormalImageTint = System.Drawing.Color.White;
            this.exitbut.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.exitbut.OutlineThickness = 1F;
            this.exitbut.PressedBackground = System.Drawing.Color.White;
            this.exitbut.PressedForeColor = System.Drawing.Color.Black;
            this.exitbut.PressedImageTint = System.Drawing.Color.Black;
            this.exitbut.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.exitbut.Rounding = new System.Windows.Forms.Padding(12);
            this.exitbut.Size = new System.Drawing.Size(201, 40);
            this.exitbut.TabIndex = 149;
            this.exitbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.exitbut.TextOffset = new System.Drawing.Point(0, -2);
            this.exitbut.Click += new System.EventHandler(this.exitbut_Click);
            // 
            // savepw
            // 
            this.savepw.BackColor = System.Drawing.Color.Transparent;
            this.savepw.CheckButton = false;
            this.savepw.Checked = false;
            this.savepw.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.savepw.CheckedForeColor = System.Drawing.Color.White;
            this.savepw.CheckedImageTint = System.Drawing.Color.White;
            this.savepw.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.savepw.Content = "Save";
            this.savepw.Cursor = System.Windows.Forms.Cursors.Hand;
            this.savepw.DialogResult = System.Windows.Forms.DialogResult.None;
            this.savepw.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savepw.ForeColor = System.Drawing.Color.White;
            this.savepw.HoverBackground = System.Drawing.Color.DarkGreen;
            this.savepw.HoverForeColor = System.Drawing.Color.White;
            this.savepw.HoverImageTint = System.Drawing.Color.White;
            this.savepw.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.savepw.Image = null;
            this.savepw.ImageAutoCenter = false;
            this.savepw.ImageExpand = new System.Drawing.Point(0, 0);
            this.savepw.ImageOffset = new System.Drawing.Point(0, 0);
            this.savepw.Location = new System.Drawing.Point(57, 359);
            this.savepw.Name = "savepw";
            this.savepw.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.savepw.NormalForeColor = System.Drawing.Color.White;
            this.savepw.NormalImageTint = System.Drawing.Color.White;
            this.savepw.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.savepw.OutlineThickness = 1F;
            this.savepw.PressedBackground = System.Drawing.Color.White;
            this.savepw.PressedForeColor = System.Drawing.Color.Black;
            this.savepw.PressedImageTint = System.Drawing.Color.Black;
            this.savepw.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.savepw.Rounding = new System.Windows.Forms.Padding(12);
            this.savepw.Size = new System.Drawing.Size(201, 40);
            this.savepw.TabIndex = 150;
            this.savepw.TextAlignment = System.Drawing.StringAlignment.Center;
            this.savepw.TextOffset = new System.Drawing.Point(0, -2);
            this.toolTip1.SetToolTip(this.savepw, "Set New Password");
            this.savepw.Click += new System.EventHandler(this.savepw_Click);
            // 
            // timer
            // 
            this.timer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.timer.ForeColor = System.Drawing.Color.Red;
            this.timer.Location = new System.Drawing.Point(57, 292);
            this.timer.Name = "timer";
            this.timer.Size = new System.Drawing.Size(439, 38);
            this.timer.TabIndex = 151;
            this.timer.Text = "Timer";
            this.timer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolTip1.SetToolTip(this.timer, "Timer for OTP expiration");
            // 
            // otp
            // 
            this.otp.BackColor = System.Drawing.Color.Transparent;
            this.otp.BoxAmount = 6;
            this.otp.Content = "";
            this.otp.FocusedBorderColor = System.Drawing.Color.LawnGreen;
            this.otp.FocusedColor = System.Drawing.Color.Gainsboro;
            this.otp.FocusedTextColor = System.Drawing.Color.Black;
            this.otp.Font = new System.Drawing.Font("Segoe UI Black", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.otp.Location = new System.Drawing.Point(57, 137);
            this.otp.Name = "otp";
            this.otp.OnlyDigit = true;
            this.otp.Rounding = 10;
            this.otp.Size = new System.Drawing.Size(304, 45);
            this.otp.TabIndex = 0;
            this.toolTip1.SetToolTip(this.otp, "Enter the OTP sent to your email");
            this.otp.UnderlinedStyle = true;
            this.otp.UnfocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.otp.UnfocusedColor = System.Drawing.Color.White;
            this.otp.UnfocusedTextColor = System.Drawing.Color.Gray;
            // 
            // Reset_Password
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(558, 447);
            this.Controls.Add(this.otp);
            this.Controls.Add(this.timer);
            this.Controls.Add(this.savepw);
            this.Controls.Add(this.exitbut);
            this.Controls.Add(this.resendotp);
            this.Controls.Add(this.verifypw);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.newpw);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.panel8);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Reset_Password";
            this.Text = "Reset Password";
            this.Load += new System.EventHandler(this.Reset_Password_Load);
            this.panel8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.Label label6;
        private CuoreUI.Controls.cuiTextBox newpw;
        private System.Windows.Forms.Label label1;
        private CuoreUI.Controls.cuiTextBox verifypw;
        private System.Windows.Forms.Label label2;
        private CuoreUI.Controls.cuiButton resendotp;
        private CuoreUI.Controls.cuiButton exitbut;
        private CuoreUI.Controls.cuiButton savepw;
        private System.Windows.Forms.Label timer;
        private CuoreUI.Controls.cuiOTPasswordBox otp;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}