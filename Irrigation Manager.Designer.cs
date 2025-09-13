namespace Harvest_Master
{
    partial class Irrigation_Manager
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
            this.avgrain = new CuoreUI.Controls.cuiTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.stage = new CuoreUI.Controls.cuiTextBox();
            this.croptype = new CuoreUI.Controls.cuiTextBox();
            this.soiltype = new CuoreUI.Controls.cuiTextBox();
            this.exitbut = new CuoreUI.Controls.cuiButton();
            this.clearbut = new CuoreUI.Controls.cuiButton();
            this.searchbut = new CuoreUI.Controls.cuiButton();
            this.label11 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.name = new CuoreUI.Controls.cuiTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.fieldid = new CuoreUI.Controls.cuiTextBox();
            this.irrigation = new CuoreUI.Controls.cuiTextBox();
            this.dateplanted = new CuoreUI.Controls.cuiTextBox();
            this.acres = new CuoreUI.Controls.cuiTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.exportbut = new CuoreUI.Controls.cuiButton();
            this.avgtemp = new CuoreUI.Controls.cuiTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.ForestGreen;
            this.panel1.Controls.Add(this.logo);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(921, 65);
            this.panel1.TabIndex = 160;
            // 
            // logo
            // 
            this.logo.Image = global::Harvest_Master.Properties.Resources.logo1;
            this.logo.Location = new System.Drawing.Point(8, 6);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(127, 54);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 133;
            this.logo.TabStop = false;
            // 
            // avgrain
            // 
            this.avgrain.BackgroundColor = System.Drawing.Color.White;
            this.avgrain.Content = "";
            this.avgrain.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.avgrain.Enabled = false;
            this.avgrain.FocusBackgroundColor = System.Drawing.Color.White;
            this.avgrain.FocusImageTint = System.Drawing.Color.White;
            this.avgrain.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.avgrain.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.avgrain.ForeColor = System.Drawing.Color.Black;
            this.avgrain.Image = null;
            this.avgrain.ImageExpand = new System.Drawing.Point(0, 0);
            this.avgrain.ImageOffset = new System.Drawing.Point(0, 0);
            this.avgrain.Location = new System.Drawing.Point(492, 339);
            this.avgrain.Margin = new System.Windows.Forms.Padding(4);
            this.avgrain.Multiline = false;
            this.avgrain.Name = "avgrain";
            this.avgrain.NormalImageTint = System.Drawing.Color.White;
            this.avgrain.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.avgrain.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.avgrain.PasswordChar = false;
            this.avgrain.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.avgrain.PlaceholderText = "";
            this.avgrain.Rounding = new System.Windows.Forms.Padding(8);
            this.avgrain.Size = new System.Drawing.Size(138, 36);
            this.avgrain.TabIndex = 189;
            this.avgrain.TextOffset = new System.Drawing.Size(0, 0);
            this.avgrain.UnderlinedStyle = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(487, 310);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 25);
            this.label3.TabIndex = 188;
            this.label3.Text = "Average Rain";
            this.toolTip1.SetToolTip(this.label3, "Average Rain for a week from today");
            // 
            // stage
            // 
            this.stage.BackgroundColor = System.Drawing.Color.White;
            this.stage.Content = "";
            this.stage.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.stage.Enabled = false;
            this.stage.FocusBackgroundColor = System.Drawing.Color.White;
            this.stage.FocusImageTint = System.Drawing.Color.White;
            this.stage.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.stage.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stage.ForeColor = System.Drawing.Color.Black;
            this.stage.Image = null;
            this.stage.ImageExpand = new System.Drawing.Point(0, 0);
            this.stage.ImageOffset = new System.Drawing.Point(0, 0);
            this.stage.Location = new System.Drawing.Point(64, 339);
            this.stage.Margin = new System.Windows.Forms.Padding(4);
            this.stage.Multiline = false;
            this.stage.Name = "stage";
            this.stage.NormalImageTint = System.Drawing.Color.White;
            this.stage.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.stage.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.stage.PasswordChar = false;
            this.stage.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.stage.PlaceholderText = "";
            this.stage.Rounding = new System.Windows.Forms.Padding(8);
            this.stage.Size = new System.Drawing.Size(199, 36);
            this.stage.TabIndex = 187;
            this.stage.TextOffset = new System.Drawing.Size(0, 0);
            this.stage.UnderlinedStyle = true;
            // 
            // croptype
            // 
            this.croptype.BackgroundColor = System.Drawing.Color.White;
            this.croptype.Content = "";
            this.croptype.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.croptype.Enabled = false;
            this.croptype.FocusBackgroundColor = System.Drawing.Color.White;
            this.croptype.FocusImageTint = System.Drawing.Color.White;
            this.croptype.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.croptype.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.croptype.ForeColor = System.Drawing.Color.Black;
            this.croptype.Image = null;
            this.croptype.ImageExpand = new System.Drawing.Point(0, 0);
            this.croptype.ImageOffset = new System.Drawing.Point(0, 0);
            this.croptype.Location = new System.Drawing.Point(64, 244);
            this.croptype.Margin = new System.Windows.Forms.Padding(4);
            this.croptype.Multiline = false;
            this.croptype.Name = "croptype";
            this.croptype.NormalImageTint = System.Drawing.Color.White;
            this.croptype.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.croptype.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.croptype.PasswordChar = false;
            this.croptype.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.croptype.PlaceholderText = "";
            this.croptype.Rounding = new System.Windows.Forms.Padding(8);
            this.croptype.Size = new System.Drawing.Size(238, 36);
            this.croptype.TabIndex = 186;
            this.croptype.TextOffset = new System.Drawing.Size(0, 0);
            this.croptype.UnderlinedStyle = true;
            // 
            // soiltype
            // 
            this.soiltype.BackgroundColor = System.Drawing.Color.White;
            this.soiltype.Content = "";
            this.soiltype.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.soiltype.Enabled = false;
            this.soiltype.FocusBackgroundColor = System.Drawing.Color.White;
            this.soiltype.FocusImageTint = System.Drawing.Color.White;
            this.soiltype.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.soiltype.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.soiltype.ForeColor = System.Drawing.Color.Black;
            this.soiltype.Image = null;
            this.soiltype.ImageExpand = new System.Drawing.Point(0, 0);
            this.soiltype.ImageOffset = new System.Drawing.Point(0, 0);
            this.soiltype.Location = new System.Drawing.Point(357, 244);
            this.soiltype.Margin = new System.Windows.Forms.Padding(4);
            this.soiltype.Multiline = false;
            this.soiltype.Name = "soiltype";
            this.soiltype.NormalImageTint = System.Drawing.Color.White;
            this.soiltype.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.soiltype.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.soiltype.PasswordChar = false;
            this.soiltype.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.soiltype.PlaceholderText = "";
            this.soiltype.Rounding = new System.Windows.Forms.Padding(8);
            this.soiltype.Size = new System.Drawing.Size(276, 36);
            this.soiltype.TabIndex = 185;
            this.soiltype.TextOffset = new System.Drawing.Size(0, 0);
            this.soiltype.UnderlinedStyle = true;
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
            this.exitbut.Location = new System.Drawing.Point(645, 430);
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
            this.exitbut.Size = new System.Drawing.Size(207, 40);
            this.exitbut.TabIndex = 184;
            this.exitbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.exitbut.TextOffset = new System.Drawing.Point(0, -2);
            this.exitbut.Click += new System.EventHandler(this.exitbut_Click);
            // 
            // clearbut
            // 
            this.clearbut.BackColor = System.Drawing.Color.Transparent;
            this.clearbut.CheckButton = false;
            this.clearbut.Checked = false;
            this.clearbut.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.clearbut.CheckedForeColor = System.Drawing.Color.White;
            this.clearbut.CheckedImageTint = System.Drawing.Color.White;
            this.clearbut.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.clearbut.Content = "Clear";
            this.clearbut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clearbut.DialogResult = System.Windows.Forms.DialogResult.None;
            this.clearbut.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearbut.ForeColor = System.Drawing.Color.White;
            this.clearbut.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(64)))), ((int)(((byte)(4)))));
            this.clearbut.HoverForeColor = System.Drawing.Color.White;
            this.clearbut.HoverImageTint = System.Drawing.Color.White;
            this.clearbut.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.clearbut.Image = null;
            this.clearbut.ImageAutoCenter = false;
            this.clearbut.ImageExpand = new System.Drawing.Point(0, 0);
            this.clearbut.ImageOffset = new System.Drawing.Point(0, 0);
            this.clearbut.Location = new System.Drawing.Point(357, 430);
            this.clearbut.Name = "clearbut";
            this.clearbut.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.clearbut.NormalForeColor = System.Drawing.Color.White;
            this.clearbut.NormalImageTint = System.Drawing.Color.White;
            this.clearbut.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.clearbut.OutlineThickness = 1F;
            this.clearbut.PressedBackground = System.Drawing.Color.White;
            this.clearbut.PressedForeColor = System.Drawing.Color.Black;
            this.clearbut.PressedImageTint = System.Drawing.Color.Black;
            this.clearbut.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.clearbut.Rounding = new System.Windows.Forms.Padding(12);
            this.clearbut.Size = new System.Drawing.Size(215, 40);
            this.clearbut.TabIndex = 183;
            this.clearbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.clearbut.TextOffset = new System.Drawing.Point(0, -2);
            this.clearbut.Click += new System.EventHandler(this.clearbut_Click);
            // 
            // searchbut
            // 
            this.searchbut.CheckButton = false;
            this.searchbut.Checked = false;
            this.searchbut.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.searchbut.CheckedForeColor = System.Drawing.Color.White;
            this.searchbut.CheckedImageTint = System.Drawing.Color.White;
            this.searchbut.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.searchbut.Content = "";
            this.searchbut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.searchbut.DialogResult = System.Windows.Forms.DialogResult.None;
            this.searchbut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.searchbut.ForeColor = System.Drawing.Color.White;
            this.searchbut.HoverBackground = System.Drawing.Color.Transparent;
            this.searchbut.HoverForeColor = System.Drawing.Color.Black;
            this.searchbut.HoverImageTint = System.Drawing.Color.DarkGreen;
            this.searchbut.HoverOutline = System.Drawing.Color.Transparent;
            this.searchbut.Image = global::Harvest_Master.Properties.Resources.Pi7_search;
            this.searchbut.ImageAutoCenter = true;
            this.searchbut.ImageExpand = new System.Drawing.Point(8, 8);
            this.searchbut.ImageOffset = new System.Drawing.Point(0, -2);
            this.searchbut.Location = new System.Drawing.Point(297, 142);
            this.searchbut.Name = "searchbut";
            this.searchbut.NormalBackground = System.Drawing.Color.Transparent;
            this.searchbut.NormalForeColor = System.Drawing.Color.White;
            this.searchbut.NormalImageTint = System.Drawing.Color.Black;
            this.searchbut.NormalOutline = System.Drawing.Color.Transparent;
            this.searchbut.OutlineThickness = 1F;
            this.searchbut.PressedBackground = System.Drawing.Color.Transparent;
            this.searchbut.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.searchbut.PressedImageTint = System.Drawing.Color.DimGray;
            this.searchbut.PressedOutline = System.Drawing.Color.Transparent;
            this.searchbut.Rounding = new System.Windows.Forms.Padding(8);
            this.searchbut.Size = new System.Drawing.Size(42, 37);
            this.searchbut.TabIndex = 181;
            this.searchbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.searchbut.TextOffset = new System.Drawing.Point(0, 0);
            this.searchbut.Click += new System.EventHandler(this.searchbut_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(677, 215);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(122, 25);
            this.label11.TabIndex = 180;
            this.label11.Text = "Date Planted";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(352, 215);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 25);
            this.label2.TabIndex = 179;
            this.label2.Text = "Soil Type";
            // 
            // name
            // 
            this.name.BackgroundColor = System.Drawing.Color.White;
            this.name.Content = "";
            this.name.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.name.Enabled = false;
            this.name.FocusBackgroundColor = System.Drawing.Color.White;
            this.name.FocusImageTint = System.Drawing.Color.White;
            this.name.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.name.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name.ForeColor = System.Drawing.Color.Black;
            this.name.Image = null;
            this.name.ImageExpand = new System.Drawing.Point(0, 0);
            this.name.ImageOffset = new System.Drawing.Point(0, 0);
            this.name.Location = new System.Drawing.Point(373, 143);
            this.name.Margin = new System.Windows.Forms.Padding(4);
            this.name.Multiline = false;
            this.name.Name = "name";
            this.name.NormalImageTint = System.Drawing.Color.White;
            this.name.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.name.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.name.PasswordChar = false;
            this.name.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.name.PlaceholderText = "";
            this.name.Rounding = new System.Windows.Forms.Padding(8);
            this.name.Size = new System.Drawing.Size(313, 36);
            this.name.TabIndex = 178;
            this.name.TextOffset = new System.Drawing.Size(0, 0);
            this.name.UnderlinedStyle = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(368, 114);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 25);
            this.label1.TabIndex = 177;
            this.label1.Text = "Name";
            // 
            // fieldid
            // 
            this.fieldid.BackgroundColor = System.Drawing.Color.White;
            this.fieldid.Content = "";
            this.fieldid.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fieldid.FocusBackgroundColor = System.Drawing.Color.White;
            this.fieldid.FocusImageTint = System.Drawing.Color.White;
            this.fieldid.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.fieldid.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fieldid.ForeColor = System.Drawing.Color.Black;
            this.fieldid.Image = null;
            this.fieldid.ImageExpand = new System.Drawing.Point(0, 0);
            this.fieldid.ImageOffset = new System.Drawing.Point(0, 0);
            this.fieldid.Location = new System.Drawing.Point(64, 143);
            this.fieldid.Margin = new System.Windows.Forms.Padding(4);
            this.fieldid.Multiline = false;
            this.fieldid.Name = "fieldid";
            this.fieldid.NormalImageTint = System.Drawing.Color.White;
            this.fieldid.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.fieldid.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.fieldid.PasswordChar = false;
            this.fieldid.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.fieldid.PlaceholderText = "";
            this.fieldid.Rounding = new System.Windows.Forms.Padding(8);
            this.fieldid.Size = new System.Drawing.Size(226, 36);
            this.fieldid.TabIndex = 0;
            this.fieldid.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.fieldid, "Enter Field ID");
            this.fieldid.UnderlinedStyle = true;
            // 
            // irrigation
            // 
            this.irrigation.BackgroundColor = System.Drawing.Color.White;
            this.irrigation.Content = "";
            this.irrigation.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.irrigation.Enabled = false;
            this.irrigation.FocusBackgroundColor = System.Drawing.Color.White;
            this.irrigation.FocusImageTint = System.Drawing.Color.White;
            this.irrigation.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.irrigation.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.irrigation.ForeColor = System.Drawing.Color.Black;
            this.irrigation.Image = null;
            this.irrigation.ImageExpand = new System.Drawing.Point(0, 0);
            this.irrigation.ImageOffset = new System.Drawing.Point(0, 0);
            this.irrigation.Location = new System.Drawing.Point(672, 339);
            this.irrigation.Margin = new System.Windows.Forms.Padding(4);
            this.irrigation.Multiline = false;
            this.irrigation.Name = "irrigation";
            this.irrigation.NormalImageTint = System.Drawing.Color.White;
            this.irrigation.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.irrigation.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.irrigation.PasswordChar = false;
            this.irrigation.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.irrigation.PlaceholderText = "";
            this.irrigation.Rounding = new System.Windows.Forms.Padding(8);
            this.irrigation.Size = new System.Drawing.Size(180, 36);
            this.irrigation.TabIndex = 175;
            this.irrigation.TextOffset = new System.Drawing.Size(0, 0);
            this.irrigation.UnderlinedStyle = true;
            // 
            // dateplanted
            // 
            this.dateplanted.BackgroundColor = System.Drawing.Color.White;
            this.dateplanted.Content = "";
            this.dateplanted.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.dateplanted.Enabled = false;
            this.dateplanted.FocusBackgroundColor = System.Drawing.Color.White;
            this.dateplanted.FocusImageTint = System.Drawing.Color.White;
            this.dateplanted.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.dateplanted.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateplanted.ForeColor = System.Drawing.Color.Black;
            this.dateplanted.Image = null;
            this.dateplanted.ImageExpand = new System.Drawing.Point(0, 0);
            this.dateplanted.ImageOffset = new System.Drawing.Point(0, 0);
            this.dateplanted.Location = new System.Drawing.Point(682, 244);
            this.dateplanted.Margin = new System.Windows.Forms.Padding(4);
            this.dateplanted.Multiline = false;
            this.dateplanted.Name = "dateplanted";
            this.dateplanted.NormalImageTint = System.Drawing.Color.White;
            this.dateplanted.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dateplanted.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.dateplanted.PasswordChar = false;
            this.dateplanted.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.dateplanted.PlaceholderText = "";
            this.dateplanted.Rounding = new System.Windows.Forms.Padding(8);
            this.dateplanted.Size = new System.Drawing.Size(170, 36);
            this.dateplanted.TabIndex = 174;
            this.dateplanted.TextOffset = new System.Drawing.Size(0, 0);
            this.dateplanted.UnderlinedStyle = true;
            // 
            // acres
            // 
            this.acres.BackgroundColor = System.Drawing.Color.White;
            this.acres.Content = "";
            this.acres.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.acres.Enabled = false;
            this.acres.FocusBackgroundColor = System.Drawing.Color.White;
            this.acres.FocusImageTint = System.Drawing.Color.White;
            this.acres.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.acres.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.acres.ForeColor = System.Drawing.Color.Black;
            this.acres.Image = null;
            this.acres.ImageExpand = new System.Drawing.Point(0, 0);
            this.acres.ImageOffset = new System.Drawing.Point(0, 0);
            this.acres.Location = new System.Drawing.Point(735, 143);
            this.acres.Margin = new System.Windows.Forms.Padding(4);
            this.acres.Multiline = false;
            this.acres.Name = "acres";
            this.acres.NormalImageTint = System.Drawing.Color.White;
            this.acres.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.acres.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.acres.PasswordChar = false;
            this.acres.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.acres.PlaceholderText = "";
            this.acres.Rounding = new System.Windows.Forms.Padding(8);
            this.acres.Size = new System.Drawing.Size(117, 36);
            this.acres.TabIndex = 173;
            this.acres.TextOffset = new System.Drawing.Size(0, 0);
            this.acres.UnderlinedStyle = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(59, 215);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(98, 25);
            this.label8.TabIndex = 172;
            this.label8.Text = "Crop Type";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(59, 114);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 25);
            this.label7.TabIndex = 171;
            this.label7.Text = "Field ID";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(667, 310);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(160, 25);
            this.label13.TabIndex = 170;
            this.label13.Text = "Irrigation needed";
            this.toolTip1.SetToolTip(this.label13, "Irrigation needed for a week from today, in Litres");
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(730, 114);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(59, 25);
            this.label14.TabIndex = 169;
            this.label14.Text = "Acres";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(62, 310);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(129, 25);
            this.label15.TabIndex = 168;
            this.label15.Text = "Current Stage";
            // 
            // exportbut
            // 
            this.exportbut.BackColor = System.Drawing.Color.Transparent;
            this.exportbut.CheckButton = false;
            this.exportbut.Checked = false;
            this.exportbut.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.exportbut.CheckedForeColor = System.Drawing.Color.White;
            this.exportbut.CheckedImageTint = System.Drawing.Color.White;
            this.exportbut.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.exportbut.Content = "Export";
            this.exportbut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exportbut.DialogResult = System.Windows.Forms.DialogResult.None;
            this.exportbut.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exportbut.ForeColor = System.Drawing.Color.White;
            this.exportbut.HoverBackground = System.Drawing.Color.Silver;
            this.exportbut.HoverForeColor = System.Drawing.Color.Black;
            this.exportbut.HoverImageTint = System.Drawing.Color.White;
            this.exportbut.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.exportbut.Image = null;
            this.exportbut.ImageAutoCenter = false;
            this.exportbut.ImageExpand = new System.Drawing.Point(0, 0);
            this.exportbut.ImageOffset = new System.Drawing.Point(0, 0);
            this.exportbut.Location = new System.Drawing.Point(64, 430);
            this.exportbut.Name = "exportbut";
            this.exportbut.NormalBackground = System.Drawing.Color.Black;
            this.exportbut.NormalForeColor = System.Drawing.Color.White;
            this.exportbut.NormalImageTint = System.Drawing.Color.White;
            this.exportbut.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.exportbut.OutlineThickness = 1F;
            this.exportbut.PressedBackground = System.Drawing.Color.White;
            this.exportbut.PressedForeColor = System.Drawing.Color.Black;
            this.exportbut.PressedImageTint = System.Drawing.Color.Black;
            this.exportbut.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.exportbut.Rounding = new System.Windows.Forms.Padding(12);
            this.exportbut.Size = new System.Drawing.Size(215, 40);
            this.exportbut.TabIndex = 190;
            this.exportbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.exportbut.TextOffset = new System.Drawing.Point(0, -2);
            this.toolTip1.SetToolTip(this.exportbut, "Export Data as a PDF");
            this.exportbut.Click += new System.EventHandler(this.exportbut_Click);
            // 
            // avgtemp
            // 
            this.avgtemp.BackgroundColor = System.Drawing.Color.White;
            this.avgtemp.Content = "";
            this.avgtemp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.avgtemp.Enabled = false;
            this.avgtemp.FocusBackgroundColor = System.Drawing.Color.White;
            this.avgtemp.FocusImageTint = System.Drawing.Color.White;
            this.avgtemp.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.avgtemp.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.avgtemp.ForeColor = System.Drawing.Color.Black;
            this.avgtemp.Image = null;
            this.avgtemp.ImageExpand = new System.Drawing.Point(0, 0);
            this.avgtemp.ImageOffset = new System.Drawing.Point(0, 0);
            this.avgtemp.Location = new System.Drawing.Point(311, 339);
            this.avgtemp.Margin = new System.Windows.Forms.Padding(4);
            this.avgtemp.Multiline = false;
            this.avgtemp.Name = "avgtemp";
            this.avgtemp.NormalImageTint = System.Drawing.Color.White;
            this.avgtemp.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.avgtemp.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.avgtemp.PasswordChar = false;
            this.avgtemp.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.avgtemp.PlaceholderText = "";
            this.avgtemp.Rounding = new System.Windows.Forms.Padding(8);
            this.avgtemp.Size = new System.Drawing.Size(138, 36);
            this.avgtemp.TabIndex = 192;
            this.avgtemp.TextOffset = new System.Drawing.Size(0, 0);
            this.avgtemp.UnderlinedStyle = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(306, 310);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(134, 25);
            this.label4.TabIndex = 191;
            this.label4.Text = "Average Temp";
            this.toolTip1.SetToolTip(this.label4, "Average Temperature for a week from today");
            // 
            // Irrigation_Manager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 530);
            this.Controls.Add(this.avgtemp);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.exportbut);
            this.Controls.Add(this.avgrain);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.stage);
            this.Controls.Add(this.croptype);
            this.Controls.Add(this.soiltype);
            this.Controls.Add(this.exitbut);
            this.Controls.Add(this.clearbut);
            this.Controls.Add(this.searchbut);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.name);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fieldid);
            this.Controls.Add(this.irrigation);
            this.Controls.Add(this.dateplanted);
            this.Controls.Add(this.acres);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.panel1);
            this.Name = "Irrigation_Manager";
            this.Text = "Irrigation Manager";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox logo;
        private CuoreUI.Controls.cuiTextBox avgrain;
        private System.Windows.Forms.Label label3;
        private CuoreUI.Controls.cuiTextBox stage;
        private CuoreUI.Controls.cuiTextBox croptype;
        private CuoreUI.Controls.cuiTextBox soiltype;
        private CuoreUI.Controls.cuiButton exitbut;
        private CuoreUI.Controls.cuiButton clearbut;
        private CuoreUI.Controls.cuiButton searchbut;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label2;
        private CuoreUI.Controls.cuiTextBox name;
        private System.Windows.Forms.Label label1;
        private CuoreUI.Controls.cuiTextBox fieldid;
        private CuoreUI.Controls.cuiTextBox irrigation;
        private CuoreUI.Controls.cuiTextBox dateplanted;
        private CuoreUI.Controls.cuiTextBox acres;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private CuoreUI.Controls.cuiButton exportbut;
        private CuoreUI.Controls.cuiTextBox avgtemp;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}