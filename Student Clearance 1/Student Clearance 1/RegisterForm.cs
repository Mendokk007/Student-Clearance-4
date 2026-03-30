using System;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Drawing;

namespace Student_Clearance_1
{
    public partial class RegisterForm : Form
    {
        private string _connectionString;

        public RegisterForm(string connectionString)
        {
            InitializeComponent();
            _connectionString = connectionString;

            // Attach mouse enter/leave events for button hover effects
            AttachButtonHoverEvents();
        }

        private void AttachButtonHoverEvents()
        {
            // Register button hover effects
            this.btnRegister.MouseEnter += BtnRegister_MouseEnter;
            this.btnRegister.MouseLeave += BtnRegister_MouseLeave;

            // Cancel button hover effects
            this.btnCancel.MouseEnter += BtnCancel_MouseEnter;
            this.btnCancel.MouseLeave += BtnCancel_MouseLeave;
        }

        // Register button hover effects
        private void BtnRegister_MouseEnter(object sender, EventArgs e)
        {
            this.btnRegister.BackColor = Color.FromArgb(94, 117, 198);
        }

        private void BtnRegister_MouseLeave(object sender, EventArgs e)
        {
            this.btnRegister.BackColor = Color.FromArgb(114, 137, 218);
        }

        // Cancel button hover effects
        private void BtnCancel_MouseEnter(object sender, EventArgs e)
        {
            this.btnCancel.BackColor = Color.FromArgb(94, 99, 107);
        }

        private void BtnCancel_MouseLeave(object sender, EventArgs e)
        {
            this.btnCancel.BackColor = Color.FromArgb(74, 79, 87);
        }

        /// <summary>
        /// Generates a sequential student ID in the format: STUDXXX
        /// Example: STUD001, STUD002, STUD003, etc.
        /// </summary>
        private string GenerateStudentId(OleDbConnection conn)
        {
            try
            {
                // Query to get the highest student ID number
                string query = "SELECT MAX([student_id]) FROM [users]";

                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    object result = cmd.ExecuteScalar();

                    int nextNumber = 1; // Default start if no records exist

                    if (result != null && result != DBNull.Value)
                    {
                        string lastId = result.ToString();

                        // Extract the number part (remove "STUD" prefix)
                        if (lastId.StartsWith("STUD") && lastId.Length > 4)
                        {
                            string numberStr = lastId.Substring(4); // Get everything after "STUD"
                            if (int.TryParse(numberStr, out int lastNumber))
                            {
                                nextNumber = lastNumber + 1;
                            }
                        }
                    }

                    // Format the number with leading zeros (3 digits)
                    return $"STUD{nextNumber:D3}";
                }
            }
            catch
            {
                // Fallback: Generate a timestamp-based ID if there's an error
                return $"STUD{DateTime.Now:yyyyMMddHHmmss}";
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string user = txtRegUsername.Text.Trim();
            string pass = txtRegPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please fill in all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pass != confirm)
            {
                MessageBox.Show("Passwords do not match!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection conn = new OleDbConnection(_connectionString))
                {
                    conn.Open();

                    // 1. Check for existing username
                    string checkQuery = "SELECT COUNT(*) FROM [users] WHERE [username] = ?";
                    using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("?", user);
                        int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (existingCount > 0)
                        {
                            MessageBox.Show("Username already taken.", "Duplicate User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // 2. Generate Student ID
                    string studentId = GenerateStudentId(conn);

                    // 3. Insert new user - Use brackets for reserved word PASSWORD
                    string insertQuery = "INSERT INTO [users] ([student_id], [username], [password]) VALUES (?, ?, ?)";
                    using (OleDbCommand insertCmd = new OleDbCommand(insertQuery, conn))
                    {
                        // ADD PARAMETERS IN THE EXACT ORDER OF THE '?' IN THE QUERY
                        insertCmd.Parameters.AddWithValue("?", studentId);
                        insertCmd.Parameters.AddWithValue("?", user);
                        insertCmd.Parameters.AddWithValue("?", pass);

                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show($"Registration Successful!\nStudent ID: {studentId}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}