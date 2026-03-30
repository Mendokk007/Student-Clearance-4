namespace Student_Clearance_1
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;

        // Control declarations
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblSystemTitle;
        private System.Windows.Forms.Label lblUserGreeting;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.CheckedListBox clbClearance;
        private System.Windows.Forms.Panel pnlUpload;
        private System.Windows.Forms.Label lblUploadTitle;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblUploadHint;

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
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblSystemTitle = new System.Windows.Forms.Label();
            this.lblUserGreeting = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.clbClearance = new System.Windows.Forms.CheckedListBox();
            this.pnlUpload = new System.Windows.Forms.Panel();
            this.lblUploadTitle = new System.Windows.Forms.Label();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblUploadHint = new System.Windows.Forms.Label();
            this.pnlTopBar.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlUpload.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlTopBar (Discord Dark Header)
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(47, 49, 54); // Discord darker
            this.pnlTopBar.Controls.Add(this.lblSystemTitle);
            this.pnlTopBar.Controls.Add(this.lblUserGreeting);
            this.pnlTopBar.Controls.Add(this.btnLogout);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(800, 80);
            this.pnlTopBar.TabIndex = 0;

            // 
            // lblSystemTitle
            // 
            this.lblSystemTitle.AutoSize = true;
            this.lblSystemTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblSystemTitle.ForeColor = System.Drawing.Color.White;
            this.lblSystemTitle.Location = new System.Drawing.Point(20, 15);
            this.lblSystemTitle.Name = "lblSystemTitle";
            this.lblSystemTitle.Size = new System.Drawing.Size(330, 30);
            this.lblSystemTitle.TabIndex = 1;
            this.lblSystemTitle.Text = "ONLINE CLEARANCE SYSTEM";

            // 
            // lblUserGreeting
            // 
            this.lblUserGreeting.AutoSize = true;
            this.lblUserGreeting.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUserGreeting.ForeColor = System.Drawing.Color.FromArgb(185, 187, 190); // Discord gray
            this.lblUserGreeting.Location = new System.Drawing.Point(22, 50);
            this.lblUserGreeting.Name = "lblUserGreeting";
            this.lblUserGreeting.Size = new System.Drawing.Size(111, 19);
            this.lblUserGreeting.TabIndex = 2;
            this.lblUserGreeting.Text = "Welcome, Student";

            // 
            // btnLogout (Discord Blurple Button)
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(114, 137, 218); // Discord blurple
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(690, 40);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(90, 30);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // REMOVED: MouseEnter and MouseLeave event handlers from designer

            // 
            // pnlStatus (Clearance Status Panel)
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(47, 49, 54); // Discord dark
            this.pnlStatus.Controls.Add(this.lblStatusTitle);
            this.pnlStatus.Controls.Add(this.clbClearance);
            this.pnlStatus.Location = new System.Drawing.Point(30, 100);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(350, 350);
            this.pnlStatus.TabIndex = 4;

            // 
            // lblStatusTitle
            // 
            this.lblStatusTitle.AutoSize = true;
            this.lblStatusTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatusTitle.ForeColor = System.Drawing.Color.White;
            this.lblStatusTitle.Location = new System.Drawing.Point(15, 15);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Size = new System.Drawing.Size(139, 21);
            this.lblStatusTitle.TabIndex = 5;
            this.lblStatusTitle.Text = "Clearance Status";

            // 
            // clbClearance (Discord Styled Checklist)
            // 
            this.clbClearance.BackColor = System.Drawing.Color.FromArgb(64, 68, 75); // Discord input background
            this.clbClearance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clbClearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.clbClearance.ForeColor = System.Drawing.Color.White;
            this.clbClearance.FormattingEnabled = true;
            this.clbClearance.Items.AddRange(new object[] {
                "SAO - Student Affairs Office",
                "Library",
                "Cashier",
                "Accounting",
                "Records"});
            this.clbClearance.Location = new System.Drawing.Point(15, 45);
            this.clbClearance.Name = "clbClearance";
            this.clbClearance.Size = new System.Drawing.Size(320, 280);
            this.clbClearance.TabIndex = 6;
            this.clbClearance.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbClearance_ItemCheck);

            // 
            // pnlUpload (Document Upload Panel)
            // 
            this.pnlUpload.BackColor = System.Drawing.Color.FromArgb(47, 49, 54);
            this.pnlUpload.Controls.Add(this.lblUploadTitle);
            this.pnlUpload.Controls.Add(this.btnBrowse);
            this.pnlUpload.Controls.Add(this.lblUploadHint);
            this.pnlUpload.Location = new System.Drawing.Point(420, 100);
            this.pnlUpload.Name = "pnlUpload";
            this.pnlUpload.Size = new System.Drawing.Size(350, 350);
            this.pnlUpload.TabIndex = 7;

            // 
            // lblUploadTitle
            // 
            this.lblUploadTitle.AutoSize = true;
            this.lblUploadTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUploadTitle.ForeColor = System.Drawing.Color.White;
            this.lblUploadTitle.Location = new System.Drawing.Point(15, 15);
            this.lblUploadTitle.Name = "lblUploadTitle";
            this.lblUploadTitle.Size = new System.Drawing.Size(145, 21);
            this.lblUploadTitle.TabIndex = 8;
            this.lblUploadTitle.Text = "Upload Documents";

            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(114, 137, 218);
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Location = new System.Drawing.Point(65, 150);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(220, 40);
            this.btnBrowse.TabIndex = 9;
            this.btnBrowse.Text = "Browse Files";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // REMOVED: MouseEnter and MouseLeave event handlers from designer

            // 
            // lblUploadHint
            // 
            this.lblUploadHint.AutoSize = true;
            this.lblUploadHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUploadHint.ForeColor = System.Drawing.Color.FromArgb(142, 146, 151); // Discord gray
            this.lblUploadHint.Location = new System.Drawing.Point(35, 210);
            this.lblUploadHint.Name = "lblUploadHint";
            this.lblUploadHint.Size = new System.Drawing.Size(281, 15);
            this.lblUploadHint.TabIndex = 10;
            this.lblUploadHint.Text = "Supported: PDF, JPG, PNG (Function coming soon)";

            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(32, 34, 37); // Discord dark background
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.pnlUpload);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlTopBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "HomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard - Online Clearance System";
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlUpload.ResumeLayout(false);
            this.pnlUpload.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}