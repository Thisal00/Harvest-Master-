namespace Harvest_Master
{
    partial class Map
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.logo = new System.Windows.Forms.PictureBox();
            this.txtProvince = new CuoreUI.Controls.cuiTextBox();
            this.txtDistrict = new CuoreUI.Controls.cuiTextBox();
            this.txtAddress = new CuoreUI.Controls.cuiTextBox();
            this.txtLongitude = new CuoreUI.Controls.cuiTextBox();
            this.txtLatitude = new CuoreUI.Controls.cuiTextBox();
            this.setbut = new CuoreUI.Controls.cuiButton();
            this.exitbut = new CuoreUI.Controls.cuiButton();
            this.label12 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.ForestGreen;
            this.panel1.Controls.Add(this.logo);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1357, 65);
            this.panel1.TabIndex = 4;
            // 
            // logo
            // 
            this.logo.Image = global::Harvest_Master.Properties.Resources.logo1;
            this.logo.Location = new System.Drawing.Point(13, 6);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(126, 54);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 7;
            this.logo.TabStop = false;
            // 
            // txtProvince
            // 
            this.txtProvince.BackgroundColor = System.Drawing.Color.White;
            this.txtProvince.Content = "";
            this.txtProvince.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtProvince.Enabled = false;
            this.txtProvince.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtProvince.FocusImageTint = System.Drawing.Color.White;
            this.txtProvince.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtProvince.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProvince.ForeColor = System.Drawing.Color.Black;
            this.txtProvince.Image = null;
            this.txtProvince.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtProvince.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtProvince.Location = new System.Drawing.Point(904, 569);
            this.txtProvince.Margin = new System.Windows.Forms.Padding(4);
            this.txtProvince.Multiline = false;
            this.txtProvince.Name = "txtProvince";
            this.txtProvince.NormalImageTint = System.Drawing.Color.White;
            this.txtProvince.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtProvince.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.txtProvince.PasswordChar = false;
            this.txtProvince.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.txtProvince.PlaceholderText = "";
            this.txtProvince.Rounding = new System.Windows.Forms.Padding(8);
            this.txtProvince.Size = new System.Drawing.Size(395, 36);
            this.txtProvince.TabIndex = 139;
            this.txtProvince.TextOffset = new System.Drawing.Size(0, 0);
            this.txtProvince.UnderlinedStyle = true;
            // 
            // txtDistrict
            // 
            this.txtDistrict.BackgroundColor = System.Drawing.Color.White;
            this.txtDistrict.Content = "";
            this.txtDistrict.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDistrict.Enabled = false;
            this.txtDistrict.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtDistrict.FocusImageTint = System.Drawing.Color.White;
            this.txtDistrict.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtDistrict.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDistrict.ForeColor = System.Drawing.Color.Black;
            this.txtDistrict.Image = null;
            this.txtDistrict.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtDistrict.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtDistrict.Location = new System.Drawing.Point(904, 490);
            this.txtDistrict.Margin = new System.Windows.Forms.Padding(4);
            this.txtDistrict.Multiline = false;
            this.txtDistrict.Name = "txtDistrict";
            this.txtDistrict.NormalImageTint = System.Drawing.Color.White;
            this.txtDistrict.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtDistrict.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.txtDistrict.PasswordChar = false;
            this.txtDistrict.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.txtDistrict.PlaceholderText = "";
            this.txtDistrict.Rounding = new System.Windows.Forms.Padding(8);
            this.txtDistrict.Size = new System.Drawing.Size(395, 36);
            this.txtDistrict.TabIndex = 138;
            this.txtDistrict.TextOffset = new System.Drawing.Size(0, 0);
            this.txtDistrict.UnderlinedStyle = true;
            // 
            // txtAddress
            // 
            this.txtAddress.BackgroundColor = System.Drawing.Color.White;
            this.txtAddress.Content = "";
            this.txtAddress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAddress.Enabled = false;
            this.txtAddress.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtAddress.FocusImageTint = System.Drawing.Color.White;
            this.txtAddress.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.ForeColor = System.Drawing.Color.Black;
            this.txtAddress.Image = null;
            this.txtAddress.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtAddress.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtAddress.Location = new System.Drawing.Point(904, 325);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.NormalImageTint = System.Drawing.Color.White;
            this.txtAddress.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtAddress.Padding = new System.Windows.Forms.Padding(23, 6, 23, 6);
            this.txtAddress.PasswordChar = false;
            this.txtAddress.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.txtAddress.PlaceholderText = "";
            this.txtAddress.Rounding = new System.Windows.Forms.Padding(8);
            this.txtAddress.Size = new System.Drawing.Size(395, 106);
            this.txtAddress.TabIndex = 137;
            this.txtAddress.TextOffset = new System.Drawing.Size(0, 0);
            this.txtAddress.UnderlinedStyle = true;
            // 
            // txtLongitude
            // 
            this.txtLongitude.BackgroundColor = System.Drawing.Color.White;
            this.txtLongitude.Content = "";
            this.txtLongitude.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLongitude.Enabled = false;
            this.txtLongitude.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtLongitude.FocusImageTint = System.Drawing.Color.White;
            this.txtLongitude.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtLongitude.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLongitude.ForeColor = System.Drawing.Color.Black;
            this.txtLongitude.Image = null;
            this.txtLongitude.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtLongitude.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtLongitude.Location = new System.Drawing.Point(904, 226);
            this.txtLongitude.Margin = new System.Windows.Forms.Padding(4);
            this.txtLongitude.Multiline = false;
            this.txtLongitude.Name = "txtLongitude";
            this.txtLongitude.NormalImageTint = System.Drawing.Color.White;
            this.txtLongitude.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtLongitude.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.txtLongitude.PasswordChar = false;
            this.txtLongitude.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.txtLongitude.PlaceholderText = "";
            this.txtLongitude.Rounding = new System.Windows.Forms.Padding(8);
            this.txtLongitude.Size = new System.Drawing.Size(395, 36);
            this.txtLongitude.TabIndex = 136;
            this.txtLongitude.TextOffset = new System.Drawing.Size(0, 0);
            this.txtLongitude.UnderlinedStyle = true;
            // 
            // txtLatitude
            // 
            this.txtLatitude.BackgroundColor = System.Drawing.Color.White;
            this.txtLatitude.Content = "";
            this.txtLatitude.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLatitude.Enabled = false;
            this.txtLatitude.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtLatitude.FocusImageTint = System.Drawing.Color.White;
            this.txtLatitude.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtLatitude.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLatitude.ForeColor = System.Drawing.Color.Black;
            this.txtLatitude.Image = null;
            this.txtLatitude.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtLatitude.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtLatitude.Location = new System.Drawing.Point(904, 148);
            this.txtLatitude.Margin = new System.Windows.Forms.Padding(4);
            this.txtLatitude.Multiline = false;
            this.txtLatitude.Name = "txtLatitude";
            this.txtLatitude.NormalImageTint = System.Drawing.Color.White;
            this.txtLatitude.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtLatitude.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.txtLatitude.PasswordChar = false;
            this.txtLatitude.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.txtLatitude.PlaceholderText = "";
            this.txtLatitude.Rounding = new System.Windows.Forms.Padding(8);
            this.txtLatitude.Size = new System.Drawing.Size(395, 36);
            this.txtLatitude.TabIndex = 135;
            this.txtLatitude.TextOffset = new System.Drawing.Size(0, 0);
            this.txtLatitude.UnderlinedStyle = true;
            // 
            // setbut
            // 
            this.setbut.BackColor = System.Drawing.Color.Transparent;
            this.setbut.CheckButton = false;
            this.setbut.Checked = false;
            this.setbut.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.setbut.CheckedForeColor = System.Drawing.Color.White;
            this.setbut.CheckedImageTint = System.Drawing.Color.White;
            this.setbut.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.setbut.Content = "Set";
            this.setbut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.setbut.DialogResult = System.Windows.Forms.DialogResult.None;
            this.setbut.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.setbut.ForeColor = System.Drawing.Color.White;
            this.setbut.HoverBackground = System.Drawing.Color.DarkGreen;
            this.setbut.HoverForeColor = System.Drawing.Color.White;
            this.setbut.HoverImageTint = System.Drawing.Color.White;
            this.setbut.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.setbut.Image = null;
            this.setbut.ImageAutoCenter = false;
            this.setbut.ImageExpand = new System.Drawing.Point(0, 0);
            this.setbut.ImageOffset = new System.Drawing.Point(0, 0);
            this.setbut.Location = new System.Drawing.Point(976, 652);
            this.setbut.Name = "setbut";
            this.setbut.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.setbut.NormalForeColor = System.Drawing.Color.White;
            this.setbut.NormalImageTint = System.Drawing.Color.White;
            this.setbut.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.setbut.OutlineThickness = 1F;
            this.setbut.PressedBackground = System.Drawing.Color.White;
            this.setbut.PressedForeColor = System.Drawing.Color.Black;
            this.setbut.PressedImageTint = System.Drawing.Color.Black;
            this.setbut.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.setbut.Rounding = new System.Windows.Forms.Padding(12);
            this.setbut.Size = new System.Drawing.Size(260, 40);
            this.setbut.TabIndex = 141;
            this.setbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.setbut.TextOffset = new System.Drawing.Point(0, -2);
            this.toolTip1.SetToolTip(this.setbut, "Save this location");
            this.setbut.Click += new System.EventHandler(this.setbut_Click);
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
            this.exitbut.Location = new System.Drawing.Point(976, 698);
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
            this.exitbut.Size = new System.Drawing.Size(260, 40);
            this.exitbut.TabIndex = 140;
            this.exitbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.exitbut.TextOffset = new System.Drawing.Point(0, -2);
            this.exitbut.Click += new System.EventHandler(this.exitbut_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(899, 119);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(82, 25);
            this.label12.TabIndex = 143;
            this.label12.Text = "Latitude";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(899, 197);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 25);
            this.label1.TabIndex = 144;
            this.label1.Text = "Longitude";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(899, 296);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(158, 25);
            this.label2.TabIndex = 145;
            this.label2.Text = "Location Address";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(899, 461);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 25);
            this.label3.TabIndex = 146;
            this.label3.Text = "District";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(899, 540);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 25);
            this.label4.TabIndex = 147;
            this.label4.Text = "Province";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(55, 87);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(214, 25);
            this.label5.TabIndex = 148;
            this.label5.Text = "Select Location On Map";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.webView);
            this.panel2.Location = new System.Drawing.Point(60, 119);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(779, 619);
            this.panel2.TabIndex = 149;
            // 
            // webView
            // 
            this.webView.AllowExternalDrop = true;
            this.webView.CreationProperties = null;
            this.webView.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webView.Location = new System.Drawing.Point(0, 0);
            this.webView.Name = "webView";
            this.webView.Size = new System.Drawing.Size(779, 619);
            this.webView.TabIndex = 6;
            this.toolTip1.SetToolTip(this.webView, "Select your Field location in the map");
            this.webView.ZoomFactor = 1D;
            // 
            // Map
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1357, 786);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.setbut);
            this.Controls.Add(this.exitbut);
            this.Controls.Add(this.txtProvince);
            this.Controls.Add(this.txtDistrict);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.txtLongitude);
            this.Controls.Add(this.txtLatitude);
            this.Controls.Add(this.panel1);
            this.Name = "Map";
            this.Text = "Map";
            this.Load += new System.EventHandler(this.Map_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.webView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox logo;
        private CuoreUI.Controls.cuiTextBox txtProvince;
        private CuoreUI.Controls.cuiTextBox txtDistrict;
        private CuoreUI.Controls.cuiTextBox txtAddress;
        private CuoreUI.Controls.cuiTextBox txtLongitude;
        private CuoreUI.Controls.cuiTextBox txtLatitude;
        private CuoreUI.Controls.cuiButton setbut;
        private CuoreUI.Controls.cuiButton exitbut;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel2;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}