using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PropertyManagement
{
    public class DashboardForm : Form
    {
        private DataGridView gridMain;
        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblSystemName;
        
        // Bicol University / BICOLLECTIVE Green Palette
        private Color PrimaryGreen = Color.FromArgb(46, 139, 87);
        private Color SidebarGreen = Color.FromArgb(34, 94, 60);
        private Color BgWhite = Color.FromArgb(245, 250, 247);

        public DashboardForm()
        {
            // Form Setup
            this.Text = "Lloyd's Apartment Management System - Dashboard";
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = BgWhite;

            // Poppins Font Setup
            Font poppinsTitle = new Font("Poppins", 12, FontStyle.Bold);
            Font poppinsHeader = new Font("Poppins", 18, FontStyle.Bold);
            Font poppinsButton = new Font("Poppins", 10, FontStyle.Bold);

            // 1. Sidebar Panel (Left Side)
            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = SidebarGreen };
            
            lblSystemName = new Label 
            { 
                Text = "Lloyd's Apartment\nManagement System", 
                Font = poppinsTitle, ForeColor = Color.White,
                Top = 30, Left = 15, Width = 200, Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSidebar.Controls.Add(lblSystemName);

            // --- LEFT SIDE NAVIGATION BUTTONS ---

            // Button 1: Manage Tenants
            Button btnTenants = CreateNavButton("Tenant Overview", 120, poppinsButton);
            btnTenants.Click += (s, e) => LoadTenantData();
            pnlSidebar.Controls.Add(btnTenants);

            // Button 2: Generate Reports
            Button btnReports = CreateNavButton("Generate Reports", 180, poppinsButton);
            btnReports.Click += (s, e) => {
                ReportForm report = new ReportForm();
                report.ShowDialog();
            };
            pnlSidebar.Controls.Add(btnReports);

            // Button 3: Manage Users
            Button btnUsers = CreateNavButton("Manage Users", 240, poppinsButton);
            btnUsers.Click += (s, e) => {
                UserManagementForm userForm = new UserManagementForm();
                userForm.ShowDialog();
                // Refresh the dashboard grid when they close the user management form
                // so new room assignments show up immediately!
                LoadTenantData(); 
            };
            pnlSidebar.Controls.Add(btnUsers);

            // Logout Button (Bottom of Sidebar)
            Button btnLogout = CreateNavButton("Logout", 540, poppinsButton);
            btnLogout.BackColor = Color.FromArgb(200, 50, 50);
            btnLogout.Click += (s, e) => this.Close();
            pnlSidebar.Controls.Add(btnLogout);

            // 2. Header Panel (Top Side)
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            lblHeaderTitle = new Label 
            { 
                Text = "Tenant Overview", 
                Font = poppinsHeader, ForeColor = SidebarGreen,
                Left = 30, Top = 20, Width = 500 
            };
            pnlHeader.Controls.Add(lblHeaderTitle);

            // 3. Main DataGrid (Central Content)
            gridMain = new DataGridView 
            { 
                Dock = DockStyle.Fill, 
                BackgroundColor = BgWhite,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            gridMain.ColumnHeadersDefaultCellStyle.BackColor = PrimaryGreen;
            gridMain.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridMain.ColumnHeadersDefaultCellStyle.Font = poppinsButton;
            gridMain.ColumnHeadersHeight = 45;

            // Add Panels to Form
            this.Controls.Add(gridMain);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);

            // Initial Load when app opens
            this.Load += (s, e) => LoadTenantData();
        }

        private void LoadTenantData()
        {
            lblHeaderTitle.Text = "Tenant Overview"; 
            try 
            {
                DatabaseConnection db = new DatabaseConnection();
                // Pulls active users who have been assigned a room from the users table
                string sql = @"SELECT Username AS TenantName, Phone AS ContactNumber, RoomType, RoomNumber 
                               FROM users 
                               WHERE Status = 'Active' 
                               AND RoomNumber IS NOT NULL AND RoomNumber != ''
                               ORDER BY RoomNumber ASC";
                
                gridMain.DataSource = db.ExecuteQuery(sql);
            } 
            catch (Exception ex) 
            { 
                MessageBox.Show("Error: " + ex.Message); 
            }
        }

        private void LoadReportData()
        {
            lblHeaderTitle.Text = "Financial Reports";
            try 
            {
                DatabaseConnection db = new DatabaseConnection();
                // Pulls from your Activity3 View
                gridMain.DataSource = db.ExecuteQuery("SELECT * FROM view_AllPayments");
            } 
            catch (Exception ex) 
            { 
                MessageBox.Show("Error: " + ex.Message); 
            }
        }

        private Button CreateNavButton(string text, int top, Font font)
        {
            return new Button 
            { 
                Text = text, Top = top, Left = 15, Width = 200, Height = 50, 
                FlatStyle = FlatStyle.Flat, BackColor = PrimaryGreen, 
                ForeColor = Color.White, Font = font, Cursor = Cursors.Hand
            };
        }
    }
}