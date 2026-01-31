namespace WinFormsApp2
{
    partial class MonthlyReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MonthlyReport));
            LblReportTitle = new Label();
            DtpReportMonth = new DateTimePicker();
            BtnGenerate = new Button();
            BtnSave = new Button();
            RtbReportOutput = new RichTextBox();
            BtnExit = new Button();
            LblMonthSelection = new Label();
            pictureBox1 = new PictureBox();
            LogoImage = new PictureBox();
            GenerateTooltip = new ToolTip(components);
            SaveTooltip = new ToolTip(components);
            CloseTooltip = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LogoImage).BeginInit();
            SuspendLayout();
            // 
            // LblReportTitle
            // 
            LblReportTitle.BackColor = Color.LightSalmon;
            LblReportTitle.Font = new Font("Cambria", 18F, FontStyle.Bold);
            LblReportTitle.Location = new Point(119, 20);
            LblReportTitle.Name = "LblReportTitle";
            LblReportTitle.Size = new Size(820, 56);
            LblReportTitle.TabIndex = 0;
            LblReportTitle.Text = "Monthly Sales Report";
            LblReportTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DtpReportMonth
            // 
            DtpReportMonth.CustomFormat = "yyyy-MM";
            DtpReportMonth.Font = new Font("Segoe UI", 12F);
            DtpReportMonth.Format = DateTimePickerFormat.Custom;
            DtpReportMonth.Location = new Point(43, 140);
            DtpReportMonth.Name = "DtpReportMonth";
            DtpReportMonth.Size = new Size(300, 50);
            DtpReportMonth.TabIndex = 1;
            // 
            // BtnGenerate
            // 
            BtnGenerate.BackColor = Color.Peru;
            BtnGenerate.Font = new Font("Cambria", 12F, FontStyle.Bold);
            BtnGenerate.Location = new Point(385, 130);
            BtnGenerate.Name = "BtnGenerate";
            BtnGenerate.Size = new Size(286, 60);
            BtnGenerate.TabIndex = 2;
            BtnGenerate.Text = "&Generate Report";
            GenerateTooltip.SetToolTip(BtnGenerate, "Please Click to Generate Report");
            BtnGenerate.UseVisualStyleBackColor = false;
            // 
            // BtnSave
            // 
            BtnSave.BackColor = Color.Peru;
            BtnSave.Font = new Font("Cambria", 12F, FontStyle.Bold);
            BtnSave.Location = new Point(72, 720);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(220, 60);
            BtnSave.TabIndex = 3;
            BtnSave.Text = "&Save";
            SaveTooltip.SetToolTip(BtnSave, "Please Click to Save the File");
            BtnSave.UseVisualStyleBackColor = false;
            // 
            // RtbReportOutput
            // 
            RtbReportOutput.BackColor = Color.LemonChiffon;
            RtbReportOutput.Font = new Font("Consolas", 10F);
            RtbReportOutput.Location = new Point(43, 220);
            RtbReportOutput.Name = "RtbReportOutput";
            RtbReportOutput.ReadOnly = true;
            RtbReportOutput.Size = new Size(980, 480);
            RtbReportOutput.TabIndex = 4;
            RtbReportOutput.Text = "";
            // 
            // BtnExit
            // 
            BtnExit.BackColor = Color.Peru;
            BtnExit.Font = new Font("Cambria", 12F, FontStyle.Bold);
            BtnExit.Location = new Point(755, 720);
            BtnExit.Name = "BtnExit";
            BtnExit.Size = new Size(200, 60);
            BtnExit.TabIndex = 5;
            BtnExit.Text = "&Close";
            CloseTooltip.SetToolTip(BtnExit, "Please Click to Close the Application");
            BtnExit.UseVisualStyleBackColor = false;
            // 
            // LblMonthSelection
            // 
            LblMonthSelection.AutoSize = true;
            LblMonthSelection.Font = new Font("Cambria", 12F, FontStyle.Bold);
            LblMonthSelection.Location = new Point(43, 95);
            LblMonthSelection.Name = "LblMonthSelection";
            LblMonthSelection.Size = new Size(215, 37);
            LblMonthSelection.TabIndex = 6;
            LblMonthSelection.Text = "Select Month:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(945, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(103, 58);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // LogoImage
            // 
            LogoImage.Image = (Image)resources.GetObject("LogoImage.Image");
            LogoImage.Location = new Point(12, 20);
            LogoImage.Name = "LogoImage";
            LogoImage.Size = new Size(101, 57);
            LogoImage.SizeMode = PictureBoxSizeMode.Zoom;
            LogoImage.TabIndex = 11;
            LogoImage.TabStop = false;
            // 
            // MonthlyReport
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1073, 811);
            Controls.Add(pictureBox1);
            Controls.Add(LogoImage);
            Controls.Add(LblMonthSelection);
            Controls.Add(BtnSave);
            Controls.Add(BtnExit);
            Controls.Add(RtbReportOutput);
            Controls.Add(BtnGenerate);
            Controls.Add(DtpReportMonth);
            Controls.Add(LblReportTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "MonthlyReport";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "The Rustic Oven - Monthly Report";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)LogoImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label LblReportTitle;
        private DateTimePicker DtpReportMonth;
        private Button BtnGenerate;
        private Button BtnSave;
        private RichTextBox RtbReportOutput;
        private Button BtnExit;
        private Label LblMonthSelection;
        private PictureBox pictureBox1;
        private PictureBox LogoImage;
        private ToolTip GenerateTooltip;
        private ToolTip SaveTooltip;
        private ToolTip CloseTooltip;
    }
}
