namespace Harvest_Master
{
    partial class Email_Sender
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
            this.txtFrom = new CuoreUI.Controls.cuiTextBox();
            this.txtBody = new CuoreUI.Controls.cuiTextBox();
            this.txtSubject = new CuoreUI.Controls.cuiTextBox();
            this.btnSend = new CuoreUI.Controls.cuiButton();
            this.btnCancel = new CuoreUI.Controls.cuiButton();
            this.label0 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel8 = new System.Windows.Forms.Panel();
            this.logo = new System.Windows.Forms.PictureBox();
            this.txtTo = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lstAttachments = new System.Windows.Forms.ComboBox();
            this.attachbutt = new CuoreUI.Controls.cuiButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFrom
            // 
            this.txtFrom.BackColor = System.Drawing.Color.Transparent;
            this.txtFrom.BackgroundColor = System.Drawing.Color.White;
            this.txtFrom.Content = "";
            this.txtFrom.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFrom.Enabled = false;
            this.txtFrom.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtFrom.FocusImageTint = System.Drawing.Color.White;
            this.txtFrom.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtFrom.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFrom.ForeColor = System.Drawing.Color.Black;
            this.txtFrom.Image = null;
            this.txtFrom.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtFrom.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtFrom.Location = new System.Drawing.Point(77, 130);
            this.txtFrom.Margin = new System.Windows.Forms.Padding(4);
            this.txtFrom.Multiline = false;
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.NormalImageTint = System.Drawing.Color.White;
            this.txtFrom.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtFrom.Padding = new System.Windows.Forms.Padding(23, 6, 23, 0);
            this.txtFrom.PasswordChar = false;
            this.txtFrom.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.txtFrom.PlaceholderText = "";
            this.txtFrom.Rounding = new System.Windows.Forms.Padding(12);
            this.txtFrom.Size = new System.Drawing.Size(504, 34);
            this.txtFrom.TabIndex = 109;
            this.txtFrom.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.txtFrom, "The email you are sending from");
            this.txtFrom.UnderlinedStyle = true;
            // 
            // txtBody
            // 
            this.txtBody.BackColor = System.Drawing.Color.Transparent;
            this.txtBody.BackgroundColor = System.Drawing.Color.White;
            this.txtBody.Content = "";
            this.txtBody.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBody.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtBody.FocusImageTint = System.Drawing.Color.White;
            this.txtBody.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtBody.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBody.ForeColor = System.Drawing.Color.Black;
            this.txtBody.Image = null;
            this.txtBody.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtBody.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtBody.Location = new System.Drawing.Point(77, 347);
            this.txtBody.Margin = new System.Windows.Forms.Padding(4);
            this.txtBody.Multiline = true;
            this.txtBody.Name = "txtBody";
            this.txtBody.NormalImageTint = System.Drawing.Color.White;
            this.txtBody.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtBody.Padding = new System.Windows.Forms.Padding(23, 8, 23, 8);
            this.txtBody.PasswordChar = false;
            this.txtBody.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.txtBody.PlaceholderText = "";
            this.txtBody.Rounding = new System.Windows.Forms.Padding(12);
            this.txtBody.Size = new System.Drawing.Size(504, 147);
            this.txtBody.TabIndex = 1;
            this.txtBody.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.txtBody, "Enter body content");
            this.txtBody.UnderlinedStyle = true;
            // 
            // txtSubject
            // 
            this.txtSubject.BackColor = System.Drawing.Color.Transparent;
            this.txtSubject.BackgroundColor = System.Drawing.Color.White;
            this.txtSubject.Content = "";
            this.txtSubject.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSubject.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtSubject.FocusImageTint = System.Drawing.Color.White;
            this.txtSubject.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtSubject.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSubject.ForeColor = System.Drawing.Color.Black;
            this.txtSubject.Image = null;
            this.txtSubject.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtSubject.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtSubject.Location = new System.Drawing.Point(77, 273);
            this.txtSubject.Margin = new System.Windows.Forms.Padding(4);
            this.txtSubject.Multiline = false;
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.NormalImageTint = System.Drawing.Color.White;
            this.txtSubject.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtSubject.Padding = new System.Windows.Forms.Padding(23, 6, 23, 0);
            this.txtSubject.PasswordChar = false;
            this.txtSubject.PlaceholderColor = System.Drawing.SystemColors.WindowText;
            this.txtSubject.PlaceholderText = "";
            this.txtSubject.Rounding = new System.Windows.Forms.Padding(12);
            this.txtSubject.Size = new System.Drawing.Size(504, 34);
            this.txtSubject.TabIndex = 0;
            this.txtSubject.TextOffset = new System.Drawing.Size(0, 0);
            this.toolTip1.SetToolTip(this.txtSubject, "Enter the Subject of your email");
            this.txtSubject.UnderlinedStyle = true;
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.Transparent;
            this.btnSend.CheckButton = false;
            this.btnSend.Checked = false;
            this.btnSend.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.btnSend.CheckedForeColor = System.Drawing.Color.White;
            this.btnSend.CheckedImageTint = System.Drawing.Color.White;
            this.btnSend.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.btnSend.Content = "Send";
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.HoverBackground = System.Drawing.Color.DarkGreen;
            this.btnSend.HoverForeColor = System.Drawing.Color.White;
            this.btnSend.HoverImageTint = System.Drawing.Color.White;
            this.btnSend.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnSend.Image = null;
            this.btnSend.ImageAutoCenter = false;
            this.btnSend.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnSend.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnSend.Location = new System.Drawing.Point(119, 644);
            this.btnSend.Name = "btnSend";
            this.btnSend.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(39)))));
            this.btnSend.NormalForeColor = System.Drawing.Color.White;
            this.btnSend.NormalImageTint = System.Drawing.Color.White;
            this.btnSend.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnSend.OutlineThickness = 1F;
            this.btnSend.PressedBackground = System.Drawing.Color.White;
            this.btnSend.PressedForeColor = System.Drawing.Color.Black;
            this.btnSend.PressedImageTint = System.Drawing.Color.Black;
            this.btnSend.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnSend.Rounding = new System.Windows.Forms.Padding(12);
            this.btnSend.Size = new System.Drawing.Size(182, 40);
            this.btnSend.TabIndex = 108;
            this.btnSend.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnSend.TextOffset = new System.Drawing.Point(0, -2);
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.CheckButton = false;
            this.btnCancel.Checked = false;
            this.btnCancel.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.btnCancel.CheckedForeColor = System.Drawing.Color.White;
            this.btnCancel.CheckedImageTint = System.Drawing.Color.White;
            this.btnCancel.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.btnCancel.Content = "Cancel";
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCancel.HoverForeColor = System.Drawing.Color.White;
            this.btnCancel.HoverImageTint = System.Drawing.Color.White;
            this.btnCancel.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnCancel.Image = null;
            this.btnCancel.ImageAutoCenter = false;
            this.btnCancel.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnCancel.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnCancel.Location = new System.Drawing.Point(351, 644);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnCancel.NormalForeColor = System.Drawing.Color.White;
            this.btnCancel.NormalImageTint = System.Drawing.Color.White;
            this.btnCancel.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnCancel.OutlineThickness = 1F;
            this.btnCancel.PressedBackground = System.Drawing.Color.White;
            this.btnCancel.PressedForeColor = System.Drawing.Color.Black;
            this.btnCancel.PressedImageTint = System.Drawing.Color.Black;
            this.btnCancel.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnCancel.Rounding = new System.Windows.Forms.Padding(12);
            this.btnCancel.Size = new System.Drawing.Size(182, 40);
            this.btnCancel.TabIndex = 107;
            this.btnCancel.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnCancel.TextOffset = new System.Drawing.Point(0, -2);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label0
            // 
            this.label0.AutoSize = true;
            this.label0.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label0.ForeColor = System.Drawing.Color.Black;
            this.label0.Location = new System.Drawing.Point(73, 103);
            this.label0.Name = "label0";
            this.label0.Size = new System.Drawing.Size(52, 23);
            this.label0.TabIndex = 106;
            this.label0.Text = "From";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(73, 320);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 23);
            this.label3.TabIndex = 105;
            this.label3.Text = "Body";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(73, 246);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 23);
            this.label2.TabIndex = 104;
            this.label2.Text = "Subject";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(73, 173);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 23);
            this.label1.TabIndex = 103;
            this.label1.Text = "To";
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.ForestGreen;
            this.panel8.Controls.Add(this.logo);
            this.panel8.Location = new System.Drawing.Point(-1, 0);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(658, 72);
            this.panel8.TabIndex = 110;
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
            // txtTo
            // 
            this.txtTo.BackColor = System.Drawing.Color.White;
            this.txtTo.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTo.FormattingEnabled = true;
            this.txtTo.Location = new System.Drawing.Point(77, 199);
            this.txtTo.Name = "txtTo";
            this.txtTo.Size = new System.Drawing.Size(504, 31);
            this.txtTo.TabIndex = 111;
            this.toolTip1.SetToolTip(this.txtTo, "The email you are sending to");
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(74, 511);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 23);
            this.label4.TabIndex = 154;
            this.label4.Text = "Attach Files";
            // 
            // lstAttachments
            // 
            this.lstAttachments.BackColor = System.Drawing.Color.White;
            this.lstAttachments.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstAttachments.FormattingEnabled = true;
            this.lstAttachments.Location = new System.Drawing.Point(77, 538);
            this.lstAttachments.Name = "lstAttachments";
            this.lstAttachments.Size = new System.Drawing.Size(456, 31);
            this.lstAttachments.TabIndex = 155;
            this.toolTip1.SetToolTip(this.lstAttachments, "Attach files by clicking on Attachment icon");
            // 
            // attachbutt
            // 
            this.attachbutt.CheckButton = false;
            this.attachbutt.Checked = false;
            this.attachbutt.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.attachbutt.CheckedForeColor = System.Drawing.Color.White;
            this.attachbutt.CheckedImageTint = System.Drawing.Color.White;
            this.attachbutt.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.attachbutt.Content = "";
            this.attachbutt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.attachbutt.DialogResult = System.Windows.Forms.DialogResult.None;
            this.attachbutt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.attachbutt.ForeColor = System.Drawing.Color.White;
            this.attachbutt.HoverBackground = System.Drawing.Color.Transparent;
            this.attachbutt.HoverForeColor = System.Drawing.Color.Black;
            this.attachbutt.HoverImageTint = System.Drawing.Color.DarkGreen;
            this.attachbutt.HoverOutline = System.Drawing.Color.Transparent;
            this.attachbutt.Image = global::Harvest_Master.Properties.Resources.attachment;
            this.attachbutt.ImageAutoCenter = true;
            this.attachbutt.ImageExpand = new System.Drawing.Point(6, 6);
            this.attachbutt.ImageOffset = new System.Drawing.Point(0, -2);
            this.attachbutt.Location = new System.Drawing.Point(539, 536);
            this.attachbutt.Name = "attachbutt";
            this.attachbutt.NormalBackground = System.Drawing.Color.Transparent;
            this.attachbutt.NormalForeColor = System.Drawing.Color.White;
            this.attachbutt.NormalImageTint = System.Drawing.Color.Black;
            this.attachbutt.NormalOutline = System.Drawing.Color.Transparent;
            this.attachbutt.OutlineThickness = 1F;
            this.attachbutt.PressedBackground = System.Drawing.Color.Transparent;
            this.attachbutt.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.attachbutt.PressedImageTint = System.Drawing.Color.DimGray;
            this.attachbutt.PressedOutline = System.Drawing.Color.Transparent;
            this.attachbutt.Rounding = new System.Windows.Forms.Padding(8);
            this.attachbutt.Size = new System.Drawing.Size(42, 37);
            this.attachbutt.TabIndex = 156;
            this.attachbutt.TextAlignment = System.Drawing.StringAlignment.Center;
            this.attachbutt.TextOffset = new System.Drawing.Point(0, 0);
            this.attachbutt.Click += new System.EventHandler(this.attachbutt_Click);
            // 
            // Email_Sender
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(654, 738);
            this.Controls.Add(this.attachbutt);
            this.Controls.Add(this.lstAttachments);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtTo);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.txtFrom);
            this.Controls.Add(this.txtBody);
            this.Controls.Add(this.txtSubject);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.label0);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Email_Sender";
            this.Text = "Email Sender";
            this.Load += new System.EventHandler(this.Email_Sender_Load);
            this.panel8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CuoreUI.Controls.cuiTextBox txtFrom;
        private CuoreUI.Controls.cuiTextBox txtBody;
        private CuoreUI.Controls.cuiTextBox txtSubject;
        private CuoreUI.Controls.cuiButton btnSend;
        private CuoreUI.Controls.cuiButton btnCancel;
        private System.Windows.Forms.Label label0;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.ComboBox txtTo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox lstAttachments;
        private CuoreUI.Controls.cuiButton attachbutt;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}