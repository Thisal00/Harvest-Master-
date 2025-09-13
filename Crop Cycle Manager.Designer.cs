namespace Harvest_Master
{
    partial class Crop_Cycle_Manager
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
            this.addnewbutt = new CuoreUI.Controls.cuiButton();
            this.editbutt = new CuoreUI.Controls.cuiButton();
            this.logo = new System.Windows.Forms.PictureBox();
            this.fieldid = new CuoreUI.Controls.cuiTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.year = new CuoreUI.Controls.cuiTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.acres = new CuoreUI.Controls.cuiTextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.season = new CuoreUI.Controls.cuiComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.croptype = new System.Windows.Forms.ComboBox();
            this.dateplanted = new CuoreUI.Controls.cuiCalendarDatePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.delbut = new CuoreUI.Controls.cuiButton();
            this.clearbut = new CuoreUI.Controls.cuiButton();
            this.updbut = new CuoreUI.Controls.cuiButton();
            this.exitbut = new CuoreUI.Controls.cuiButton();
            this.addbutt = new CuoreUI.Controls.cuiButton();
            this.stage = new CuoreUI.Controls.cuiTextBox();
            this.dayssince = new CuoreUI.Controls.cuiTextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.exportbut = new CuoreUI.Controls.cuiButton();
            this.searchbut = new CuoreUI.Controls.cuiButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.ForestGreen;
            this.panel8.Controls.Add(this.addnewbutt);
            this.panel8.Controls.Add(this.editbutt);
            this.panel8.Controls.Add(this.logo);
            this.panel8.Location = new System.Drawing.Point(-1, -1);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(778, 72);
            this.panel8.TabIndex = 3;
            // 
            // addnewbutt
            // 
            this.addnewbutt.CheckButton = false;
            this.addnewbutt.Checked = false;
            this.addnewbutt.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.addnewbutt.CheckedForeColor = System.Drawing.Color.White;
            this.addnewbutt.CheckedImageTint = System.Drawing.Color.White;
            this.addnewbutt.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.addnewbutt.Content = "Add New Cycle";
            this.addnewbutt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addnewbutt.DialogResult = System.Windows.Forms.DialogResult.None;
            this.addnewbutt.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addnewbutt.ForeColor = System.Drawing.Color.White;
            this.addnewbutt.HoverBackground = System.Drawing.Color.DarkGreen;
            this.addnewbutt.HoverForeColor = System.Drawing.Color.White;
            this.addnewbutt.HoverImageTint = System.Drawing.Color.White;
            this.addnewbutt.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.addnewbutt.Image = global::Harvest_Master.Properties.Resources.add_new;
            this.addnewbutt.ImageAutoCenter = false;
            this.addnewbutt.ImageExpand = new System.Drawing.Point(4, 4);
            this.addnewbutt.ImageOffset = new System.Drawing.Point(20, 0);
            this.addnewbutt.Location = new System.Drawing.Point(492, 13);
            this.addnewbutt.Name = "addnewbutt";
            this.addnewbutt.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.addnewbutt.NormalForeColor = System.Drawing.Color.White;
            this.addnewbutt.NormalImageTint = System.Drawing.Color.White;
            this.addnewbutt.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.addnewbutt.OutlineThickness = 1F;
            this.addnewbutt.PressedBackground = System.Drawing.Color.White;
            this.addnewbutt.PressedForeColor = System.Drawing.Color.Black;
            this.addnewbutt.PressedImageTint = System.Drawing.Color.Black;
            this.addnewbutt.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.addnewbutt.Rounding = new System.Windows.Forms.Padding(12);
            this.addnewbutt.Size = new System.Drawing.Size(223, 49);
            this.addnewbutt.TabIndex = 131;
            this.addnewbutt.TextAlignment = System.Drawing.StringAlignment.Near;
            this.addnewbutt.TextOffset = new System.Drawing.Point(30, -1);
            this.addnewbutt.Click += new System.EventHandler(this.addnewbutt_Click);
            // 
            // editbutt
            // 
            this.editbutt.CheckButton = false;
            this.editbutt.Checked = false;
            this.editbutt.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.editbutt.CheckedForeColor = System.Drawing.Color.White;
            this.editbutt.CheckedImageTint = System.Drawing.Color.White;
            this.editbutt.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.editbutt.Content = "Edit Crop Cycle";
            this.editbutt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.editbutt.DialogResult = System.Windows.Forms.DialogResult.None;
            this.editbutt.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editbutt.ForeColor = System.Drawing.Color.White;
            this.editbutt.HoverBackground = System.Drawing.Color.DarkGreen;
            this.editbutt.HoverForeColor = System.Drawing.Color.White;
            this.editbutt.HoverImageTint = System.Drawing.Color.White;
            this.editbutt.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.editbutt.Image = global::Harvest_Master.Properties.Resources.edit;
            this.editbutt.ImageAutoCenter = false;
            this.editbutt.ImageExpand = new System.Drawing.Point(4, 4);
            this.editbutt.ImageOffset = new System.Drawing.Point(20, 0);
            this.editbutt.Location = new System.Drawing.Point(492, 13);
            this.editbutt.Name = "editbutt";
            this.editbutt.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.editbutt.NormalForeColor = System.Drawing.Color.White;
            this.editbutt.NormalImageTint = System.Drawing.Color.White;
            this.editbutt.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.editbutt.OutlineThickness = 1F;
            this.editbutt.PressedBackground = System.Drawing.Color.White;
            this.editbutt.PressedForeColor = System.Drawing.Color.Black;
            this.editbutt.PressedImageTint = System.Drawing.Color.Black;
            this.editbutt.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.editbutt.Rounding = new System.Windows.Forms.Padding(12);
            this.editbutt.Size = new System.Drawing.Size(223, 49);
            this.editbutt.TabIndex = 130;
            this.editbutt.TextAlignment = System.Drawing.StringAlignment.Near;
            this.editbutt.TextOffset = new System.Drawing.Point(30, -1);
            this.editbutt.Click += new System.EventHandler(this.editbutt_Click);
            // 
            // logo
            // 
            this.logo.Image = global::Harvest_Master.Properties.Resources.logo1;
            this.logo.Location = new System.Drawing.Point(9, 9);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(114, 54);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 85;
            this.logo.TabStop = false;
            // 
            // fieldid
            // 
            this.fieldid.BackColor = System.Drawing.Color.Transparent;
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
            this.fieldid.Location = new System.Drawing.Point(50, 145);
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
            this.fieldid.Size = new System.Drawing.Size(169, 36);
            this.fieldid.TabIndex = 0;
            this.fieldid.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.fieldid, "Enter Field ID");
            this.fieldid.UnderlinedStyle = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(46, 116);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 25);
            this.label6.TabIndex = 128;
            this.label6.Text = "Field ID";
            // 
            // year
            // 
            this.year.BackColor = System.Drawing.Color.Transparent;
            this.year.BackgroundColor = System.Drawing.Color.White;
            this.year.Content = "";
            this.year.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.year.FocusBackgroundColor = System.Drawing.Color.White;
            this.year.FocusImageTint = System.Drawing.Color.White;
            this.year.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.year.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.year.ForeColor = System.Drawing.Color.Black;
            this.year.Image = null;
            this.year.ImageExpand = new System.Drawing.Point(0, 0);
            this.year.ImageOffset = new System.Drawing.Point(0, 0);
            this.year.Location = new System.Drawing.Point(283, 145);
            this.year.Margin = new System.Windows.Forms.Padding(4);
            this.year.Multiline = false;
            this.year.Name = "year";
            this.year.NormalImageTint = System.Drawing.Color.White;
            this.year.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.year.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.year.PasswordChar = false;
            this.year.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.year.PlaceholderText = "";
            this.year.Rounding = new System.Windows.Forms.Padding(8);
            this.year.Size = new System.Drawing.Size(164, 36);
            this.year.TabIndex = 1;
            this.year.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.year, "Enter Year\r\nex :- 2025");
            this.year.UnderlinedStyle = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(278, 116);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(48, 25);
            this.label9.TabIndex = 133;
            this.label9.Text = "Year";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(499, 116);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(72, 25);
            this.label12.TabIndex = 132;
            this.label12.Text = "Season";
            // 
            // acres
            // 
            this.acres.BackColor = System.Drawing.Color.Transparent;
            this.acres.BackgroundColor = System.Drawing.Color.White;
            this.acres.Content = "";
            this.acres.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.acres.FocusBackgroundColor = System.Drawing.Color.White;
            this.acres.FocusImageTint = System.Drawing.Color.White;
            this.acres.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.acres.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.acres.ForeColor = System.Drawing.Color.Black;
            this.acres.Image = null;
            this.acres.ImageExpand = new System.Drawing.Point(0, 0);
            this.acres.ImageOffset = new System.Drawing.Point(0, 0);
            this.acres.Location = new System.Drawing.Point(51, 248);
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
            this.acres.Size = new System.Drawing.Size(168, 36);
            this.acres.TabIndex = 2;
            this.acres.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.acres, "Enter Acres\r\nex :- 20.5");
            this.acres.UnderlinedStyle = true;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(46, 219);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(59, 25);
            this.label14.TabIndex = 136;
            this.label14.Text = "Acres";
            // 
            // season
            // 
            this.season.AutoScroll = true;
            this.season.BackColor = System.Drawing.Color.Transparent;
            this.season.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.season.ButtonCursor = System.Windows.Forms.Cursors.Arrow;
            this.season.ButtonHoverBackground = System.Drawing.Color.ForestGreen;
            this.season.ButtonHoverOutline = System.Drawing.Color.Empty;
            this.season.ButtonNormalBackground = System.Drawing.Color.MediumSeaGreen;
            this.season.ButtonNormalOutline = System.Drawing.Color.Empty;
            this.season.ButtonPressedBackground = System.Drawing.Color.DarkGreen;
            this.season.ButtonPressedOutline = System.Drawing.Color.Empty;
            this.season.DropDownBackgroundColor = System.Drawing.Color.White;
            this.season.DropDownOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.season.ExpandArrowColor = System.Drawing.Color.Gray;
            this.season.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.season.ForeColor = System.Drawing.Color.Black;
            this.season.Items = new string[] {
        "Yala",
        "Maha"};
            this.season.Location = new System.Drawing.Point(504, 145);
            this.season.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.season.Name = "season";
            this.season.NoSelectionDropdownText = "Empty";
            this.season.NoSelectionText = "Not Selected";
            this.season.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.season.OutlineThickness = 1F;
            this.season.Rounding = 8;
            this.season.Size = new System.Drawing.Size(169, 36);
            this.season.TabIndex = 138;
            this.toolTip1.SetToolTip(this.season, "Select Season");
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(278, 219);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(98, 25);
            this.label8.TabIndex = 140;
            this.label8.Text = "Crop Type";
            // 
            // croptype
            // 
            this.croptype.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.croptype.FormattingEnabled = true;
            this.croptype.Location = new System.Drawing.Point(283, 248);
            this.croptype.Name = "croptype";
            this.croptype.Size = new System.Drawing.Size(164, 33);
            this.croptype.TabIndex = 139;
            this.toolTip1.SetToolTip(this.croptype, "Select Crop Type");
            // 
            // dateplanted
            // 
            this.dateplanted.BackColor = System.Drawing.Color.Transparent;
            this.dateplanted.Content = new System.DateTime(2025, 8, 11, 0, 0, 0, 0);
            this.dateplanted.EnableThemeChangeButton = true;
            this.dateplanted.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateplanted.ForeColor = System.Drawing.Color.Black;
            this.dateplanted.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dateplanted.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dateplanted.Icon = null;
            this.dateplanted.IconTint = System.Drawing.Color.Black;
            this.dateplanted.Location = new System.Drawing.Point(504, 248);
            this.dateplanted.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dateplanted.Name = "dateplanted";
            this.dateplanted.NormalBackground = System.Drawing.Color.White;
            this.dateplanted.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dateplanted.OutlineThickness = 1F;
            this.dateplanted.PickerPosition = CuoreUI.Controls.cuiCalendarDatePicker.Position.Bottom;
            this.dateplanted.PressedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dateplanted.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dateplanted.Rounding = 8;
            this.dateplanted.ShowIcon = true;
            this.dateplanted.Size = new System.Drawing.Size(169, 36);
            this.dateplanted.TabIndex = 141;
            this.dateplanted.Theme = CuoreUI.Controls.Forms.DatePicker.Themes.Light;
            this.toolTip1.SetToolTip(this.dateplanted, "Select Date Planted");
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(499, 217);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(122, 25);
            this.label11.TabIndex = 142;
            this.label11.Text = "Date Planted";
            // 
            // delbut
            // 
            this.delbut.BackColor = System.Drawing.Color.Transparent;
            this.delbut.CheckButton = false;
            this.delbut.Checked = false;
            this.delbut.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.delbut.CheckedForeColor = System.Drawing.Color.White;
            this.delbut.CheckedImageTint = System.Drawing.Color.White;
            this.delbut.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.delbut.Content = "Delete";
            this.delbut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.delbut.DialogResult = System.Windows.Forms.DialogResult.None;
            this.delbut.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delbut.ForeColor = System.Drawing.Color.White;
            this.delbut.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(64)))), ((int)(((byte)(4)))));
            this.delbut.HoverForeColor = System.Drawing.Color.White;
            this.delbut.HoverImageTint = System.Drawing.Color.White;
            this.delbut.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.delbut.Image = null;
            this.delbut.ImageAutoCenter = false;
            this.delbut.ImageExpand = new System.Drawing.Point(0, 0);
            this.delbut.ImageOffset = new System.Drawing.Point(0, 0);
            this.delbut.Location = new System.Drawing.Point(278, 443);
            this.delbut.Name = "delbut";
            this.delbut.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.delbut.NormalForeColor = System.Drawing.Color.White;
            this.delbut.NormalImageTint = System.Drawing.Color.White;
            this.delbut.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.delbut.OutlineThickness = 1F;
            this.delbut.PressedBackground = System.Drawing.Color.White;
            this.delbut.PressedForeColor = System.Drawing.Color.Black;
            this.delbut.PressedImageTint = System.Drawing.Color.Black;
            this.delbut.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.delbut.Rounding = new System.Windows.Forms.Padding(12);
            this.delbut.Size = new System.Drawing.Size(169, 40);
            this.delbut.TabIndex = 147;
            this.delbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.delbut.TextOffset = new System.Drawing.Point(0, -2);
            this.delbut.Click += new System.EventHandler(this.delbut_Click);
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
            this.clearbut.Location = new System.Drawing.Point(278, 443);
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
            this.clearbut.Size = new System.Drawing.Size(169, 40);
            this.clearbut.TabIndex = 146;
            this.clearbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.clearbut.TextOffset = new System.Drawing.Point(0, -2);
            this.clearbut.Click += new System.EventHandler(this.clearbut_Click);
            // 
            // updbut
            // 
            this.updbut.BackColor = System.Drawing.Color.Transparent;
            this.updbut.CheckButton = false;
            this.updbut.Checked = false;
            this.updbut.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.updbut.CheckedForeColor = System.Drawing.Color.White;
            this.updbut.CheckedImageTint = System.Drawing.Color.White;
            this.updbut.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.updbut.Content = "Update";
            this.updbut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.updbut.DialogResult = System.Windows.Forms.DialogResult.None;
            this.updbut.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updbut.ForeColor = System.Drawing.Color.White;
            this.updbut.HoverBackground = System.Drawing.Color.DarkGreen;
            this.updbut.HoverForeColor = System.Drawing.Color.White;
            this.updbut.HoverImageTint = System.Drawing.Color.White;
            this.updbut.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.updbut.Image = null;
            this.updbut.ImageAutoCenter = false;
            this.updbut.ImageExpand = new System.Drawing.Point(0, 0);
            this.updbut.ImageOffset = new System.Drawing.Point(0, 0);
            this.updbut.Location = new System.Drawing.Point(54, 443);
            this.updbut.Name = "updbut";
            this.updbut.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.updbut.NormalForeColor = System.Drawing.Color.White;
            this.updbut.NormalImageTint = System.Drawing.Color.White;
            this.updbut.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.updbut.OutlineThickness = 1F;
            this.updbut.PressedBackground = System.Drawing.Color.White;
            this.updbut.PressedForeColor = System.Drawing.Color.Black;
            this.updbut.PressedImageTint = System.Drawing.Color.Black;
            this.updbut.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.updbut.Rounding = new System.Windows.Forms.Padding(12);
            this.updbut.Size = new System.Drawing.Size(169, 40);
            this.updbut.TabIndex = 145;
            this.updbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.updbut.TextOffset = new System.Drawing.Point(0, -2);
            this.updbut.Click += new System.EventHandler(this.updbut_Click);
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
            this.exitbut.Location = new System.Drawing.Point(504, 443);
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
            this.exitbut.Size = new System.Drawing.Size(169, 40);
            this.exitbut.TabIndex = 143;
            this.exitbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.exitbut.TextOffset = new System.Drawing.Point(0, -2);
            this.exitbut.Click += new System.EventHandler(this.exitbut_Click);
            // 
            // addbutt
            // 
            this.addbutt.BackColor = System.Drawing.Color.Transparent;
            this.addbutt.CheckButton = false;
            this.addbutt.Checked = false;
            this.addbutt.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.addbutt.CheckedForeColor = System.Drawing.Color.White;
            this.addbutt.CheckedImageTint = System.Drawing.Color.White;
            this.addbutt.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.addbutt.Content = "Add";
            this.addbutt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addbutt.DialogResult = System.Windows.Forms.DialogResult.None;
            this.addbutt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addbutt.ForeColor = System.Drawing.Color.White;
            this.addbutt.HoverBackground = System.Drawing.Color.DarkGreen;
            this.addbutt.HoverForeColor = System.Drawing.Color.White;
            this.addbutt.HoverImageTint = System.Drawing.Color.White;
            this.addbutt.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.addbutt.Image = null;
            this.addbutt.ImageAutoCenter = false;
            this.addbutt.ImageExpand = new System.Drawing.Point(0, 0);
            this.addbutt.ImageOffset = new System.Drawing.Point(0, 0);
            this.addbutt.Location = new System.Drawing.Point(54, 443);
            this.addbutt.Name = "addbutt";
            this.addbutt.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.addbutt.NormalForeColor = System.Drawing.Color.White;
            this.addbutt.NormalImageTint = System.Drawing.Color.White;
            this.addbutt.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.addbutt.OutlineThickness = 1F;
            this.addbutt.PressedBackground = System.Drawing.Color.White;
            this.addbutt.PressedForeColor = System.Drawing.Color.Black;
            this.addbutt.PressedImageTint = System.Drawing.Color.Black;
            this.addbutt.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.addbutt.Rounding = new System.Windows.Forms.Padding(12);
            this.addbutt.Size = new System.Drawing.Size(169, 40);
            this.addbutt.TabIndex = 144;
            this.addbutt.TextAlignment = System.Drawing.StringAlignment.Center;
            this.addbutt.TextOffset = new System.Drawing.Point(0, -2);
            this.addbutt.Click += new System.EventHandler(this.addbutt_Click);
            // 
            // stage
            // 
            this.stage.BackColor = System.Drawing.Color.Transparent;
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
            this.stage.Location = new System.Drawing.Point(283, 348);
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
            this.stage.Size = new System.Drawing.Size(164, 36);
            this.stage.TabIndex = 151;
            this.stage.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.stage, "Current Crop Stage");
            this.stage.UnderlinedStyle = true;
            // 
            // dayssince
            // 
            this.dayssince.BackColor = System.Drawing.Color.Transparent;
            this.dayssince.BackgroundColor = System.Drawing.Color.White;
            this.dayssince.Content = "";
            this.dayssince.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.dayssince.Enabled = false;
            this.dayssince.FocusBackgroundColor = System.Drawing.Color.White;
            this.dayssince.FocusImageTint = System.Drawing.Color.White;
            this.dayssince.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.dayssince.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dayssince.ForeColor = System.Drawing.Color.Black;
            this.dayssince.Image = null;
            this.dayssince.ImageExpand = new System.Drawing.Point(0, 0);
            this.dayssince.ImageOffset = new System.Drawing.Point(0, 0);
            this.dayssince.Location = new System.Drawing.Point(51, 348);
            this.dayssince.Margin = new System.Windows.Forms.Padding(4);
            this.dayssince.Multiline = false;
            this.dayssince.Name = "dayssince";
            this.dayssince.NormalImageTint = System.Drawing.Color.White;
            this.dayssince.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dayssince.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.dayssince.PasswordChar = false;
            this.dayssince.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.dayssince.PlaceholderText = "";
            this.dayssince.Rounding = new System.Windows.Forms.Padding(8);
            this.dayssince.Size = new System.Drawing.Size(168, 36);
            this.dayssince.TabIndex = 150;
            this.dayssince.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.dayssince, "Days since the planted date");
            this.dayssince.UnderlinedStyle = true;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(278, 319);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(129, 25);
            this.label13.TabIndex = 149;
            this.label13.Text = "Current Stage";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(46, 319);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(173, 25);
            this.label15.TabIndex = 148;
            this.label15.Text = "Days Since Planted";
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
            this.exportbut.Location = new System.Drawing.Point(504, 344);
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
            this.exportbut.Size = new System.Drawing.Size(168, 40);
            this.exportbut.TabIndex = 152;
            this.exportbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.exportbut.TextOffset = new System.Drawing.Point(0, -2);
            this.toolTip1.SetToolTip(this.exportbut, "Export Data as a PDF");
            this.exportbut.Click += new System.EventHandler(this.exportbut_Click);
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
            this.searchbut.Location = new System.Drawing.Point(680, 146);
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
            this.searchbut.TabIndex = 129;
            this.searchbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.searchbut.TextOffset = new System.Drawing.Point(0, 0);
            this.searchbut.Click += new System.EventHandler(this.searchbut_Click);
            // 
            // Crop_Cycle_Manager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(736, 550);
            this.Controls.Add(this.exportbut);
            this.Controls.Add(this.stage);
            this.Controls.Add(this.dayssince);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.delbut);
            this.Controls.Add(this.clearbut);
            this.Controls.Add(this.updbut);
            this.Controls.Add(this.exitbut);
            this.Controls.Add(this.addbutt);
            this.Controls.Add(this.dateplanted);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.croptype);
            this.Controls.Add(this.season);
            this.Controls.Add(this.acres);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.year);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.searchbut);
            this.Controls.Add(this.fieldid);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.panel8);
            this.Name = "Crop_Cycle_Manager";
            this.Text = "Crop Cycle Manager";
            this.Load += new System.EventHandler(this.Crop_Cycle_Manager_Load);
            this.panel8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.PictureBox logo;
        private CuoreUI.Controls.cuiButton searchbut;
        private CuoreUI.Controls.cuiTextBox fieldid;
        private System.Windows.Forms.Label label6;
        private CuoreUI.Controls.cuiButton addnewbutt;
        private CuoreUI.Controls.cuiButton editbutt;
        private CuoreUI.Controls.cuiTextBox year;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label12;
        private CuoreUI.Controls.cuiTextBox acres;
        private System.Windows.Forms.Label label14;
        private CuoreUI.Controls.cuiComboBox season;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox croptype;
        private CuoreUI.Controls.cuiCalendarDatePicker dateplanted;
        private System.Windows.Forms.Label label11;
        private CuoreUI.Controls.cuiButton delbut;
        private CuoreUI.Controls.cuiButton clearbut;
        private CuoreUI.Controls.cuiButton updbut;
        private CuoreUI.Controls.cuiButton exitbut;
        private CuoreUI.Controls.cuiButton addbutt;
        private CuoreUI.Controls.cuiTextBox stage;
        private CuoreUI.Controls.cuiTextBox dayssince;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label15;
        private CuoreUI.Controls.cuiButton exportbut;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}