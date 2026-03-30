using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace Student_Clearance_1
{
    public partial class HomeForm : Form
    {
        private string _connectionString;
        private string _username;
        private string _studentId;

        public HomeForm(string connectionString, string username)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _username = username;

            lblUserGreeting.Text = "Welcome, " + username;

            LoadUserData();
            ApplyDiscordTheme();
        }

        private void LoadUserData()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(_connectionString))
                {
                    conn.Open();

                    // Get student_id from users table
                    string query = "SELECT [student_id] FROM [users] WHERE [username] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", _username);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            _studentId = result.ToString();
                        }
                        else
                        {
                            MessageBox.Show($"User '{_username}' not found in database.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.Close();
                            return;
                        }
                    }

                    // Ensure clearance_status table has student_id column
                    EnsureClearanceStatusHasStudentId(conn);

                    // Load clearance status
                    LoadClearanceStatus(conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading user data: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureClearanceStatusHasStudentId(OleDbConnection conn)
        {
            try
            {
                // Check if clearance_status has student_id column
                bool hasStudentId = false;
                string checkColumnsQuery = "SELECT * FROM [clearance_status]";
                using (OleDbCommand cmd = new OleDbCommand(checkColumnsQuery, conn))
                {
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            if (reader.GetName(i).ToLower() == "student_id")
                            {
                                hasStudentId = true;
                                break;
                            }
                        }
                    }
                }

                // If student_id doesn't exist, add it and migrate data
                if (!hasStudentId)
                {
                    // Add student_id column
                    string addColumnQuery = "ALTER TABLE [clearance_status] ADD COLUMN [student_id] TEXT(50)";
                    using (OleDbCommand alterCmd = new OleDbCommand(addColumnQuery, conn))
                    {
                        alterCmd.ExecuteNonQuery();
                    }

                    // Note: We won't migrate existing data since it would require linking user_id to student_id
                    // Instead, we'll just leave the new column and let new records use student_id
                }
            }
            catch (Exception ex)
            {
                // Silently handle - table might not exist yet
                System.Diagnostics.Debug.WriteLine($"Error in EnsureClearanceStatusHasStudentId: {ex.Message}");
            }
        }

        private void LoadClearanceStatus(OleDbConnection conn)
        {
            try
            {
                // Ensure clearance_status table exists with correct structure
                EnsureClearanceTableExists(conn);

                // Check if user has a record, if not create one
                string checkUserQuery = "SELECT COUNT(*) FROM [clearance_status] WHERE [student_id] = ?";
                using (OleDbCommand checkUserCmd = new OleDbCommand(checkUserQuery, conn))
                {
                    checkUserCmd.Parameters.AddWithValue("?", _studentId);
                    int userExists = Convert.ToInt32(checkUserCmd.ExecuteScalar());

                    if (userExists == 0)
                    {
                        string insertQuery = "INSERT INTO [clearance_status] ([student_id]) VALUES (?)";
                        using (OleDbCommand insertCmd = new OleDbCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("?", _studentId);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }

                // Load user's clearance status
                string loadQuery = @"SELECT [sao], [library], [cashier], [accounting], [records] 
                           FROM [clearance_status] WHERE [student_id] = ?";
                using (OleDbCommand loadCmd = new OleDbCommand(loadQuery, conn))
                {
                    loadCmd.Parameters.AddWithValue("?", _studentId);

                    using (OleDbDataReader reader = loadCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Add clearance items if not already added
                            if (clbClearance.Items.Count == 0)
                            {
                                clbClearance.Items.Add("SAO Clearance");
                                clbClearance.Items.Add("Library Clearance");
                                clbClearance.Items.Add("Cashier Clearance");
                                clbClearance.Items.Add("Accounting Clearance");
                                clbClearance.Items.Add("Records Clearance");
                            }

                            for (int i = 0; i < clbClearance.Items.Count && i < 5; i++)
                            {
                                object value = reader[i];
                                bool isChecked = (value != DBNull.Value) ? Convert.ToBoolean(value) : false;
                                clbClearance.SetItemChecked(i, isChecked);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading clearance status: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureClearanceTableExists(OleDbConnection conn)
        {
            try
            {
                // Try to query the table to see if it exists
                string testQuery = "SELECT COUNT(*) FROM [clearance_status]";
                using (OleDbCommand testCmd = new OleDbCommand(testQuery, conn))
                {
                    testCmd.ExecuteScalar();
                }
            }
            catch (OleDbException)
            {
                // Table doesn't exist, create it silently
                try
                {
                    string createTableQuery = @"CREATE TABLE [clearance_status] (
                [ID] COUNTER CONSTRAINT PrimaryKey PRIMARY KEY,
                [student_id] TEXT(50) NOT NULL,
                [sao] BIT,
                [library] BIT,
                [cashier] BIT,
                [accounting] BIT,
                [records] BIT)";

                    using (OleDbCommand createCmd = new OleDbCommand(createTableQuery, conn))
                    {
                        createCmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to create clearance_status table: " + ex.Message);
                }
            }
        }

        private void ApplyDiscordTheme()
        {
            this.btnLogout.MouseEnter += BtnLogout_MouseEnter;
            this.btnLogout.MouseLeave += BtnLogout_MouseLeave;
            this.btnBrowse.MouseEnter += BtnBrowse_MouseEnter;
            this.btnBrowse.MouseLeave += BtnBrowse_MouseLeave;
        }

        // Logout button hover effects
        private void BtnLogout_MouseEnter(object sender, EventArgs e)
        {
            btnLogout.BackColor = Color.FromArgb(94, 117, 198);
        }

        private void BtnLogout_MouseLeave(object sender, EventArgs e)
        {
            btnLogout.BackColor = Color.FromArgb(114, 137, 218);
        }

        // Browse button hover effects
        private void BtnBrowse_MouseEnter(object sender, EventArgs e)
        {
            btnBrowse.BackColor = Color.FromArgb(94, 117, 198);
        }

        private void BtnBrowse_MouseLeave(object sender, EventArgs e)
        {
            btnBrowse.BackColor = Color.FromArgb(114, 137, 218);
        }

        // LOGOUT BUTTON EVENT HANDLER
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?",
                "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }

        // BROWSE BUTTON EVENT HANDLER
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            MessageBox.Show("File upload feature coming soon!",
                "Feature in Development", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // CHECKED LIST BOX ITEM CHECK EVENT HANDLER
        private void clbClearance_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Uncomment this if you want to save to database when items are checked
            /*
            string item = clbClearance.Items[e.Index].ToString();
            bool isChecking = (e.NewValue == CheckState.Checked);
            
            try
            {
                using (OleDbConnection conn = new OleDbConnection(_connectionString))
                {
                    conn.Open();
                    string updateQuery = $"UPDATE [clearance_status] SET [{GetColumnName(item)}] = ? WHERE [student_id] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("?", isChecking);
                        cmd.Parameters.AddWithValue("?", _studentId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving status: " + ex.Message);
            }
            */
        }

        // Helper method for the commented code above
        private string GetColumnName(string item)
        {
            if (item.Contains("SAO")) return "sao";
            if (item.Contains("Library")) return "library";
            if (item.Contains("Cashier")) return "cashier";
            if (item.Contains("Accounting")) return "accounting";
            if (item.Contains("Records")) return "records";
            return "";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}