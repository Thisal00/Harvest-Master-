namespace Harvest_Master
{
    partial class Harvest_Data_Editor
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
            this.adddatabutt = new CuoreUI.Controls.cuiButton();
            this.logo = new System.Windows.Forms.PictureBox();
            this.editdatabutt = new CuoreUI.Controls.cuiButton();
            this.season = new CuoreUI.Controls.cuiComboBox();
            this.fieldid = new CuoreUI.Controls.cuiTextBox();
            this.year = new CuoreUI.Controls.cuiTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.harvest = new CuoreUI.Controls.cuiTextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.cost = new CuoreUI.Controls.cuiTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.kgprice = new CuoreUI.Controls.cuiTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.exitbut = new CuoreUI.Controls.cuiButton();
            this.clearbut = new CuoreUI.Controls.cuiButton();
            this.savebut = new CuoreUI.Controls.cuiButton();
            this.searchbut = new CuoreUI.Controls.cuiButton();
            this.updbutt = new CuoreUI.Controls.cuiButton();
            this.deletebutt = new CuoreUI.Controls.cuiButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.ForestGreen;
            this.panel1.Controls.Add(this.adddatabutt);
            this.panel1.Controls.Add(this.logo);
            this.panel1.Controls.Add(this.editdatabutt);
            this.panel1.Location = new System.Drawing.Point(-1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(697, 65);
            this.panel1.TabIndex = 177;
            // 
            // adddatabutt
            // 
            this.adddatabutt.CheckButton = false;
            this.adddatabutt.Checked = false;
            this.adddatabutt.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.adddatabutt.CheckedForeColor = System.Drawing.Color.White;
            this.adddatabutt.CheckedImageTint = System.Drawing.Color.White;
            this.adddatabutt.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.adddatabutt.Content = "Add Data";
            this.adddatabutt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.adddatabutt.DialogResult = System.Windows.Forms.DialogResult.None;
            this.adddatabutt.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adddatabutt.ForeColor = System.Drawing.Color.White;
            this.adddatabutt.HoverBackground = System.Drawing.Color.DarkGreen;
            this.adddatabutt.HoverForeColor = System.Drawing.Color.White;
            this.adddatabutt.HoverImageTint = System.Drawing.Color.White;
            this.adddatabutt.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.adddatabutt.Image = global::Harvest_Master.Properties.Resources.add_new;
            this.adddatabutt.ImageAutoCenter = false;
            this.adddatabutt.ImageExpand = new System.Drawing.Point(4, 4);
            this.adddatabutt.ImageOffset = new System.Drawing.Point(20, 0);
            this.adddatabutt.Location = new System.Drawing.Point(496, 8);
            this.adddatabutt.Name = "adddatabutt";
            this.adddatabutt.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.adddatabutt.NormalForeColor = System.Drawing.Color.White;
            this.adddatabutt.NormalImageTint = System.Drawing.Color.White;
            this.adddatabutt.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.adddatabutt.OutlineThickness = 1F;
            this.adddatabutt.PressedBackground = System.Drawing.Color.White;
            this.adddatabutt.PressedForeColor = System.Drawing.Color.Black;
            this.adddatabutt.PressedImageTint = System.Drawing.Color.Black;
            this.adddatabutt.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.adddatabutt.Rounding = new System.Windows.Forms.Padding(12);
            this.adddatabutt.Size = new System.Drawing.Size(182, 49);
            this.adddatabutt.TabIndex = 178;
            this.adddatabutt.TextAlignment = System.Drawing.StringAlignment.Near;
            this.adddatabutt.TextOffset = new System.Drawing.Point(30, -1);
            this.adddatabutt.Click += new System.EventHandler(this.adddatabutt_Click);
            // 
            // logo
            // 
            this.logo.Image = global::Harvest_Master.Properties.Resources.logo1;
            this.logo.Location = new System.Drawing.Point(8, 6);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(134, 54);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 133;
            this.logo.TabStop = false;
            // 
            // editdatabutt
            // 
            this.editdatabutt.CheckButton = false;
            this.editdatabutt.Checked = false;
            this.editdatabutt.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.editdatabutt.CheckedForeColor = System.Drawing.Color.White;
            this.editdatabutt.CheckedImageTint = System.Drawing.Color.White;
            this.editdatabutt.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.editdatabutt.Content = "Edit Data";
            this.editdatabutt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.editdatabutt.DialogResult = System.Windows.Forms.DialogResult.None;
            this.editdatabutt.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editdatabutt.ForeColor = System.Drawing.Color.White;
            this.editdatabutt.HoverBackground = System.Drawing.Color.DarkGreen;
            this.editdatabutt.HoverForeColor = System.Drawing.Color.White;
            this.editdatabutt.HoverImageTint = System.Drawing.Color.White;
            this.editdatabutt.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.editdatabutt.Image = global::Harvest_Master.Properties.Resources.edit;
            this.editdatabutt.ImageAutoCenter = false;
            this.editdatabutt.ImageExpand = new System.Drawing.Point(4, 4);
            this.editdatabutt.ImageOffset = new System.Drawing.Point(20, 0);
            this.editdatabutt.Location = new System.Drawing.Point(496, 8);
            this.editdatabutt.Name = "editdatabutt";
            this.editdatabutt.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.editdatabutt.NormalForeColor = System.Drawing.Color.White;
            this.editdatabutt.NormalImageTint = System.Drawing.Color.White;
            this.editdatabutt.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.editdatabutt.OutlineThickness = 1F;
            this.editdatabutt.PressedBackground = System.Drawing.Color.White;
            this.editdatabutt.PressedForeColor = System.Drawing.Color.Black;
            this.editdatabutt.PressedImageTint = System.Drawing.Color.Black;
            this.editdatabutt.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.editdatabutt.Rounding = new System.Windows.Forms.Padding(12);
            this.editdatabutt.Size = new System.Drawing.Size(182, 49);
            this.editdatabutt.TabIndex = 179;
            this.editdatabutt.TextAlignment = System.Drawing.StringAlignment.Near;
            this.editdatabutt.TextOffset = new System.Drawing.Point(30, -1);
            this.editdatabutt.Click += new System.EventHandler(this.editdatabutt_Click);
            // 
            // season
            // 
            this.season.AutoScroll = true;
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
            this.season.Location = new System.Drawing.Point(462, 142);
            this.season.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.season.Name = "season";
            this.season.NoSelectionDropdownText = "Empty";
            this.season.NoSelectionText = "Not Selected";
            this.season.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.season.OutlineThickness = 1F;
            this.season.Rounding = 8;
            this.season.Size = new System.Drawing.Size(160, 36);
            this.season.TabIndex = 183;
            this.toolTip1.SetToolTip(this.season, "Select Season");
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
            this.fieldid.Location = new System.Drawing.Point(69, 142);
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
            this.fieldid.Size = new System.Drawing.Size(160, 36);
            this.fieldid.TabIndex = 0;
            this.fieldid.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.fieldid, "Enter Field ID");
            this.fieldid.UnderlinedStyle = true;
            // 
            // year
            // 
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
            this.year.Location = new System.Drawing.Point(265, 142);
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
            this.year.Size = new System.Drawing.Size(160, 36);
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
            this.label9.Location = new System.Drawing.Point(260, 113);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(48, 25);
            this.label9.TabIndex = 180;
            this.label9.Text = "Year";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(64, 113);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 25);
            this.label7.TabIndex = 179;
            this.label7.Text = "Field ID";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(457, 114);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(72, 25);
            this.label12.TabIndex = 178;
            this.label12.Text = "Season";
            // 
            // harvest
            // 
            this.harvest.BackgroundColor = System.Drawing.Color.White;
            this.harvest.Content = "";
            this.harvest.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.harvest.FocusBackgroundColor = System.Drawing.Color.White;
            this.harvest.FocusImageTint = System.Drawing.Color.White;
            this.harvest.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.harvest.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.harvest.ForeColor = System.Drawing.Color.Black;
            this.harvest.Image = null;
            this.harvest.ImageExpand = new System.Drawing.Point(0, 0);
            this.harvest.ImageOffset = new System.Drawing.Point(0, 0);
            this.harvest.Location = new System.Drawing.Point(69, 244);
            this.harvest.Margin = new System.Windows.Forms.Padding(4);
            this.harvest.Multiline = false;
            this.harvest.Name = "harvest";
            this.harvest.NormalImageTint = System.Drawing.Color.White;
            this.harvest.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.harvest.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.harvest.PasswordChar = false;
            this.harvest.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.harvest.PlaceholderText = "";
            this.harvest.Rounding = new System.Windows.Forms.Padding(8);
            this.harvest.Size = new System.Drawing.Size(160, 36);
            this.harvest.TabIndex = 2;
            this.harvest.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.harvest, "Enter the total harvest in kg\r\nex :- 2000");
            this.harvest.UnderlinedStyle = true;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(64, 215);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(126, 25);
            this.label15.TabIndex = 184;
            this.label15.Text = "Total Harvest";
            // 
            // cost
            // 
            this.cost.BackgroundColor = System.Drawing.Color.White;
            this.cost.Content = "";
            this.cost.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.cost.FocusBackgroundColor = System.Drawing.Color.White;
            this.cost.FocusImageTint = System.Drawing.Color.White;
            this.cost.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.cost.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cost.ForeColor = System.Drawing.Color.Black;
            this.cost.Image = null;
            this.cost.ImageExpand = new System.Drawing.Point(0, 0);
            this.cost.ImageOffset = new System.Drawing.Point(0, 0);
            this.cost.Location = new System.Drawing.Point(265, 244);
            this.cost.Margin = new System.Windows.Forms.Padding(4);
            this.cost.Multiline = false;
            this.cost.Name = "cost";
            this.cost.NormalImageTint = System.Drawing.Color.White;
            this.cost.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cost.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.cost.PasswordChar = false;
            this.cost.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.cost.PlaceholderText = "";
            this.cost.Rounding = new System.Windows.Forms.Padding(8);
            this.cost.Size = new System.Drawing.Size(160, 36);
            this.cost.TabIndex = 3;
            this.cost.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.cost, "Enter the total cost in LKR\r\nex :- 100000");
            this.cost.UnderlinedStyle = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(260, 215);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 25);
            this.label5.TabIndex = 186;
            this.label5.Text = "Total Cost";
            // 
            // kgprice
            // 
            this.kgprice.BackgroundColor = System.Drawing.Color.White;
            this.kgprice.Content = "";
            this.kgprice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.kgprice.FocusBackgroundColor = System.Drawing.Color.White;
            this.kgprice.FocusImageTint = System.Drawing.Color.White;
            this.kgprice.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.kgprice.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kgprice.ForeColor = System.Drawing.Color.Black;
            this.kgprice.Image = null;
            this.kgprice.ImageExpand = new System.Drawing.Point(0, 0);
            this.kgprice.ImageOffset = new System.Drawing.Point(0, 0);
            this.kgprice.Location = new System.Drawing.Point(462, 244);
            this.kgprice.Margin = new System.Windows.Forms.Padding(4);
            this.kgprice.Multiline = false;
            this.kgprice.Name = "kgprice";
            this.kgprice.NormalImageTint = System.Drawing.Color.White;
            this.kgprice.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.kgprice.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.kgprice.PasswordChar = false;
            this.kgprice.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.kgprice.PlaceholderText = "";
            this.kgprice.Rounding = new System.Windows.Forms.Padding(8);
            this.kgprice.Size = new System.Drawing.Size(160, 36);
            this.kgprice.TabIndex = 4;
            this.kgprice.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.kgprice, "Enter the price of one Kg in LKR\r\nex :- 220");
            this.kgprice.UnderlinedStyle = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(457, 215);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 25);
            this.label3.TabIndex = 188;
            this.label3.Text = "Price/Kg";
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
            this.exitbut.Location = new System.Drawing.Point(456, 344);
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
            this.exitbut.Size = new System.Drawing.Size(152, 40);
            this.exitbut.TabIndex = 192;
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
            this.clearbut.Location = new System.Drawing.Point(273, 344);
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
            this.clearbut.Size = new System.Drawing.Size(160, 40);
            this.clearbut.TabIndex = 191;
            this.clearbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.clearbut.TextOffset = new System.Drawing.Point(0, -2);
            this.clearbut.Click += new System.EventHandler(this.clearbut_Click);
            // 
            // savebut
            // 
            this.savebut.BackColor = System.Drawing.Color.Transparent;
            this.savebut.CheckButton = false;
            this.savebut.Checked = false;
            this.savebut.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.savebut.CheckedForeColor = System.Drawing.Color.White;
            this.savebut.CheckedImageTint = System.Drawing.Color.White;
            this.savebut.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.savebut.Content = "Save";
            this.savebut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.savebut.DialogResult = System.Windows.Forms.DialogResult.None;
            this.savebut.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savebut.ForeColor = System.Drawing.Color.White;
            this.savebut.HoverBackground = System.Drawing.Color.DarkGreen;
            this.savebut.HoverForeColor = System.Drawing.Color.White;
            this.savebut.HoverImageTint = System.Drawing.Color.White;
            this.savebut.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.savebut.Image = null;
            this.savebut.ImageAutoCenter = false;
            this.savebut.ImageExpand = new System.Drawing.Point(0, 0);
            this.savebut.ImageOffset = new System.Drawing.Point(0, 0);
            this.savebut.Location = new System.Drawing.Point(87, 344);
            this.savebut.Name = "savebut";
            this.savebut.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.savebut.NormalForeColor = System.Drawing.Color.White;
            this.savebut.NormalImageTint = System.Drawing.Color.White;
            this.savebut.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.savebut.OutlineThickness = 1F;
            this.savebut.PressedBackground = System.Drawing.Color.White;
            this.savebut.PressedForeColor = System.Drawing.Color.Black;
            this.savebut.PressedImageTint = System.Drawing.Color.Black;
            this.savebut.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.savebut.Rounding = new System.Windows.Forms.Padding(12);
            this.savebut.Size = new System.Drawing.Size(160, 40);
            this.savebut.TabIndex = 190;
            this.savebut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.savebut.TextOffset = new System.Drawing.Point(0, -2);
            this.savebut.Click += new System.EventHandler(this.savebut_Click);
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
            this.searchbut.Location = new System.Drawing.Point(624, 142);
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
            this.searchbut.TabIndex = 193;
            this.searchbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.searchbut.TextOffset = new System.Drawing.Point(0, 0);
            this.searchbut.Click += new System.EventHandler(this.searchbut_Click);
            // 
            // updbutt
            // 
            this.updbutt.BackColor = System.Drawing.Color.Transparent;
            this.updbutt.CheckButton = false;
            this.updbutt.Checked = false;
            this.updbutt.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.updbutt.CheckedForeColor = System.Drawing.Color.White;
            this.updbutt.CheckedImageTint = System.Drawing.Color.White;
            this.updbutt.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.updbutt.Content = "Update";
            this.updbutt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.updbutt.DialogResult = System.Windows.Forms.DialogResult.None;
            this.updbutt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updbutt.ForeColor = System.Drawing.Color.White;
            this.updbutt.HoverBackground = System.Drawing.Color.DarkGreen;
            this.updbutt.HoverForeColor = System.Drawing.Color.White;
            this.updbutt.HoverImageTint = System.Drawing.Color.White;
            this.updbutt.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.updbutt.Image = null;
            this.updbutt.ImageAutoCenter = false;
            this.updbutt.ImageExpand = new System.Drawing.Point(0, 0);
            this.updbutt.ImageOffset = new System.Drawing.Point(0, 0);
            this.updbutt.Location = new System.Drawing.Point(87, 344);
            this.updbutt.Name = "updbutt";
            this.updbutt.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.updbutt.NormalForeColor = System.Drawing.Color.White;
            this.updbutt.NormalImageTint = System.Drawing.Color.White;
            this.updbutt.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.updbutt.OutlineThickness = 1F;
            this.updbutt.PressedBackground = System.Drawing.Color.White;
            this.updbutt.PressedForeColor = System.Drawing.Color.Black;
            this.updbutt.PressedImageTint = System.Drawing.Color.Black;
            this.updbutt.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.updbutt.Rounding = new System.Windows.Forms.Padding(12);
            this.updbutt.Size = new System.Drawing.Size(160, 40);
            this.updbutt.TabIndex = 194;
            this.updbutt.TextAlignment = System.Drawing.StringAlignment.Center;
            this.updbutt.TextOffset = new System.Drawing.Point(0, -2);
            this.updbutt.Click += new System.EventHandler(this.updbutt_Click);
            // 
            // deletebutt
            // 
            this.deletebutt.BackColor = System.Drawing.Color.Transparent;
            this.deletebutt.CheckButton = false;
            this.deletebutt.Checked = false;
            this.deletebutt.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.deletebutt.CheckedForeColor = System.Drawing.Color.White;
            this.deletebutt.CheckedImageTint = System.Drawing.Color.White;
            this.deletebutt.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.deletebutt.Content = "Delete";
            this.deletebutt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deletebutt.DialogResult = System.Windows.Forms.DialogResult.None;
            this.deletebutt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deletebutt.ForeColor = System.Drawing.Color.White;
            this.deletebutt.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(64)))), ((int)(((byte)(4)))));
            this.deletebutt.HoverForeColor = System.Drawing.Color.White;
            this.deletebutt.HoverImageTint = System.Drawing.Color.White;
            this.deletebutt.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.deletebutt.Image = null;
            this.deletebutt.ImageAutoCenter = false;
            this.deletebutt.ImageExpand = new System.Drawing.Point(0, 0);
            this.deletebutt.ImageOffset = new System.Drawing.Point(0, 0);
            this.deletebutt.Location = new System.Drawing.Point(273, 344);
            this.deletebutt.Name = "deletebutt";
            this.deletebutt.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.deletebutt.NormalForeColor = System.Drawing.Color.White;
            this.deletebutt.NormalImageTint = System.Drawing.Color.White;
            this.deletebutt.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.deletebutt.OutlineThickness = 1F;
            this.deletebutt.PressedBackground = System.Drawing.Color.White;
            this.deletebutt.PressedForeColor = System.Drawing.Color.Black;
            this.deletebutt.PressedImageTint = System.Drawing.Color.Black;
            this.deletebutt.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.deletebutt.Rounding = new System.Windows.Forms.Padding(12);
            this.deletebutt.Size = new System.Drawing.Size(160, 40);
            this.deletebutt.TabIndex = 195;
            this.deletebutt.TextAlignment = System.Drawing.StringAlignment.Center;
            this.deletebutt.TextOffset = new System.Drawing.Point(0, -2);
            this.deletebutt.Click += new System.EventHandler(this.deletebutt_Click);
            // 
            // Harvest_Data_Editor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 450);
            this.Controls.Add(this.deletebutt);
            this.Controls.Add(this.updbutt);
            this.Controls.Add(this.searchbut);
            this.Controls.Add(this.exitbut);
            this.Controls.Add(this.clearbut);
            this.Controls.Add(this.savebut);
            this.Controls.Add(this.kgprice);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cost);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.harvest);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.season);
            this.Controls.Add(this.fieldid);
            this.Controls.Add(this.year);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.panel1);
            this.Name = "Harvest_Data_Editor";
            this.Text = "Harvest Data Editor";
            this.Load += new System.EventHandler(this.Harvest_Data_Editor_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private CuoreUI.Controls.cuiButton adddatabutt;
        private System.Windows.Forms.PictureBox logo;
        private CuoreUI.Controls.cuiComboBox season;
        private CuoreUI.Controls.cuiTextBox fieldid;
        private CuoreUI.Controls.cuiTextBox year;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label12;
        private CuoreUI.Controls.cuiTextBox harvest;
        private System.Windows.Forms.Label label15;
        private CuoreUI.Controls.cuiTextBox cost;
        private System.Windows.Forms.Label label5;
        private CuoreUI.Controls.cuiTextBox kgprice;
        private System.Windows.Forms.Label label3;
        private CuoreUI.Controls.cuiButton exitbut;
        private CuoreUI.Controls.cuiButton clearbut;
        private CuoreUI.Controls.cuiButton savebut;
        private CuoreUI.Controls.cuiButton searchbut;
        private CuoreUI.Controls.cuiButton editdatabutt;
        private CuoreUI.Controls.cuiButton updbutt;
        private CuoreUI.Controls.cuiButton deletebutt;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}