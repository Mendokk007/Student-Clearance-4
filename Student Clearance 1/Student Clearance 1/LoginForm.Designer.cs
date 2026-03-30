namespace Student_Clearance_1
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel titleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblRegister;
        private System.Windows.Forms.Label lblDeleteAccount;
        private System.Windows.Forms.Label lblChangePassword;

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
            this.components = new System.ComponentModel.Container();
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.BackColor = System.Drawing.Color.FromArgb(54, 57, 63);
            this.ClientSize = new System.Drawing.Size(350, 250);
            this.Text = "Login";
            this.Name = "LoginForm";

            // Title Bar
            this.titleBar = new System.Windows.Forms.Panel();
            this.titleBar.BackColor = System.Drawing.Color.FromArgb(44, 47, 51);
            this.titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleBar.Height = 35;
            this.titleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.titleBar_MouseDown);
            this.Controls.Add(this.titleBar);

            // Title Label
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTitle.Text = "Login";
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(10, 8);
            this.lblTitle.AutoSize = true;
            this.titleBar.Controls.Add(this.lblTitle);

            // Close Button
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClose.Text = "X";
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(114, 137, 218);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.Size = new System.Drawing.Size(35, 30);
            this.btnClose.Location = new System.Drawing.Point(310, 2);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.titleBar.Controls.Add(this.btnClose);

            // Username Label
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(30, 70);
            this.lblUsername.ForeColor = System.Drawing.Color.White;
            this.lblUsername.Text = "Username:";
            this.Controls.Add(this.lblUsername);

            // Username Textbox
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtUsername.Location = new System.Drawing.Point(130, 67);
            this.txtUsername.Size = new System.Drawing.Size(180, 22);
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(64, 68, 75);
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.txtUsername);

            // Password Label
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(30, 110);
            this.lblPassword.ForeColor = System.Drawing.Color.White;
            this.lblPassword.Text = "Password:";
            this.Controls.Add(this.lblPassword);

            // Password Textbox
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtPassword.Location = new System.Drawing.Point(130, 107);
            this.txtPassword.Size = new System.Drawing.Size(180, 22);
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(64, 68, 75);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.UseSystemPasswordChar = true;
            this.Controls.Add(this.txtPassword);

            // Login Button
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnLogin.Location = new System.Drawing.Point(130, 150);
            this.btnLogin.Size = new System.Drawing.Size(100, 35);
            this.btnLogin.Text = "Login";
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(114, 137, 218);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnLogin.MouseEnter += new System.EventHandler(this.btnLogin_MouseEnter);
            this.btnLogin.MouseLeave += new System.EventHandler(this.btnLogin_MouseLeave);
            this.Controls.Add(this.btnLogin);

            // Register Link (Centered)
            this.lblRegister = new System.Windows.Forms.Label();
            this.lblRegister.AutoSize = true;
            this.lblRegister.ForeColor = System.Drawing.Color.FromArgb(114, 137, 218);
            this.lblRegister.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Underline);
            this.lblRegister.Location = new System.Drawing.Point(100, 195);
            this.lblRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblRegister.Text = "Don't have an account? Register";
            this.lblRegister.Click += new System.EventHandler(this.lblRegister_Click);
            this.lblRegister.MouseEnter += new System.EventHandler(this.lblRegister_MouseEnter);
            this.lblRegister.MouseLeave += new System.EventHandler(this.lblRegister_MouseLeave);
            this.Controls.Add(this.lblRegister);

            // Delete Account Link
            this.lblDeleteAccount = new System.Windows.Forms.Label();
            this.lblDeleteAccount.AutoSize = true;
            this.lblDeleteAccount.ForeColor = System.Drawing.Color.IndianRed;
            this.lblDeleteAccount.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblDeleteAccount.Location = new System.Drawing.Point(5, 230);
            this.lblDeleteAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDeleteAccount.Text = "Delete Account";
            this.lblDeleteAccount.Click += new System.EventHandler(this.lblDeleteAccount_Click);
            this.lblDeleteAccount.MouseEnter += new System.EventHandler(this.lblDeleteAccount_MouseEnter);
            this.lblDeleteAccount.MouseLeave += new System.EventHandler(this.lblDeleteAccount_MouseLeave);
            this.Controls.Add(this.lblDeleteAccount);

            // Change Password Link
            this.lblChangePassword = new System.Windows.Forms.Label();
            this.lblChangePassword.AutoSize = true;
            this.lblChangePassword.ForeColor = System.Drawing.Color.Teal;
            this.lblChangePassword.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblChangePassword.Location = new System.Drawing.Point(90, 230);
            this.lblChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblChangePassword.Text = "Change Password";
            this.lblChangePassword.Click += new System.EventHandler(this.lblChangePassword_Click);
            this.lblChangePassword.MouseEnter += new System.EventHandler(this.lblChangePassword_MouseEnter);
            this.lblChangePassword.MouseLeave += new System.EventHandler(this.lblChangePassword_MouseLeave);
            this.Controls.Add(this.lblChangePassword);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}