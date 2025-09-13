namespace Harvest_Master
{
    partial class AdminLogin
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
            this.cuiGradientPanel1 = new CuoreUI.Controls.cuiGradientPanel();
            this.forgotpassword = new System.Windows.Forms.LinkLabel();
            this.logo = new System.Windows.Forms.PictureBox();
            this.logo2 = new System.Windows.Forms.PictureBox();
            this.materialDivider1 = new MaterialSkin.Controls.MaterialDivider();
            this.buttexit = new CuoreUI.Controls.cuiButton();
            this.buttlogin = new CuoreUI.Controls.cuiButton();
            this.password = new CuoreUI.Controls.cuiTextBox();
            this.username = new CuoreUI.Controls.cuiTextBox();
            this.greeting = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.cuiGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logo2)).BeginInit();
            this.SuspendLayout();
            // 
            // cuiGradientPanel1
            // 
            this.cuiGradientPanel1.Controls.Add(this.forgotpassword);
            this.cuiGradientPanel1.Controls.Add(this.logo);
            this.cuiGradientPanel1.Controls.Add(this.logo2);
            this.cuiGradientPanel1.Controls.Add(this.materialDivider1);
            this.cuiGradientPanel1.Controls.Add(this.buttexit);
            this.cuiGradientPanel1.Controls.Add(this.buttlogin);
            this.cuiGradientPanel1.Controls.Add(this.password);
            this.cuiGradientPanel1.Controls.Add(this.username);
            this.cuiGradientPanel1.Controls.Add(this.greeting);
            this.cuiGradientPanel1.Controls.Add(this.label1);
            this.cuiGradientPanel1.Controls.Add(this.label2);
            this.cuiGradientPanel1.GradientAngle = 0F;
            this.cuiGradientPanel1.Location = new System.Drawing.Point(-2, -1);
            this.cuiGradientPanel1.Name = "cuiGradientPanel1";
            this.cuiGradientPanel1.OutlineThickness = 1F;
            this.cuiGradientPanel1.PanelColor1 = System.Drawing.Color.ForestGreen;
            this.cuiGradientPanel1.PanelColor2 = System.Drawing.SystemColors.Control;
            this.cuiGradientPanel1.PanelOutlineColor1 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel1.PanelOutlineColor2 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel1.Rounding = new System.Windows.Forms.Padding(8);
            this.cuiGradientPanel1.Size = new System.Drawing.Size(997, 736);
            this.cuiGradientPanel1.TabIndex = 0;
            // 
            // forgotpassword
            // 
            this.forgotpassword.AutoSize = true;
            this.forgotpassword.BackColor = System.Drawing.Color.Transparent;
            this.forgotpassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.forgotpassword.LinkColor = System.Drawing.Color.Green;
            this.forgotpassword.Location = new System.Drawing.Point(655, 491);
            this.forgotpassword.Name = "forgotpassword";
            this.forgotpassword.Size = new System.Drawing.Size(138, 23);
            this.forgotpassword.TabIndex = 24;
            this.forgotpassword.TabStop = true;
            this.forgotpassword.Text = "Forgot Password";
            this.toolTip1.SetToolTip(this.forgotpassword, "Reset your password using an OTP code sent to your Email");
            this.forgotpassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.forgotpassword_LinkClicked);
            // 
            // logo
            // 
            this.logo.BackColor = System.Drawing.Color.Transparent;
            this.logo.BackgroundImage = global::Harvest_Master.Properties.Resources.logo1;
            this.logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.logo.Location = new System.Drawing.Point(95, 196);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(302, 256);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 21;
            this.logo.TabStop = false;
            // 
            // logo2
            // 
            this.logo2.BackColor = System.Drawing.Color.Transparent;
            this.logo2.BackgroundImage = global::Harvest_Master.Properties.Resources.Logo_2;
            this.logo2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.logo2.Location = new System.Drawing.Point(95, 437);
            this.logo2.Name = "logo2";
            this.logo2.Size = new System.Drawing.Size(312, 90);
            this.logo2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo2.TabIndex = 23;
            this.logo2.TabStop = false;
            // 
            // materialDivider1
            // 
            this.materialDivider1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialDivider1.Depth = 0;
            this.materialDivider1.Location = new System.Drawing.Point(479, 68);
            this.materialDivider1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialDivider1.Name = "materialDivider1";
            this.materialDivider1.Size = new System.Drawing.Size(10, 600);
            this.materialDivider1.TabIndex = 22;
            this.materialDivider1.Text = "materialDivider1";
            // 
            // buttexit
            // 
            this.buttexit.BackColor = System.Drawing.Color.Transparent;
            this.buttexit.CheckButton = false;
            this.buttexit.Checked = false;
            this.buttexit.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.buttexit.CheckedForeColor = System.Drawing.Color.White;
            this.buttexit.CheckedImageTint = System.Drawing.Color.White;
            this.buttexit.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.buttexit.Content = "Exit";
            this.buttexit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttexit.DialogResult = System.Windows.Forms.DialogResult.None;
            this.buttexit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttexit.ForeColor = System.Drawing.Color.White;
            this.buttexit.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.buttexit.HoverForeColor = System.Drawing.Color.White;
            this.buttexit.HoverImageTint = System.Drawing.Color.White;
            this.buttexit.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttexit.Image = null;
            this.buttexit.ImageAutoCenter = false;
            this.buttexit.ImageExpand = new System.Drawing.Point(0, 0);
            this.buttexit.ImageOffset = new System.Drawing.Point(0, 0);
            this.buttexit.Location = new System.Drawing.Point(576, 589);
            this.buttexit.Name = "buttexit";
            this.buttexit.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.buttexit.NormalForeColor = System.Drawing.Color.White;
            this.buttexit.NormalImageTint = System.Drawing.Color.White;
            this.buttexit.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttexit.OutlineThickness = 1F;
            this.buttexit.PressedBackground = System.Drawing.Color.White;
            this.buttexit.PressedForeColor = System.Drawing.Color.Black;
            this.buttexit.PressedImageTint = System.Drawing.Color.Black;
            this.buttexit.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttexit.Rounding = new System.Windows.Forms.Padding(12);
            this.buttexit.Size = new System.Drawing.Size(293, 40);
            this.buttexit.TabIndex = 18;
            this.buttexit.TextAlignment = System.Drawing.StringAlignment.Center;
            this.buttexit.TextOffset = new System.Drawing.Point(0, -2);
            this.buttexit.Click += new System.EventHandler(this.buttexit_Click);
            // 
            // buttlogin
            // 
            this.buttlogin.BackColor = System.Drawing.Color.Transparent;
            this.buttlogin.CheckButton = false;
            this.buttlogin.Checked = false;
            this.buttlogin.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.buttlogin.CheckedForeColor = System.Drawing.Color.White;
            this.buttlogin.CheckedImageTint = System.Drawing.Color.White;
            this.buttlogin.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.buttlogin.Content = "Login";
            this.buttlogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttlogin.DialogResult = System.Windows.Forms.DialogResult.None;
            this.buttlogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttlogin.ForeColor = System.Drawing.Color.White;
            this.buttlogin.HoverBackground = System.Drawing.Color.DarkGreen;
            this.buttlogin.HoverForeColor = System.Drawing.Color.White;
            this.buttlogin.HoverImageTint = System.Drawing.Color.White;
            this.buttlogin.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttlogin.Image = null;
            this.buttlogin.ImageAutoCenter = false;
            this.buttlogin.ImageExpand = new System.Drawing.Point(0, 0);
            this.buttlogin.ImageOffset = new System.Drawing.Point(0, 0);
            this.buttlogin.Location = new System.Drawing.Point(576, 543);
            this.buttlogin.Name = "buttlogin";
            this.buttlogin.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.buttlogin.NormalForeColor = System.Drawing.Color.White;
            this.buttlogin.NormalImageTint = System.Drawing.Color.White;
            this.buttlogin.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttlogin.OutlineThickness = 1F;
            this.buttlogin.PressedBackground = System.Drawing.Color.White;
            this.buttlogin.PressedForeColor = System.Drawing.Color.Black;
            this.buttlogin.PressedImageTint = System.Drawing.Color.Black;
            this.buttlogin.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttlogin.Rounding = new System.Windows.Forms.Padding(12);
            this.buttlogin.Size = new System.Drawing.Size(293, 40);
            this.buttlogin.TabIndex = 17;
            this.buttlogin.TextAlignment = System.Drawing.StringAlignment.Center;
            this.buttlogin.TextOffset = new System.Drawing.Point(0, -2);
            this.buttlogin.Click += new System.EventHandler(this.buttlogin_Click);
            // 
            // password
            // 
            this.password.BackColor = System.Drawing.Color.Transparent;
            this.password.BackgroundColor = System.Drawing.Color.White;
            this.password.Content = "";
            this.password.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.password.FocusBackgroundColor = System.Drawing.Color.Honeydew;
            this.password.FocusImageTint = System.Drawing.Color.White;
            this.password.FocusOutlineColor = System.Drawing.Color.ForestGreen;
            this.password.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password.ForeColor = System.Drawing.Color.Black;
            this.password.Image = global::Harvest_Master.Properties.Resources.password;
            this.password.ImageExpand = new System.Drawing.Point(2, 4);
            this.password.ImageOffset = new System.Drawing.Point(0, 0);
            this.password.Location = new System.Drawing.Point(577, 437);
            this.password.Margin = new System.Windows.Forms.Padding(4);
            this.password.Multiline = false;
            this.password.Name = "password";
            this.password.NormalImageTint = System.Drawing.Color.White;
            this.password.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.password.Padding = new System.Windows.Forms.Padding(43, 13, 43, 0);
            this.password.PasswordChar = true;
            this.password.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.password.PlaceholderText = "";
            this.password.Rounding = new System.Windows.Forms.Padding(15);
            this.password.Size = new System.Drawing.Size(293, 45);
            this.password.TabIndex = 1;
            this.password.TextOffset = new System.Drawing.Size(25, 0);
            this.toolTip1.SetToolTip(this.password, "Enter Password");
            this.password.UnderlinedStyle = true;
            // 
            // username
            // 
            this.username.BackColor = System.Drawing.Color.Transparent;
            this.username.BackgroundColor = System.Drawing.Color.White;
            this.username.Content = "";
            this.username.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.username.FocusBackgroundColor = System.Drawing.Color.Honeydew;
            this.username.FocusImageTint = System.Drawing.Color.White;
            this.username.FocusOutlineColor = System.Drawing.Color.ForestGreen;
            this.username.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username.ForeColor = System.Drawing.Color.Black;
            this.username.Image = global::Harvest_Master.Properties.Resources.username;
            this.username.ImageExpand = new System.Drawing.Point(2, 2);
            this.username.ImageOffset = new System.Drawing.Point(0, 0);
            this.username.Location = new System.Drawing.Point(576, 354);
            this.username.Margin = new System.Windows.Forms.Padding(4);
            this.username.Multiline = false;
            this.username.Name = "username";
            this.username.NormalImageTint = System.Drawing.Color.White;
            this.username.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.username.Padding = new System.Windows.Forms.Padding(43, 13, 43, 0);
            this.username.PasswordChar = false;
            this.username.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.username.PlaceholderText = "";
            this.username.Rounding = new System.Windows.Forms.Padding(15);
            this.username.Size = new System.Drawing.Size(293, 45);
            this.username.TabIndex = 0;
            this.username.TextOffset = new System.Drawing.Size(25, 0);
            this.toolTip1.SetToolTip(this.username, "Enter Username");
            this.username.UnderlinedStyle = true;
            // 
            // greeting
            // 
            this.greeting.BackColor = System.Drawing.Color.Transparent;
            this.greeting.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.greeting.ForeColor = System.Drawing.Color.ForestGreen;
            this.greeting.Location = new System.Drawing.Point(563, 75);
            this.greeting.Name = "greeting";
            this.greeting.Size = new System.Drawing.Size(328, 161);
            this.greeting.TabIndex = 20;
            this.greeting.Text = "Welcome!";
            this.greeting.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.ForestGreen;
            this.label1.Location = new System.Drawing.Point(566, 324);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 28);
            this.label1.TabIndex = 15;
            this.label1.Text = "Username";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.ForestGreen;
            this.label2.Location = new System.Drawing.Point(566, 407);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 28);
            this.label2.TabIndex = 19;
            this.label2.Text = "Password";
            // 
            // toolTip1
            // 
            this.toolTip1.IsBalloon = true;
            // 
            // AdminLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(955, 731);
            this.Controls.Add(this.cuiGradientPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminLogin";
            this.Text = "Admin Login";
            this.Load += new System.EventHandler(this.AdminLogin_Load);
            this.cuiGradientPanel1.ResumeLayout(false);
            this.cuiGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logo2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private CuoreUI.Controls.cuiGradientPanel cuiGradientPanel1;
        private CuoreUI.Controls.cuiButton buttexit;
        private CuoreUI.Controls.cuiButton buttlogin;
        private CuoreUI.Controls.cuiTextBox password;
        private CuoreUI.Controls.cuiTextBox username;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.Label greeting;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private MaterialSkin.Controls.MaterialDivider materialDivider1;
        private System.Windows.Forms.PictureBox logo2;
        private System.Windows.Forms.LinkLabel forgotpassword;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}