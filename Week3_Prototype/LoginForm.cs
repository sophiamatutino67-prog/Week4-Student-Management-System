using System;
using System.IO;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class LoginForm : Form
    {
        public string SignedInUser { get; private set; } = string.Empty;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper db = new DatabaseHelper();
                if (db.ValidateLogin(username, password))
                {
                    SignedInUser = username;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    LogEvent("WARN", $"Failed login attempt for user: {username}");
                    MessageBox.Show("Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                LogEvent("ERROR", $"Login database error for user {username}: {ex.Message}");
                MessageBox.Show("Unable to connect to the database. Please try again.",
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter a username and password to register.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper db = new DatabaseHelper();
                if (db.CreateUser(username, password))
                {
                    MessageBox.Show("User registered securely! You can now log in.",
                        "Account Created",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                LogEvent("ERROR", $"Registration error for user {username}: {ex.Message}");
                MessageBox.Show("Unable to create user (username may already exist).",
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LogEvent(string level, string message)
        {
            try
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "StudentManagementSystem");
                Directory.CreateDirectory(folder);

                string logPath = Path.Combine(folder, "app.log");
                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] v{Application.ProductVersion} - {message}{Environment.NewLine}";
                File.AppendAllText(logPath, line);
            }
            catch
            {
                // Ignore logging errors so the app never crashes while logging
            }
        }
    }
}