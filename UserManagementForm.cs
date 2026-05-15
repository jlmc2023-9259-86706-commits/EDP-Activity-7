using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PropertyManagement
{
    public class UserManagementForm : Form
    {
        private DataGridView gridUsers = null!;
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private TextBox txtPhone = null!;
        
        // --- NEW ROOM COMBOBOXES ---
        private ComboBox cmbRoomType = null!;
        private ComboBox cmbRoomNumber = null!;

        private Button btnAddUser = null!;
        private Button btnUpdate = null!;
        private Button btnToggleStatus = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;

        private Color PrimaryGreen = Color.FromArgb(46, 139, 87); // SeaGreen
        private Color BgWhite = Color.FromArgb(245, 250, 247);

        public UserManagementForm()
        {
            this.Text = "Lloyd's Apartment - User Management";
            this.Size = new Size(800, 650); // Increased height to fit new fields
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = BgWhite;

            InitializeCustomComponents();
            
            this.Load += (s, e) => {
                LoadUserData();
                RefreshAvailableRooms(); // Load available rooms on startup
            };
        }

        private void InitializeCustomComponents()
        {
            // --- HEADER ---
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = PrimaryGreen };
            Label lblTitle = new Label
            {
                Text = "Manage System Users & Tenants",
                Font = new Font("Poppins", 16, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 0, 0, 0)
            };
            pnlHeader.Controls.Add(lblTitle);
            this.Controls.Add(pnlHeader);

            // --- INPUT CONTROLS PANEL ---
            Panel pnlControls = new Panel { Dock = DockStyle.Top, Height = 190, BackColor = BgWhite }; // Taller panel

            // Row 1
            pnlControls.Controls.Add(new Label { Text = "Username:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Poppins", 10) });
            txtUsername = new TextBox { Location = new Point(110, 18), Width = 180, Font = new Font("Poppins", 10) };

            pnlControls.Controls.Add(new Label { Text = "Password:", Location = new Point(320, 20), AutoSize = true, Font = new Font("Poppins", 10) });
            txtPassword = new TextBox { Location = new Point(410, 18), Width = 180, Font = new Font("Poppins", 10) };

            // Row 2
            pnlControls.Controls.Add(new Label { Text = "Phone:", Location = new Point(20, 60), AutoSize = true, Font = new Font("Poppins", 10) });
            txtPhone = new TextBox { Location = new Point(110, 58), Width = 180, Font = new Font("Poppins", 10) };

            // --- NEW: ROOM TYPE DROPDOWN ---
            pnlControls.Controls.Add(new Label { Text = "Room Type:", Location = new Point(320, 60), AutoSize = true, Font = new Font("Poppins", 10) });
            cmbRoomType = new ComboBox { Location = new Point(410, 58), Width = 180, Font = new Font("Poppins", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRoomType.Items.AddRange(new string[] { "Studio Type", "Single Bedroom", "Two Bedroom", "Pent House" });

            // Row 3
            // --- NEW: ROOM NUMBER DROPDOWN ---
            pnlControls.Controls.Add(new Label { Text = "Room No:", Location = new Point(20, 100), AutoSize = true, Font = new Font("Poppins", 10) });
            cmbRoomNumber = new ComboBox { Location = new Point(110, 98), Width = 180, Font = new Font("Poppins", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            pnlControls.Controls.Add(txtUsername);
            pnlControls.Controls.Add(txtPassword);
            pnlControls.Controls.Add(txtPhone);
            pnlControls.Controls.Add(cmbRoomType);
            pnlControls.Controls.Add(cmbRoomNumber);

            // Buttons (Row 4)
            int btnY = 145; // Moved down to make room
            btnAddUser = CreateButton("Add User", 20, btnY);
            btnAddUser.Click += btnAddUser_Click;

            btnUpdate = CreateButton("Update", 140, btnY);
            btnUpdate.Click += btnUpdate_Click;

            btnToggleStatus = CreateButton("Toggle Status", 260, btnY);
            btnToggleStatus.Width = 130;
            btnToggleStatus.Click += btnToggleStatus_Click;

            pnlControls.Controls.Add(new Label { Text = "Search:", Location = new Point(410, btnY + 3), AutoSize = true, Font = new Font("Poppins", 10) });
            txtSearch = new TextBox { Location = new Point(480, btnY + 1), Width = 150, Font = new Font("Poppins", 10) };
            
            btnSearch = CreateButton("Search", 640, btnY);
            btnSearch.Width = 90;
            btnSearch.Click += btnSearch_Click;

            pnlControls.Controls.Add(btnAddUser);
            pnlControls.Controls.Add(btnUpdate);
            pnlControls.Controls.Add(btnToggleStatus);
            pnlControls.Controls.Add(txtSearch);
            pnlControls.Controls.Add(btnSearch);

            this.Controls.Add(pnlControls);

            // --- DATA GRID VIEW ---
            gridUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                Font = new Font("Poppins", 10)
            };
            gridUsers.ColumnHeadersDefaultCellStyle.BackColor = PrimaryGreen;
            gridUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridUsers.ColumnHeadersHeight = 40;
            
            gridUsers.SelectionChanged += GridUsers_SelectionChanged;

            this.Controls.Add(gridUsers);
            gridUsers.BringToFront();
        }

        private Button CreateButton(string text, int x, int y)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(110, 32),
                BackColor = PrimaryGreen,
                ForeColor = Color.White,
                Font = new Font("Poppins", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
        }

        // =========================================================
        // CORE DATABASE LOGIC & LOGGING
        // =========================================================

        // The Smart Validator: Checks the DB and ONLY shows rooms that are empty
        private void RefreshAvailableRooms(string ignoreUsername = "")
        {
            cmbRoomNumber.Items.Clear();
            List<string> allRooms = new List<string> { 
                "1A", "1B", "1C", "1D", "1E", "1F", 
                "2A", "2B", "2C", "2D", "2E", "2F", 
                "3A", "3B", "3C", "3D", "3E", "3F" 
            };

            try
            {
                // Query all taken rooms
                string sql = "SELECT RoomNumber FROM users WHERE RoomNumber IS NOT NULL AND RoomNumber != ''";
                
                // If we are editing a user, we shouldn't lock them out of the room they already own!
                if (!string.IsNullOrEmpty(ignoreUsername))
                {
                    sql += $" AND Username != '{ignoreUsername}'";
                }

                DataTable dt = new DatabaseConnection().ExecuteQuery(sql);
                
                // Remove taken rooms from the available list
                foreach (DataRow row in dt.Rows)
                {
                    string takenRoom = row["RoomNumber"].ToString() ?? "";
                    if (allRooms.Contains(takenRoom))
                    {
                        allRooms.Remove(takenRoom);
                    }
                }
            }
            catch { /* Fails silently if the Room columns haven't been added to the DB yet */ }

            cmbRoomNumber.Items.AddRange(allRooms.ToArray());
        }

        private void LoadUserData(string searchTerm = "")
        {
            try
            {
                // Added RoomType and RoomNumber to the Grid
                string sql = "SELECT UserID, Username, Password, Phone, RoomType, RoomNumber, Status FROM users";
                
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    string safeTerm = searchTerm.Replace("'", "''"); 
                    sql += $" WHERE Username LIKE '%{safeTerm}%' OR Phone LIKE '%{safeTerm}%'";
                }

                DataTable dt = new DatabaseConnection().ExecuteQuery(sql);
                gridUsers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
        }

        private void GridUsers_SelectionChanged(object? sender, EventArgs e)
        {
            if (gridUsers.CurrentRow != null)
            {
                string targetUser = gridUsers.CurrentRow.Cells["Username"].Value?.ToString() ?? "";
                
                txtUsername.Text = targetUser;
                txtPassword.Text = gridUsers.CurrentRow.Cells["Password"].Value?.ToString() ?? "";
                txtPhone.Text = gridUsers.CurrentRow.Cells["Phone"].Value?.ToString() ?? "";
                
                // Refresh the available rooms, ignoring the room this specific user currently holds
                RefreshAvailableRooms(targetUser);

                cmbRoomType.SelectedItem = gridUsers.CurrentRow.Cells["RoomType"].Value?.ToString() ?? "";
                cmbRoomNumber.SelectedItem = gridUsers.CurrentRow.Cells["RoomNumber"].Value?.ToString() ?? "";
            }
        }

        private void LogSystemAction(string actionType, string message)
        {
            try
            {
                string logSql = $"INSERT INTO logs (LogAction, LogMessage) VALUES ('{actionType}', '{message}')";
                new DatabaseConnection().ExecuteQuery(logSql);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Silent Log Error: " + ex.Message);
            }
        }

        // =========================================================
        // BUTTON CLICK EVENTS
        // =========================================================

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            LoadUserData(txtSearch.Text);
        }

        private void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username and Password are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rType = cmbRoomType.SelectedItem?.ToString() ?? "";
            string rNum = cmbRoomNumber.SelectedItem?.ToString() ?? "";

            try
            {
                string sql = $"INSERT INTO users (Username, Password, Phone, Status, RoomType, RoomNumber) " +
                             $"VALUES ('{txtUsername.Text}', '{txtPassword.Text}', '{txtPhone.Text}', 'Active', '{rType}', '{rNum}')";
                new DatabaseConnection().ExecuteQuery(sql);

                LogSystemAction("INSERT", $"Added new system user/tenant: {txtUsername.Text} to Room {rNum}");

                MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                txtSearch.Clear(); 
                LoadUserData(); 
                RefreshAvailableRooms(); // Refresh dropdown so the room is now gone
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null) return;

            string targetUser = gridUsers.CurrentRow.Cells["Username"].Value?.ToString() ?? "";
            string rType = cmbRoomType.SelectedItem?.ToString() ?? "";
            string rNum = cmbRoomNumber.SelectedItem?.ToString() ?? "";

            try
            {
                string sql = $"UPDATE users SET Password = '{txtPassword.Text}', Phone = '{txtPhone.Text}', " +
                             $"RoomType = '{rType}', RoomNumber = '{rNum}' WHERE Username = '{targetUser}'";
                new DatabaseConnection().ExecuteQuery(sql);

                LogSystemAction("UPDATE", $"Updated details for user: {targetUser} (Assigned to {rNum})");

                MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUserData(txtSearch.Text);
                RefreshAvailableRooms(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnToggleStatus_Click(object? sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null) return;

            string targetUser = gridUsers.CurrentRow.Cells["Username"].Value?.ToString() ?? "";
            string currentStatus = gridUsers.CurrentRow.Cells["Status"].Value?.ToString() ?? "";
            
            string newStatus = (currentStatus == "Active") ? "Inactive" : "Active";

            try
            {
                string sql = $"UPDATE users SET Status = '{newStatus}' WHERE Username = '{targetUser}'";
                new DatabaseConnection().ExecuteQuery(sql);

                LogSystemAction("STATUS", $"Changed account status to {newStatus} for user: {targetUser}");

                MessageBox.Show($"User status updated to {newStatus}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUserData(txtSearch.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}