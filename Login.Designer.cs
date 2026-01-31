namespace WinFormsApp2
{
    partial class Login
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            LblWelcome = new Label();
            TxtUsername = new TextBox();
            TxtPassword = new TextBox();
            BtnLogin = new Button();
            LblUser = new Label();
            LblPass = new Label();
            BtnExit = new Button();
            LblPasswordHint = new Label();
            LogoImage1 = new PictureBox();
            pictureBox1 = new PictureBox();
            LoginTooltip = new ToolTip(components);
            ExitTooltip = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)LogoImage1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // LblWelcome
            // 
            LblWelcome.AutoSize = true;
            LblWelcome.BackColor = Color.LightSalmon;
            LblWelcome.Font = new Font("Cambria", 22F, FontStyle.Bold);
            LblWelcome.Location = new Point(91, 40);
            LblWelcome.Name = "LblWelcome";
            LblWelcome.Size = new Size(466, 69);
            LblWelcome.TabIndex = 0;
            LblWelcome.Text = "The Rustic Oven";
            // 
            // TxtUsername
            // 
            TxtUsername.Font = new Font("Segoe UI", 12F);
            TxtUsername.Location = new Point(80, 180);
            TxtUsername.Name = "TxtUsername";
            TxtUsername.Size = new Size(440, 50);
            TxtUsername.TabIndex = 1;
            // 
            // TxtPassword
            // 
            TxtPassword.Font = new Font("Segoe UI", 12F);
            TxtPassword.Location = new Point(80, 300);
            TxtPassword.Name = "TxtPassword";
            TxtPassword.PasswordChar = '●';
            TxtPassword.Size = new Size(440, 50);
            TxtPassword.TabIndex = 2;
            // 
            // BtnLogin
            // 
            BtnLogin.BackColor = Color.Peru;
            BtnLogin.Font = new Font("Cambria", 12F, FontStyle.Bold);
            BtnLogin.Location = new Point(69, 463);
            BtnLogin.Name = "BtnLogin";
            BtnLogin.Size = new Size(200, 70);
            BtnLogin.TabIndex = 3;
            BtnLogin.Text = "&Login";
            LoginTooltip.SetToolTip(BtnLogin, "Please Click to Login\r\n\r\n");
            BtnLogin.UseVisualStyleBackColor = false;
            // 
            // LblUser
            // 
            LblUser.AutoSize = true;
            LblUser.Font = new Font("Cambria", 12F, FontStyle.Bold);
            LblUser.Location = new Point(80, 140);
            LblUser.Name = "LblUser";
            LblUser.Size = new Size(176, 37);
            LblUser.TabIndex = 4;
            LblUser.Text = "Username:";
            // 
            // LblPass
            // 
            LblPass.AutoSize = true;
            LblPass.Font = new Font("Cambria", 12F, FontStyle.Bold);
            LblPass.Location = new Point(80, 260);
            LblPass.Name = "LblPass";
            LblPass.Size = new Size(169, 37);
            LblPass.TabIndex = 5;
            LblPass.Text = "Password:";
            // 
            // BtnExit
            // 
            BtnExit.BackColor = Color.Peru;
            BtnExit.Font = new Font("Cambria", 12F, FontStyle.Bold);
            BtnExit.Location = new Point(320, 463);
            BtnExit.Name = "BtnExit";
            BtnExit.Size = new Size(200, 70);
            BtnExit.TabIndex = 6;
            BtnExit.Text = "&Exit";
            ExitTooltip.SetToolTip(BtnExit, "Please Click to Exit");
            BtnExit.UseVisualStyleBackColor = false;
            // 
            // LblPasswordHint
            // 
            LblPasswordHint.AutoSize = true;
            LblPasswordHint.Cursor = Cursors.Hand;
            LblPasswordHint.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblPasswordHint.ForeColor = Color.Peru;
            LblPasswordHint.Location = new Point(80, 360);
            LblPasswordHint.Name = "LblPasswordHint";
            LblPasswordHint.Size = new Size(284, 32);
            LblPasswordHint.TabIndex = 4;
            LblPasswordHint.Text = "Click for password hint";
            LblPasswordHint.Click += LblPasswordHint_Click;
            // 
            // LogoImage1
            // 
            LogoImage1.Image = (Image)resources.GetObject("LogoImage1.Image");
            LogoImage1.Location = new Point(12, 40);
            LogoImage1.Name = "LogoImage1";
            LogoImage1.Size = new Size(52, 62);
            LogoImage1.SizeMode = PictureBoxSizeMode.Zoom;
            LogoImage1.TabIndex = 7;
            LogoImage1.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(577, 40);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 62);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(641, 582);
            Controls.Add(pictureBox1);
            Controls.Add(LogoImage1);
            Controls.Add(LblPasswordHint);
            Controls.Add(BtnExit);
            Controls.Add(LblPass);
            Controls.Add(LblUser);
            Controls.Add(BtnLogin);
            Controls.Add(TxtPassword);
            Controls.Add(TxtUsername);
            Controls.Add(LblWelcome);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bakery Login";
            ((System.ComponentModel.ISupportInitialize)LogoImage1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblWelcome;
        private TextBox TxtUsername;
        private TextBox TxtPassword;
        private Button BtnLogin;
        private Label LblUser;
        private Label LblPass;
        private Button BtnExit;
        private Label LblPasswordHint; // Declare the hint label
        private PictureBox LogoImage1;
        private ToolTip LoginTooltip;
        private PictureBox pictureBox1;
        private ToolTip ExitTooltip;
    }
}
