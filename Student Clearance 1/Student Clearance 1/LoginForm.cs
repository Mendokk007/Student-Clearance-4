using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;

namespace Student_Clearance_1
{
    public partial class LoginForm : Form
    {
        private readonly string _connectionString;

        public LoginForm()
        {
            InitializeComponent();

            string dbPath = Path.Combine(Application.StartupPath, "users.accdb");
            _connectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection connection = new OleDbConnection(_connectionString))
                {
                    connection.Open();

                    // Use brackets for reserved word PASSWORD
                    string query = "SELECT COUNT(*) FROM [users] WHERE [username] = ? AND [password] = ?";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("?", username);
                        command.Parameters.AddWithValue("?", password);

                        int result = Convert.ToInt32(command.ExecuteScalar());

                        if (result > 0)
                        {
                            HomeForm home = new HomeForm(_connectionString, username);
                            home.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login Error: " + ex.Message);
            }
        }

        // --- Delete Account Logic ---
        private void lblDeleteAccount_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter the username you wish to delete in the username field.", "Input Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show($"Are you sure you want to permanently delete account: {username}?",
                "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (OleDbConnection conn = new OleDbConnection(_connectionString))
                    {
                        conn.Open();
                        string deleteQuery = "DELETE FROM [users] WHERE [username] = ?";
                        using (OleDbCommand cmd = new OleDbCommand(deleteQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("?", username);
                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("Account deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txtUsername.Clear();
                                txtPassword.Clear();
                            }
                            else
                            {
                                MessageBox.Show("Account not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting account: " + ex.Message);
                }
            }
        }

        // --- Change Password Logic ---
        private void lblChangePassword_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string newPassword = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Please enter username and new password in the fields.", "Input Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show($"Are you sure you want to change password for account: {username}?",
                "Confirm Password Change", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (OleDbConnection conn = new OleDbConnection(_connectionString))
                    {
                        conn.Open();

                        // First check if user exists
                        string checkQuery = "SELECT COUNT(*) FROM [users] WHERE [username] = ?";
                        using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, conn))
                        {
                            checkCmd.Parameters.AddWithValue("?", username);
                            int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                            if (exists == 0)
                            {
                                MessageBox.Show("Account not found.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        // Update password - Use brackets for reserved word PASSWORD
                        string updateQuery = "UPDATE [users] SET [password] = ? WHERE [username] = ?";
                        using (OleDbCommand cmd = new OleDbCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("?", newPassword);
                            cmd.Parameters.AddWithValue("?", username);

                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("Password changed successfully!", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txtPassword.Clear();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error changing password: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- UI Event Handlers ---
        private void lblRegister_MouseEnter(object sender, EventArgs e) => lblRegister.ForeColor = Color.LightBlue;
        private void lblRegister_MouseLeave(object sender, EventArgs e) => lblRegister.ForeColor = Color.FromArgb(114, 137, 218);

        // Delete Account Hover Effects
        private void lblDeleteAccount_MouseEnter(object sender, EventArgs e) => lblDeleteAccount.ForeColor = Color.Salmon;
        private void lblDeleteAccount_MouseLeave(object sender, EventArgs e) => lblDeleteAccount.ForeColor = Color.IndianRed;

        // Change Password Hover Effects
        private void lblChangePassword_MouseEnter(object sender, EventArgs e) => lblChangePassword.ForeColor = Color.LightSeaGreen;
        private void lblChangePassword_MouseLeave(object sender, EventArgs e) => lblChangePassword.ForeColor = Color.Teal;

        private void btnLogin_MouseEnter(object sender, EventArgs e) => btnLogin.Size = new Size(110, 40);
        private void btnLogin_MouseLeave(object sender, EventArgs e) => btnLogin.Size = new Size(100, 35);

        private void lblRegister_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm(_connectionString);
            regForm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e) => Application.Exit();

        // Form Dragging
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private void titleBar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0xA1, 0x2, 0);
        }
    }
}