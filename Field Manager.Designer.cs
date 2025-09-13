namespace Harvest_Master
{
    partial class Field_Manager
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
            this.buttadd = new CuoreUI.Controls.cuiButton();
            this.buttmanage = new CuoreUI.Controls.cuiButton();
            this.logo = new System.Windows.Forms.PictureBox();
            this.delbut = new CuoreUI.Controls.cuiButton();
            this.clearbut = new CuoreUI.Controls.cuiButton();
            this.updbut = new CuoreUI.Controls.cuiButton();
            this.regbut = new CuoreUI.Controls.cuiButton();
            this.exitbut = new CuoreUI.Controls.cuiButton();
            this.dateregistered = new CuoreUI.Controls.cuiCalendarDatePicker();
            this.ownership = new CuoreUI.Controls.cuiComboBox();
            this.notes = new CuoreUI.Controls.cuiTextBox();
            this.acres = new CuoreUI.Controls.cuiTextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.districttxt = new CuoreUI.Controls.cuiTextBox();
            this.provincetxt = new CuoreUI.Controls.cuiTextBox();
            this.fieldid = new CuoreUI.Controls.cuiTextBox();
            this.address = new CuoreUI.Controls.cuiTextBox();
            this.assignedname = new CuoreUI.Controls.cuiTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.mapbutton = new CuoreUI.Controls.cuiButton();
            this.searchbut = new CuoreUI.Controls.cuiButton();
            this.soiltype = new System.Windows.Forms.ComboBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.ForestGreen;
            this.panel1.Controls.Add(this.buttadd);
            this.panel1.Controls.Add(this.buttmanage);
            this.panel1.Controls.Add(this.logo);
            this.panel1.Location = new System.Drawing.Point(0, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(957, 65);
            this.panel1.TabIndex = 3;
            // 
            // buttadd
            // 
            this.buttadd.CheckButton = false;
            this.buttadd.Checked = false;
            this.buttadd.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.buttadd.CheckedForeColor = System.Drawing.Color.White;
            this.buttadd.CheckedImageTint = System.Drawing.Color.White;
            this.buttadd.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.buttadd.Content = "Add New Field";
            this.buttadd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttadd.DialogResult = System.Windows.Forms.DialogResult.None;
            this.buttadd.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttadd.ForeColor = System.Drawing.Color.White;
            this.buttadd.HoverBackground = System.Drawing.Color.DarkGreen;
            this.buttadd.HoverForeColor = System.Drawing.Color.White;
            this.buttadd.HoverImageTint = System.Drawing.Color.White;
            this.buttadd.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttadd.Image = global::Harvest_Master.Properties.Resources.add_new;
            this.buttadd.ImageAutoCenter = false;
            this.buttadd.ImageExpand = new System.Drawing.Point(4, 4);
            this.buttadd.ImageOffset = new System.Drawing.Point(20, 0);
            this.buttadd.Location = new System.Drawing.Point(679, 8);
            this.buttadd.Name = "buttadd";
            this.buttadd.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.buttadd.NormalForeColor = System.Drawing.Color.White;
            this.buttadd.NormalImageTint = System.Drawing.Color.White;
            this.buttadd.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttadd.OutlineThickness = 1F;
            this.buttadd.PressedBackground = System.Drawing.Color.White;
            this.buttadd.PressedForeColor = System.Drawing.Color.Black;
            this.buttadd.PressedImageTint = System.Drawing.Color.Black;
            this.buttadd.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttadd.Rounding = new System.Windows.Forms.Padding(12);
            this.buttadd.Size = new System.Drawing.Size(250, 49);
            this.buttadd.TabIndex = 100;
            this.buttadd.TextAlignment = System.Drawing.StringAlignment.Near;
            this.buttadd.TextOffset = new System.Drawing.Point(30, -1);
            this.buttadd.Click += new System.EventHandler(this.buttadd_Click);
            // 
            // buttmanage
            // 
            this.buttmanage.CheckButton = false;
            this.buttmanage.Checked = false;
            this.buttmanage.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.buttmanage.CheckedForeColor = System.Drawing.Color.White;
            this.buttmanage.CheckedImageTint = System.Drawing.Color.White;
            this.buttmanage.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.buttmanage.Content = "Manage Fields";
            this.buttmanage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttmanage.DialogResult = System.Windows.Forms.DialogResult.None;
            this.buttmanage.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttmanage.ForeColor = System.Drawing.Color.White;
            this.buttmanage.HoverBackground = System.Drawing.Color.DarkGreen;
            this.buttmanage.HoverForeColor = System.Drawing.Color.White;
            this.buttmanage.HoverImageTint = System.Drawing.Color.White;
            this.buttmanage.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttmanage.Image = global::Harvest_Master.Properties.Resources.edit;
            this.buttmanage.ImageAutoCenter = false;
            this.buttmanage.ImageExpand = new System.Drawing.Point(4, 4);
            this.buttmanage.ImageOffset = new System.Drawing.Point(20, 0);
            this.buttmanage.Location = new System.Drawing.Point(679, 8);
            this.buttmanage.Name = "buttmanage";
            this.buttmanage.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.buttmanage.NormalForeColor = System.Drawing.Color.White;
            this.buttmanage.NormalImageTint = System.Drawing.Color.White;
            this.buttmanage.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttmanage.OutlineThickness = 1F;
            this.buttmanage.PressedBackground = System.Drawing.Color.White;
            this.buttmanage.PressedForeColor = System.Drawing.Color.Black;
            this.buttmanage.PressedImageTint = System.Drawing.Color.Black;
            this.buttmanage.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttmanage.Rounding = new System.Windows.Forms.Padding(12);
            this.buttmanage.Size = new System.Drawing.Size(250, 49);
            this.buttmanage.TabIndex = 99;
            this.buttmanage.TextAlignment = System.Drawing.StringAlignment.Near;
            this.buttmanage.TextOffset = new System.Drawing.Point(30, -1);
            this.buttmanage.Click += new System.EventHandler(this.buttmanage_Click);
            // 
            // logo
            // 
            this.logo.Image = global::Harvest_Master.Properties.Resources.logo1;
            this.logo.Location = new System.Drawing.Point(13, 6);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(130, 54);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 7;
            this.logo.TabStop = false;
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
            this.delbut.Location = new System.Drawing.Point(342, 689);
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
            this.delbut.Size = new System.Drawing.Size(260, 40);
            this.delbut.TabIndex = 105;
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
            this.clearbut.Location = new System.Drawing.Point(342, 689);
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
            this.clearbut.Size = new System.Drawing.Size(260, 40);
            this.clearbut.TabIndex = 104;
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
            this.updbut.Location = new System.Drawing.Point(76, 689);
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
            this.updbut.Size = new System.Drawing.Size(260, 40);
            this.updbut.TabIndex = 103;
            this.updbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.updbut.TextOffset = new System.Drawing.Point(0, -2);
            this.updbut.Click += new System.EventHandler(this.updbut_Click);
            // 
            // regbut
            // 
            this.regbut.BackColor = System.Drawing.Color.Transparent;
            this.regbut.CheckButton = false;
            this.regbut.Checked = false;
            this.regbut.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.regbut.CheckedForeColor = System.Drawing.Color.White;
            this.regbut.CheckedImageTint = System.Drawing.Color.White;
            this.regbut.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.regbut.Content = "Register";
            this.regbut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.regbut.DialogResult = System.Windows.Forms.DialogResult.None;
            this.regbut.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.regbut.ForeColor = System.Drawing.Color.White;
            this.regbut.HoverBackground = System.Drawing.Color.DarkGreen;
            this.regbut.HoverForeColor = System.Drawing.Color.White;
            this.regbut.HoverImageTint = System.Drawing.Color.White;
            this.regbut.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.regbut.Image = null;
            this.regbut.ImageAutoCenter = false;
            this.regbut.ImageExpand = new System.Drawing.Point(0, 0);
            this.regbut.ImageOffset = new System.Drawing.Point(0, 0);
            this.regbut.Location = new System.Drawing.Point(76, 689);
            this.regbut.Name = "regbut";
            this.regbut.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.regbut.NormalForeColor = System.Drawing.Color.White;
            this.regbut.NormalImageTint = System.Drawing.Color.White;
            this.regbut.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.regbut.OutlineThickness = 1F;
            this.regbut.PressedBackground = System.Drawing.Color.White;
            this.regbut.PressedForeColor = System.Drawing.Color.Black;
            this.regbut.PressedImageTint = System.Drawing.Color.Black;
            this.regbut.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.regbut.Rounding = new System.Windows.Forms.Padding(12);
            this.regbut.Size = new System.Drawing.Size(260, 40);
            this.regbut.TabIndex = 102;
            this.regbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.regbut.TextOffset = new System.Drawing.Point(0, -2);
            this.regbut.Click += new System.EventHandler(this.regbut_Click);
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
            this.exitbut.Location = new System.Drawing.Point(608, 689);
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
            this.exitbut.TabIndex = 101;
            this.exitbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.exitbut.TextOffset = new System.Drawing.Point(0, -2);
            this.exitbut.Click += new System.EventHandler(this.exitbut_Click);
            // 
            // dateregistered
            // 
            this.dateregistered.Content = new System.DateTime(2025, 8, 11, 0, 0, 0, 0);
            this.dateregistered.EnableThemeChangeButton = true;
            this.dateregistered.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateregistered.ForeColor = System.Drawing.Color.Black;
            this.dateregistered.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dateregistered.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dateregistered.Icon = null;
            this.dateregistered.IconTint = System.Drawing.Color.Black;
            this.dateregistered.Location = new System.Drawing.Point(708, 458);
            this.dateregistered.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dateregistered.Name = "dateregistered";
            this.dateregistered.NormalBackground = System.Drawing.Color.White;
            this.dateregistered.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dateregistered.OutlineThickness = 1F;
            this.dateregistered.PickerPosition = CuoreUI.Controls.cuiCalendarDatePicker.Position.Bottom;
            this.dateregistered.PressedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dateregistered.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dateregistered.Rounding = 8;
            this.dateregistered.ShowIcon = true;
            this.dateregistered.Size = new System.Drawing.Size(161, 36);
            this.dateregistered.TabIndex = 108;
            this.dateregistered.Theme = CuoreUI.Controls.Forms.DatePicker.Themes.Light;
            this.toolTip1.SetToolTip(this.dateregistered, "Select register date for your field");
            // 
            // ownership
            // 
            this.ownership.AutoScroll = true;
            this.ownership.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ownership.ButtonCursor = System.Windows.Forms.Cursors.Arrow;
            this.ownership.ButtonHoverBackground = System.Drawing.Color.ForestGreen;
            this.ownership.ButtonHoverOutline = System.Drawing.Color.Empty;
            this.ownership.ButtonNormalBackground = System.Drawing.Color.MediumSeaGreen;
            this.ownership.ButtonNormalOutline = System.Drawing.Color.Empty;
            this.ownership.ButtonPressedBackground = System.Drawing.Color.DarkGreen;
            this.ownership.ButtonPressedOutline = System.Drawing.Color.Empty;
            this.ownership.DropDownBackgroundColor = System.Drawing.Color.White;
            this.ownership.DropDownOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ownership.ExpandArrowColor = System.Drawing.Color.Gray;
            this.ownership.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ownership.ForeColor = System.Drawing.Color.Black;
            this.ownership.Items = new string[] {
        "Owned",
        "Rented"};
            this.ownership.Location = new System.Drawing.Point(209, 458);
            this.ownership.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.ownership.Name = "ownership";
            this.ownership.NoSelectionDropdownText = "Owned";
            this.ownership.NoSelectionText = "Owned";
            this.ownership.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.ownership.OutlineThickness = 1F;
            this.ownership.Rounding = 8;
            this.ownership.Size = new System.Drawing.Size(156, 36);
            this.ownership.TabIndex = 107;
            this.toolTip1.SetToolTip(this.ownership, "Select Field Ownership");
            // 
            // notes
            // 
            this.notes.BackgroundColor = System.Drawing.Color.White;
            this.notes.Content = "";
            this.notes.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.notes.FocusBackgroundColor = System.Drawing.Color.White;
            this.notes.FocusImageTint = System.Drawing.Color.White;
            this.notes.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.notes.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notes.ForeColor = System.Drawing.Color.Black;
            this.notes.Image = null;
            this.notes.ImageExpand = new System.Drawing.Point(0, 0);
            this.notes.ImageOffset = new System.Drawing.Point(0, 0);
            this.notes.Location = new System.Drawing.Point(75, 543);
            this.notes.Margin = new System.Windows.Forms.Padding(4);
            this.notes.Multiline = false;
            this.notes.Name = "notes";
            this.notes.NormalImageTint = System.Drawing.Color.White;
            this.notes.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.notes.Padding = new System.Windows.Forms.Padding(23, 41, 23, 0);
            this.notes.PasswordChar = false;
            this.notes.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.notes.PlaceholderText = "No Notes";
            this.notes.Rounding = new System.Windows.Forms.Padding(8);
            this.notes.Size = new System.Drawing.Size(793, 105);
            this.notes.TabIndex = 4;
            this.notes.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.notes, "Enter any Additional notes.");
            this.notes.UnderlinedStyle = true;
            // 
            // acres
            // 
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
            this.acres.Location = new System.Drawing.Point(75, 458);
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
            this.acres.Size = new System.Drawing.Size(109, 36);
            this.acres.TabIndex = 3;
            this.acres.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.acres, "Enter Field size in Acres\r\nex :- 20.5");
            this.acres.UnderlinedStyle = true;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(385, 427);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(89, 25);
            this.label12.TabIndex = 115;
            this.label12.Text = "Soil Type";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(703, 427);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(148, 25);
            this.label11.TabIndex = 114;
            this.label11.Text = "Date Registered";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(204, 427);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(103, 25);
            this.label10.TabIndex = 113;
            this.label10.Text = "Ownership";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(67, 515);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(156, 25);
            this.label4.TabIndex = 112;
            this.label4.Text = "Additional Notes";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(71, 427);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 25);
            this.label3.TabIndex = 109;
            this.label3.Text = "Acres";
            // 
            // districttxt
            // 
            this.districttxt.BackgroundColor = System.Drawing.Color.White;
            this.districttxt.Content = "";
            this.districttxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.districttxt.Enabled = false;
            this.districttxt.FocusBackgroundColor = System.Drawing.Color.White;
            this.districttxt.FocusImageTint = System.Drawing.Color.White;
            this.districttxt.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.districttxt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.districttxt.ForeColor = System.Drawing.Color.Black;
            this.districttxt.Image = null;
            this.districttxt.ImageExpand = new System.Drawing.Point(0, 0);
            this.districttxt.ImageOffset = new System.Drawing.Point(0, 0);
            this.districttxt.Location = new System.Drawing.Point(659, 141);
            this.districttxt.Margin = new System.Windows.Forms.Padding(4);
            this.districttxt.Multiline = false;
            this.districttxt.Name = "districttxt";
            this.districttxt.NormalImageTint = System.Drawing.Color.White;
            this.districttxt.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.districttxt.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.districttxt.PasswordChar = false;
            this.districttxt.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.districttxt.PlaceholderText = "";
            this.districttxt.Rounding = new System.Windows.Forms.Padding(8);
            this.districttxt.Size = new System.Drawing.Size(210, 36);
            this.districttxt.TabIndex = 200;
            this.districttxt.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.districttxt, "This will be automatically filled based on your selected Location");
            this.districttxt.UnderlinedStyle = true;
            // 
            // provincetxt
            // 
            this.provincetxt.BackgroundColor = System.Drawing.Color.White;
            this.provincetxt.Content = "";
            this.provincetxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.provincetxt.Enabled = false;
            this.provincetxt.FocusBackgroundColor = System.Drawing.Color.White;
            this.provincetxt.FocusImageTint = System.Drawing.Color.White;
            this.provincetxt.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.provincetxt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.provincetxt.ForeColor = System.Drawing.Color.Black;
            this.provincetxt.Image = null;
            this.provincetxt.ImageExpand = new System.Drawing.Point(0, 0);
            this.provincetxt.ImageOffset = new System.Drawing.Point(0, 0);
            this.provincetxt.Location = new System.Drawing.Point(388, 141);
            this.provincetxt.Margin = new System.Windows.Forms.Padding(4);
            this.provincetxt.Multiline = false;
            this.provincetxt.Name = "provincetxt";
            this.provincetxt.NormalImageTint = System.Drawing.Color.White;
            this.provincetxt.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.provincetxt.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.provincetxt.PasswordChar = false;
            this.provincetxt.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.provincetxt.PlaceholderText = "";
            this.provincetxt.Rounding = new System.Windows.Forms.Padding(8);
            this.provincetxt.Size = new System.Drawing.Size(210, 36);
            this.provincetxt.TabIndex = 100;
            this.provincetxt.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.provincetxt, "This will be automatically filled based on your selected Location");
            this.provincetxt.UnderlinedStyle = true;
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
            this.fieldid.Location = new System.Drawing.Point(71, 141);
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
            this.fieldid.Size = new System.Drawing.Size(222, 36);
            this.fieldid.TabIndex = 0;
            this.fieldid.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.fieldid, "Enter Field ID");
            this.fieldid.UnderlinedStyle = true;
            // 
            // address
            // 
            this.address.BackgroundColor = System.Drawing.Color.White;
            this.address.Content = "";
            this.address.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.address.FocusBackgroundColor = System.Drawing.Color.White;
            this.address.FocusImageTint = System.Drawing.Color.White;
            this.address.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.address.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.address.ForeColor = System.Drawing.Color.Black;
            this.address.Image = null;
            this.address.ImageExpand = new System.Drawing.Point(0, 0);
            this.address.ImageOffset = new System.Drawing.Point(0, 0);
            this.address.Location = new System.Drawing.Point(75, 311);
            this.address.Margin = new System.Windows.Forms.Padding(4);
            this.address.Multiline = true;
            this.address.Name = "address";
            this.address.NormalImageTint = System.Drawing.Color.White;
            this.address.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.address.Padding = new System.Windows.Forms.Padding(23, 6, 23, 6);
            this.address.PasswordChar = false;
            this.address.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.address.PlaceholderText = "";
            this.address.Rounding = new System.Windows.Forms.Padding(8);
            this.address.Size = new System.Drawing.Size(663, 92);
            this.address.TabIndex = 2;
            this.address.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.address, "Your field Address");
            this.address.UnderlinedStyle = true;
            // 
            // assignedname
            // 
            this.assignedname.BackgroundColor = System.Drawing.Color.White;
            this.assignedname.Content = "";
            this.assignedname.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.assignedname.FocusBackgroundColor = System.Drawing.Color.White;
            this.assignedname.FocusImageTint = System.Drawing.Color.White;
            this.assignedname.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.assignedname.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assignedname.ForeColor = System.Drawing.Color.Black;
            this.assignedname.Image = null;
            this.assignedname.ImageExpand = new System.Drawing.Point(0, 0);
            this.assignedname.ImageOffset = new System.Drawing.Point(0, 0);
            this.assignedname.Location = new System.Drawing.Point(71, 227);
            this.assignedname.Margin = new System.Windows.Forms.Padding(4);
            this.assignedname.Multiline = false;
            this.assignedname.Name = "assignedname";
            this.assignedname.NormalImageTint = System.Drawing.Color.White;
            this.assignedname.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.assignedname.Padding = new System.Windows.Forms.Padding(23, 7, 23, 0);
            this.assignedname.PasswordChar = false;
            this.assignedname.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.assignedname.PlaceholderText = "";
            this.assignedname.Rounding = new System.Windows.Forms.Padding(8);
            this.assignedname.Size = new System.Drawing.Size(797, 36);
            this.assignedname.TabIndex = 1;
            this.assignedname.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.assignedname, "Assign a name to your Field");
            this.assignedname.UnderlinedStyle = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(383, 112);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 25);
            this.label8.TabIndex = 125;
            this.label8.Text = "Province";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(654, 112);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 25);
            this.label7.TabIndex = 124;
            this.label7.Text = "District";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(67, 112);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 25);
            this.label6.TabIndex = 123;
            this.label6.Text = "Field ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(70, 282);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 25);
            this.label1.TabIndex = 122;
            this.label1.Text = "Address";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(69, 198);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 25);
            this.label2.TabIndex = 120;
            this.label2.Text = "Assigned Name";
            // 
            // mapbutton
            // 
            this.mapbutton.CheckButton = false;
            this.mapbutton.Checked = false;
            this.mapbutton.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.mapbutton.CheckedForeColor = System.Drawing.Color.White;
            this.mapbutton.CheckedImageTint = System.Drawing.Color.White;
            this.mapbutton.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.mapbutton.Content = "";
            this.mapbutton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.mapbutton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.mapbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.mapbutton.ForeColor = System.Drawing.Color.Black;
            this.mapbutton.HoverBackground = System.Drawing.Color.ForestGreen;
            this.mapbutton.HoverForeColor = System.Drawing.Color.Black;
            this.mapbutton.HoverImageTint = System.Drawing.Color.White;
            this.mapbutton.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.mapbutton.Image = global::Harvest_Master.Properties.Resources.map;
            this.mapbutton.ImageAutoCenter = true;
            this.mapbutton.ImageExpand = new System.Drawing.Point(25, 25);
            this.mapbutton.ImageOffset = new System.Drawing.Point(0, 0);
            this.mapbutton.Location = new System.Drawing.Point(763, 311);
            this.mapbutton.Name = "mapbutton";
            this.mapbutton.NormalBackground = System.Drawing.Color.White;
            this.mapbutton.NormalForeColor = System.Drawing.Color.Black;
            this.mapbutton.NormalImageTint = System.Drawing.Color.White;
            this.mapbutton.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.mapbutton.OutlineThickness = 1F;
            this.mapbutton.PressedBackground = System.Drawing.Color.DarkGreen;
            this.mapbutton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.mapbutton.PressedImageTint = System.Drawing.Color.White;
            this.mapbutton.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.mapbutton.Rounding = new System.Windows.Forms.Padding(12);
            this.mapbutton.Size = new System.Drawing.Size(105, 92);
            this.mapbutton.TabIndex = 127;
            this.mapbutton.TextAlignment = System.Drawing.StringAlignment.Center;
            this.mapbutton.TextOffset = new System.Drawing.Point(0, 0);
            this.toolTip1.SetToolTip(this.mapbutton, "Open a map to select Field Location");
            this.mapbutton.Click += new System.EventHandler(this.mapbutton_Click);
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
            this.searchbut.Location = new System.Drawing.Point(294, 141);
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
            this.searchbut.TabIndex = 126;
            this.searchbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.searchbut.TextOffset = new System.Drawing.Point(0, 0);
            this.searchbut.Click += new System.EventHandler(this.searchbut_Click);
            // 
            // soiltype
            // 
            this.soiltype.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.soiltype.FormattingEnabled = true;
            this.soiltype.Location = new System.Drawing.Point(390, 461);
            this.soiltype.Name = "soiltype";
            this.soiltype.Size = new System.Drawing.Size(293, 33);
            this.soiltype.TabIndex = 140;
            this.toolTip1.SetToolTip(this.soiltype, "Select Field Soil Type");
            // 
            // Field_Manager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(941, 778);
            this.Controls.Add(this.soiltype);
            this.Controls.Add(this.districttxt);
            this.Controls.Add(this.provincetxt);
            this.Controls.Add(this.mapbutton);
            this.Controls.Add(this.searchbut);
            this.Controls.Add(this.fieldid);
            this.Controls.Add(this.address);
            this.Controls.Add(this.assignedname);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dateregistered);
            this.Controls.Add(this.ownership);
            this.Controls.Add(this.notes);
            this.Controls.Add(this.acres);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.delbut);
            this.Controls.Add(this.clearbut);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.updbut);
            this.Controls.Add(this.exitbut);
            this.Controls.Add(this.regbut);
            this.Name = "Field_Manager";
            this.Text = "Field Manager";
            this.Load += new System.EventHandler(this.Field_Manager_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private CuoreUI.Controls.cuiButton buttadd;
        private CuoreUI.Controls.cuiButton buttmanage;
        private System.Windows.Forms.PictureBox logo;
        private CuoreUI.Controls.cuiButton delbut;
        private CuoreUI.Controls.cuiButton clearbut;
        private CuoreUI.Controls.cuiButton updbut;
        private CuoreUI.Controls.cuiButton regbut;
        private CuoreUI.Controls.cuiButton exitbut;
        private CuoreUI.Controls.cuiCalendarDatePicker dateregistered;
        private CuoreUI.Controls.cuiComboBox ownership;
        private CuoreUI.Controls.cuiTextBox notes;
        private CuoreUI.Controls.cuiTextBox acres;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private CuoreUI.Controls.cuiTextBox districttxt;
        private CuoreUI.Controls.cuiTextBox provincetxt;
        private CuoreUI.Controls.cuiButton mapbutton;
        private CuoreUI.Controls.cuiButton searchbut;
        private CuoreUI.Controls.cuiTextBox fieldid;
        private CuoreUI.Controls.cuiTextBox address;
        private CuoreUI.Controls.cuiTextBox assignedname;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox soiltype;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}