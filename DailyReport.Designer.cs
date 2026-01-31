namespace WinFormsApp2
{
    partial class DailyReport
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DailyReport));
            LblTitle = new Label();
            DtpReportDate = new DateTimePicker();
            BtnGenerate = new Button();
            RtbReportOutput = new RichTextBox();
            BtnExit = new Button();
            LblSelectDate = new Label();
            BtnSave = new Button();
            LogoImage = new PictureBox();
            pictureBox1 = new PictureBox();
            GenerateTooltip = new ToolStrip();
            SaveTooltip = new ToolTip(components);
            CloseTooltip = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)LogoImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // LblTitle
            // 
            LblTitle.BackColor = Color.LightSalmon;
            LblTitle.Font = new Font("Cambria", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitle.Location = new Point(12, 20);
            LblTitle.Name = "LblTitle";
            LblTitle.Size = new Size(1026, 67);
            LblTitle.TabIndex = 0;
            LblTitle.Text = "Daily Sales Report";
            LblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DtpReportDate
            // 
            DtpReportDate.CustomFormat = "yyyy-MM-dd";
            DtpReportDate.Font = new Font("Cambria", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DtpReportDate.Format = DateTimePickerFormat.Custom;
            DtpReportDate.Location = new Point(43, 140);
            DtpReportDate.Name = "DtpReportDate";
            DtpReportDate.Size = new Size(400, 45);
            DtpReportDate.TabIndex = 1;
            // 
            // BtnGenerate
            // 
            BtnGenerate.BackColor = Color.Peru;
            BtnGenerate.Font = new Font("Cambria", 12F, FontStyle.Bold);
            BtnGenerate.ImageAlign = ContentAlignment.BottomCenter;
            BtnGenerate.Location = new Point(543, 137);
            BtnGenerate.Name = "BtnGenerate";
            BtnGenerate.Size = new Size(294, 54);
            BtnGenerate.TabIndex = 2;
            BtnGenerate.Text = "&Generate Report";
            BtnGenerate.UseVisualStyleBackColor = false;
            // 
            // RtbReportOutput
            // 
            RtbReportOutput.BackColor = Color.LemonChiffon;
            RtbReportOutput.Font = new Font("Cambria", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RtbReportOutput.Location = new Point(43, 220);
            RtbReportOutput.Name = "RtbReportOutput";
            RtbReportOutput.ReadOnly = true;
            RtbReportOutput.Size = new Size(980, 480);
            RtbReportOutput.TabIndex = 3;
            RtbReportOutput.Text = "";
            // 
            // BtnExit
            // 
            BtnExit.BackColor = Color.Peru;
            BtnExit.Font = new Font("Cambria", 12F, FontStyle.Bold);
            BtnExit.Location = new Point(660, 720);
            BtnExit.Name = "BtnExit";
            BtnExit.Size = new Size(200, 60);
            BtnExit.TabIndex = 4;
            BtnExit.Text = "&Close";
            CloseTooltip.SetToolTip(BtnExit, "Please Close the Analytics");
            BtnExit.UseVisualStyleBackColor = false;
            // 
            // LblSelectDate
            // 
            LblSelectDate.AutoSize = true;
            LblSelectDate.Font = new Font("Cambria", 12F, FontStyle.Bold);
            LblSelectDate.Location = new Point(43, 95);
            LblSelectDate.Name = "LblSelectDate";
            LblSelectDate.Size = new Size(189, 37);
            LblSelectDate.TabIndex = 5;
            LblSelectDate.Text = "Select Date:";
            // 
            // BtnSave
            // 
            BtnSave.BackColor = Color.Peru;
            BtnSave.Font = new Font("Cambria", 12F, FontStyle.Bold);
            BtnSave.Location = new Point(243, 720);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(200, 60);
            BtnSave.TabIndex = 6;
            BtnSave.Text = "&Save";
            SaveTooltip.SetToolTip(BtnSave, "Please Click to Save the File");
            BtnSave.UseVisualStyleBackColor = false;
            // 
            // LogoImage
            // 
            LogoImage.Image = (Image)resources.GetObject("LogoImage.Image");
            LogoImage.Location = new Point(24, 20);
            LogoImage.Name = "LogoImage";
            LogoImage.Size = new Size(101, 57);
            LogoImage.SizeMode = PictureBoxSizeMode.Zoom;
            LogoImage.TabIndex = 7;
            LogoImage.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(935, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(103, 58);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // GenerateTooltip
            // 
            GenerateTooltip.ImageScalingSize = new Size(32, 32);
            GenerateTooltip.Location = new Point(0, 0);
            GenerateTooltip.Name = "GenerateTooltip";
            GenerateTooltip.Size = new Size(1073, 25);
            GenerateTooltip.TabIndex = 9;
            GenerateTooltip.Text = "Please Click to Generate Report";
            // 
            // DailyReport
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1073, 811);
            Controls.Add(GenerateTooltip);
            Controls.Add(pictureBox1);
            Controls.Add(LogoImage);
            Controls.Add(BtnSave);
            Controls.Add(LblSelectDate);
            Controls.Add(BtnExit);
            Controls.Add(RtbReportOutput);
            Controls.Add(BtnGenerate);
            Controls.Add(DtpReportDate);
            Controls.Add(LblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "DailyReport";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "The Rustic Oven - Daily Report";
            ((System.ComponentModel.ISupportInitialize)LogoImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblTitle;
        private DateTimePicker DtpReportDate;
        private Button BtnGenerate;
        private RichTextBox RtbReportOutput;
        private Button BtnExit;
        private Label LblSelectDate;
        private Button BtnSave;
        private PictureBox LogoImage;
        private PictureBox pictureBox1;
        private ToolTip SaveTooltip;
        private ToolStrip GenerateTooltip;
        private ToolTip CloseTooltip;
    }
}