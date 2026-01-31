#nullable disable
using System;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Login : Form
    {
        private const string CorrectPassword = "bakery123"; // Hardcoded password for simplicity
        private int remainingAttempts = 3; // Allow 3 login attempts
        private const string PasswordHint = "bakery123"; // A hint for the password

        public Login()
        {
            InitializeComponent();
            // Hook up the button click events
            this.BtnLogin.Click += BtnLogin_Click;
            this.BtnExit.Click += BtnExit_Click;
            this.LblPasswordHint.Click += LblPasswordHint_Click; // Optional: Clicking on the hint label will show the hint
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string enteredPassword = TxtPassword.Text.Trim(); // Only password will be checked

            // Basic validation: Check if password field is empty
            if (string.IsNullOrEmpty(enteredPassword))
            {
                MessageBox.Show("Please enter your password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check the entered password
            if (enteredPassword == CorrectPassword)
            {
                MessageBox.Show("Login Successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open the MainForm (POS system)
                RusticPOS posSystem = new RusticPOS();
                posSystem.Show();
                this.Hide(); // Hide login form after successful login
            }
            else
            {
                remainingAttempts--; // Decrement the remaining attempts

                if (remainingAttempts > 0)
                {
                    MessageBox.Show($"Invalid password. You have {remainingAttempts} attempts left.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    TxtPassword.Clear(); // Clear the password field
                    TxtPassword.Focus(); // Focus back to the password field
                }
                else
                {
                    MessageBox.Show("You have reached the maximum number of attempts. The system will now exit.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit(); // Exit the application after 3 failed attempts
                }
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Exit the application when the exit button is clicked
        }

        // Optional: Show password hint when the user clicks on the hint label
        private void LblPasswordHint_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Password Hint: {PasswordHint}", "Password Hint", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
