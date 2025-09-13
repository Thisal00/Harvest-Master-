namespace Harvest_Master
{
    partial class Weather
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
            this.fieldselect = new System.Windows.Forms.ComboBox();
            this.dateselect = new System.Windows.Forms.ComboBox();
            this.exitbut = new CuoreUI.Controls.cuiButton();
            this.cuiGradientPanel5 = new CuoreUI.Controls.cuiGradientPanel();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cuiGradientPanel4 = new CuoreUI.Controls.cuiGradientPanel();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cuiGradientPanel3 = new CuoreUI.Controls.cuiGradientPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cuiGradientPanel2 = new CuoreUI.Controls.cuiGradientPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cuiGradientPanel1 = new CuoreUI.Controls.cuiGradientPanel();
            this.label0 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.logo = new System.Windows.Forms.PictureBox();
            this.searchbutt = new CuoreUI.Controls.cuiButton();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.panel8.SuspendLayout();
            this.cuiGradientPanel5.SuspendLayout();
            this.cuiGradientPanel4.SuspendLayout();
            this.cuiGradientPanel3.SuspendLayout();
            this.cuiGradientPanel2.SuspendLayout();
            this.cuiGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.SuspendLayout();
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.ForestGreen;
            this.panel8.Controls.Add(this.fieldselect);
            this.panel8.Controls.Add(this.logo);
            this.panel8.Controls.Add(this.searchbutt);
            this.panel8.Controls.Add(this.dateselect);
            this.panel8.Location = new System.Drawing.Point(0, 0);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1220, 72);
            this.panel8.TabIndex = 13;
            // 
            // fieldselect
            // 
            this.fieldselect.BackColor = System.Drawing.Color.ForestGreen;
            this.fieldselect.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fieldselect.ForeColor = System.Drawing.SystemColors.Window;
            this.fieldselect.FormattingEnabled = true;
            this.fieldselect.Location = new System.Drawing.Point(565, 21);
            this.fieldselect.Name = "fieldselect";
            this.fieldselect.Size = new System.Drawing.Size(270, 33);
            this.fieldselect.TabIndex = 95;
            this.fieldselect.Text = "  Default";
            this.toolTip1.SetToolTip(this.fieldselect, "Choose the Field");
            this.fieldselect.SelectedIndexChanged += new System.EventHandler(this.fieldselect_SelectedIndexChanged);
            // 
            // dateselect
            // 
            this.dateselect.BackColor = System.Drawing.Color.ForestGreen;
            this.dateselect.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateselect.ForeColor = System.Drawing.SystemColors.Window;
            this.dateselect.FormattingEnabled = true;
            this.dateselect.Location = new System.Drawing.Point(858, 21);
            this.dateselect.Name = "dateselect";
            this.dateselect.Size = new System.Drawing.Size(270, 33);
            this.dateselect.TabIndex = 16;
            this.dateselect.Text = "  Today";
            this.toolTip1.SetToolTip(this.dateselect, "Select a Date");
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
            this.exitbut.Location = new System.Drawing.Point(459, 642);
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
            this.exitbut.Size = new System.Drawing.Size(293, 40);
            this.exitbut.TabIndex = 101;
            this.exitbut.TextAlignment = System.Drawing.StringAlignment.Center;
            this.exitbut.TextOffset = new System.Drawing.Point(0, -2);
            this.exitbut.Click += new System.EventHandler(this.exitbut_Click);
            // 
            // cuiGradientPanel5
            // 
            this.cuiGradientPanel5.Controls.Add(this.label10);
            this.cuiGradientPanel5.Controls.Add(this.pictureBox5);
            this.cuiGradientPanel5.Controls.Add(this.label9);
            this.cuiGradientPanel5.Controls.Add(this.label8);
            this.cuiGradientPanel5.GradientAngle = 0F;
            this.cuiGradientPanel5.Location = new System.Drawing.Point(371, 112);
            this.cuiGradientPanel5.Name = "cuiGradientPanel5";
            this.cuiGradientPanel5.OutlineThickness = 1F;
            this.cuiGradientPanel5.PanelColor1 = System.Drawing.Color.DarkBlue;
            this.cuiGradientPanel5.PanelColor2 = System.Drawing.Color.Turquoise;
            this.cuiGradientPanel5.PanelOutlineColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.cuiGradientPanel5.PanelOutlineColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.cuiGradientPanel5.Rounding = new System.Windows.Forms.Padding(8);
            this.cuiGradientPanel5.Size = new System.Drawing.Size(464, 485);
            this.cuiGradientPanel5.TabIndex = 100;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(46, 375);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(375, 70);
            this.label10.TabIndex = 35;
            this.label10.Text = "Description";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Transparent;
            this.label9.Location = new System.Drawing.Point(96, 57);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(272, 70);
            this.label9.TabIndex = 32;
            this.label9.Text = "Today";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(21, 16);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 43);
            this.label8.TabIndex = 33;
            this.label8.Text = "Code";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cuiGradientPanel4
            // 
            this.cuiGradientPanel4.Controls.Add(this.pictureBox2);
            this.cuiGradientPanel4.Controls.Add(this.label6);
            this.cuiGradientPanel4.Controls.Add(this.label7);
            this.cuiGradientPanel4.GradientAngle = 0F;
            this.cuiGradientPanel4.Location = new System.Drawing.Point(858, 364);
            this.cuiGradientPanel4.Name = "cuiGradientPanel4";
            this.cuiGradientPanel4.OutlineThickness = 3F;
            this.cuiGradientPanel4.PanelColor1 = System.Drawing.Color.LimeGreen;
            this.cuiGradientPanel4.PanelColor2 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel4.PanelOutlineColor1 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel4.PanelOutlineColor2 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel4.Rounding = new System.Windows.Forms.Padding(15);
            this.cuiGradientPanel4.Size = new System.Drawing.Size(314, 233);
            this.cuiGradientPanel4.TabIndex = 99;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 18);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(264, 34);
            this.label6.TabIndex = 36;
            this.label6.Text = "Wind";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 180);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(264, 34);
            this.label7.TabIndex = 37;
            this.label7.Text = "Gusts";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cuiGradientPanel3
            // 
            this.cuiGradientPanel3.Controls.Add(this.pictureBox3);
            this.cuiGradientPanel3.Controls.Add(this.label4);
            this.cuiGradientPanel3.Controls.Add(this.label5);
            this.cuiGradientPanel3.GradientAngle = 0F;
            this.cuiGradientPanel3.Location = new System.Drawing.Point(34, 364);
            this.cuiGradientPanel3.Name = "cuiGradientPanel3";
            this.cuiGradientPanel3.OutlineThickness = 3F;
            this.cuiGradientPanel3.PanelColor1 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel3.PanelColor2 = System.Drawing.Color.LightSlateGray;
            this.cuiGradientPanel3.PanelOutlineColor1 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel3.PanelOutlineColor2 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel3.Rounding = new System.Windows.Forms.Padding(15);
            this.cuiGradientPanel3.Size = new System.Drawing.Size(314, 233);
            this.cuiGradientPanel3.TabIndex = 98;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(76, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(214, 34);
            this.label4.TabIndex = 32;
            this.label4.Text = "Rain";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(76, 180);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(214, 34);
            this.label5.TabIndex = 33;
            this.label5.Text = "Showers";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cuiGradientPanel2
            // 
            this.cuiGradientPanel2.Controls.Add(this.pictureBox6);
            this.cuiGradientPanel2.Controls.Add(this.label2);
            this.cuiGradientPanel2.Controls.Add(this.label3);
            this.cuiGradientPanel2.GradientAngle = 0F;
            this.cuiGradientPanel2.Location = new System.Drawing.Point(858, 112);
            this.cuiGradientPanel2.Name = "cuiGradientPanel2";
            this.cuiGradientPanel2.OutlineThickness = 3F;
            this.cuiGradientPanel2.PanelColor1 = System.Drawing.Color.Crimson;
            this.cuiGradientPanel2.PanelColor2 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel2.PanelOutlineColor1 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel2.PanelOutlineColor2 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel2.Rounding = new System.Windows.Forms.Padding(15);
            this.cuiGradientPanel2.Size = new System.Drawing.Size(314, 233);
            this.cuiGradientPanel2.TabIndex = 97;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(28, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(214, 34);
            this.label2.TabIndex = 24;
            this.label2.Text = "UV Index";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(28, 186);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(214, 34);
            this.label3.TabIndex = 25;
            this.label3.Text = "Clear Sky UV";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cuiGradientPanel1
            // 
            this.cuiGradientPanel1.Controls.Add(this.label0);
            this.cuiGradientPanel1.Controls.Add(this.pictureBox1);
            this.cuiGradientPanel1.Controls.Add(this.label1);
            this.cuiGradientPanel1.GradientAngle = 0F;
            this.cuiGradientPanel1.Location = new System.Drawing.Point(34, 112);
            this.cuiGradientPanel1.Name = "cuiGradientPanel1";
            this.cuiGradientPanel1.OutlineThickness = 3F;
            this.cuiGradientPanel1.PanelColor1 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel1.PanelColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(176)))), ((int)(((byte)(64)))));
            this.cuiGradientPanel1.PanelOutlineColor1 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel1.PanelOutlineColor2 = System.Drawing.Color.Transparent;
            this.cuiGradientPanel1.Rounding = new System.Windows.Forms.Padding(15);
            this.cuiGradientPanel1.Size = new System.Drawing.Size(314, 233);
            this.cuiGradientPanel1.TabIndex = 96;
            // 
            // label0
            // 
            this.label0.BackColor = System.Drawing.Color.Transparent;
            this.label0.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label0.Location = new System.Drawing.Point(79, 13);
            this.label0.Name = "label0";
            this.label0.Size = new System.Drawing.Size(214, 34);
            this.label0.TabIndex = 20;
            this.label0.Text = "Max Temp";
            this.label0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(79, 187);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(214, 34);
            this.label1.TabIndex = 21;
            this.label1.Text = "Min Temp";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.BackgroundImage = global::Harvest_Master.Properties.Resources.sunny;
            this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox5.Location = new System.Drawing.Point(112, 130);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(234, 232);
            this.pictureBox5.TabIndex = 34;
            this.pictureBox5.TabStop = false;
            // 
            // logo
            // 
            this.logo.Image = global::Harvest_Master.Properties.Resources.logo1;
            this.logo.Location = new System.Drawing.Point(9, 9);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(136, 54);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 94;
            this.logo.TabStop = false;
            // 
            // searchbutt
            // 
            this.searchbutt.CheckButton = false;
            this.searchbutt.Checked = false;
            this.searchbutt.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.searchbutt.CheckedForeColor = System.Drawing.Color.White;
            this.searchbutt.CheckedImageTint = System.Drawing.Color.White;
            this.searchbutt.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.searchbutt.Content = "";
            this.searchbutt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.searchbutt.DialogResult = System.Windows.Forms.DialogResult.None;
            this.searchbutt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.searchbutt.ForeColor = System.Drawing.Color.White;
            this.searchbutt.HoverBackground = System.Drawing.Color.Transparent;
            this.searchbutt.HoverForeColor = System.Drawing.Color.Black;
            this.searchbutt.HoverImageTint = System.Drawing.Color.DarkGreen;
            this.searchbutt.HoverOutline = System.Drawing.Color.Transparent;
            this.searchbutt.Image = global::Harvest_Master.Properties.Resources.Pi7_search;
            this.searchbutt.ImageAutoCenter = true;
            this.searchbutt.ImageExpand = new System.Drawing.Point(8, 8);
            this.searchbutt.ImageOffset = new System.Drawing.Point(0, -2);
            this.searchbutt.Location = new System.Drawing.Point(1134, 11);
            this.searchbutt.Name = "searchbutt";
            this.searchbutt.NormalBackground = System.Drawing.Color.Transparent;
            this.searchbutt.NormalForeColor = System.Drawing.Color.White;
            this.searchbutt.NormalImageTint = System.Drawing.Color.White;
            this.searchbutt.NormalOutline = System.Drawing.Color.Transparent;
            this.searchbutt.OutlineThickness = 1F;
            this.searchbutt.PressedBackground = System.Drawing.Color.Transparent;
            this.searchbutt.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.searchbutt.PressedImageTint = System.Drawing.Color.DimGray;
            this.searchbutt.PressedOutline = System.Drawing.Color.Transparent;
            this.searchbutt.Rounding = new System.Windows.Forms.Padding(8);
            this.searchbutt.Size = new System.Drawing.Size(58, 57);
            this.searchbutt.TabIndex = 92;
            this.searchbutt.TextAlignment = System.Drawing.StringAlignment.Center;
            this.searchbutt.TextOffset = new System.Drawing.Point(0, 0);
            this.searchbutt.Click += new System.EventHandler(this.searchbutt_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = global::Harvest_Master.Properties.Resources.wind;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(76, 55);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(120, 116);
            this.pictureBox2.TabIndex = 35;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::Harvest_Master.Properties.Resources.temp;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(124, 69);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(120, 104);
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.BackgroundImage = global::Harvest_Master.Properties.Resources.rain;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox3.Location = new System.Drawing.Point(121, 55);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(120, 116);
            this.pictureBox3.TabIndex = 31;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox6.BackgroundImage = global::Harvest_Master.Properties.Resources.uvindex;
            this.pictureBox6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox6.Location = new System.Drawing.Point(74, 69);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(120, 104);
            this.pictureBox6.TabIndex = 23;
            this.pictureBox6.TabStop = false;
            // 
            // Weather
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1204, 724);
            this.Controls.Add(this.exitbut);
            this.Controls.Add(this.cuiGradientPanel5);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.cuiGradientPanel4);
            this.Controls.Add(this.cuiGradientPanel1);
            this.Controls.Add(this.cuiGradientPanel3);
            this.Controls.Add(this.cuiGradientPanel2);
            this.Name = "Weather";
            this.Text = "Weather";
            this.Load += new System.EventHandler(this.Weather_Load);
            this.panel8.ResumeLayout(false);
            this.cuiGradientPanel5.ResumeLayout(false);
            this.cuiGradientPanel4.ResumeLayout(false);
            this.cuiGradientPanel3.ResumeLayout(false);
            this.cuiGradientPanel2.ResumeLayout(false);
            this.cuiGradientPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.ComboBox fieldselect;
        private System.Windows.Forms.PictureBox logo;
        private CuoreUI.Controls.cuiButton searchbutt;
        private System.Windows.Forms.ComboBox dateselect;
        private CuoreUI.Controls.cuiButton exitbut;
        private CuoreUI.Controls.cuiGradientPanel cuiGradientPanel5;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private CuoreUI.Controls.cuiGradientPanel cuiGradientPanel4;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private CuoreUI.Controls.cuiGradientPanel cuiGradientPanel3;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private CuoreUI.Controls.cuiGradientPanel cuiGradientPanel2;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private CuoreUI.Controls.cuiGradientPanel cuiGradientPanel1;
        private System.Windows.Forms.Label label0;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}