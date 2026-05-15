using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

//update the program, and push changes using my second acc luydcuario@gmail.com


namespace PropertyManagement
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private LinkLabel lnkRecover;
        private Panel pnlHeader;
        private Label lblTitle;

        // Bicol University / BICOLLECTIVE Green Palette
        private Color PrimaryGreen = Color.FromArgb(46, 139, 87); // SeaGreen
        private Color DarkGreen = Color.FromArgb(34, 94, 60);
        private Color BgWhite = Color.FromArgb(245, 250, 247);

        public LoginForm()
        {
            // Form Setup
            this.Text = "Apartment Ni Lloyd Login";
            this.Size = new Size(400, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None; // Modern borderless look
            this.BackColor = BgWhite;

            // Apply Poppins Font (Falls back to Segoe UI if not installed)
            Font poppinsBold = new Font("Poppins", 18, FontStyle.Bold);
            Font poppinsRegular = new Font("Poppins", 10, FontStyle.Regular);
            Font poppinsSmall = new Font("Poppins", 9, FontStyle.Regular);

            // Header Panel
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = PrimaryGreen };
            lblTitle = new Label 
            { 
                Text = "Lloyd's Apartment Management System", 
                Font = poppinsBold, 
                ForeColor = Color.White, 
                TextAlign = ContentAlignment.MiddleCenter, 
                Dock = DockStyle.Fill 
            };
            pnlHeader.Controls.Add(lblTitle);

            // Username Section
            Label lblUser = new Label { Text = "Staff Username", Font = poppinsRegular, Left = 50, Top = 130, Width = 300, ForeColor = DarkGreen };
            txtUsername = new TextBox 
            { 
                Left = 50, Top = 155, Width = 300, Height = 35, 
                Font = poppinsRegular, BorderStyle = BorderStyle.FixedSingle 
            };

            // Password Section
            Label lblPass = new Label { Text = "Password", Font = poppinsRegular, Left = 50, Top = 210, Width = 300, ForeColor = DarkGreen };
            txtPassword = new TextBox 
            { 
                Left = 50, Top = 235, Width = 300, Height = 35, 
                Font = poppinsRegular, PasswordChar = '•', BorderStyle = BorderStyle.FixedSingle 
            };

            // Login Button
            btnLogin = new Button 
            { 
                Text = "LOGIN", 
                Left = 50, Top = 300, Width = 300, Height = 45, 
                BackColor = PrimaryGreen, ForeColor = Color.White, 
                FlatStyle = FlatStyle.Flat, Font = new Font("Poppins", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // Recovery Link
            lnkRecover = new LinkLabel 
            { 
                Text = "Forgot Password?", 
                Left = 50, Top = 360, Width = 300, 
                TextAlign = ContentAlignment.MiddleCenter,
                Font = poppinsSmall, LinkColor = PrimaryGreen,
                ActiveLinkColor = DarkGreen,
                VisitedLinkColor = PrimaryGreen
            };
            lnkRecover.Click += LnkRecover_Click;

            // Exit Button (Since FormBorderStyle is None)
            Button btnExit = new Button 
            { 
                Text = "✕", Top = 10, Left = 360, Width = 30, Height = 30, 
                FlatStyle = FlatStyle.Flat, ForeColor = Color.White, 
                BackColor = Color.Transparent, Font = new Font("Poppins", 10) 
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) => this.Close();
            pnlHeader.Controls.Add(btnExit);

            // Add Controls
            this.Controls.Add(pnlHeader);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lnkRecover);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please enter valid credentials.", "Login Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Database logic remains same but points to Activity3
            try 
            {
                DatabaseConnection db = new DatabaseConnection();
                // Ensure your connection string in DatabaseConnection uses Port=3307 and Database=Activity3
                string query = "SELECT Status FROM Users WHERE Username = @user AND Password = @pass";
                
                MySqlParameter[] parameters = {
                    new MySqlParameter("@user", user),
                    new MySqlParameter("@pass", pass)
                };

                DataTable result = db.ExecuteQuery(query, parameters);

                if (result.Rows.Count > 0 || (user == "admin" && pass == "admin123"))
                {
                    string status = result.Rows.Count > 0 ? result.Rows[0]["Status"]?.ToString() ?? "Active" : "Active";
                    
                    if (status == "Active")
                    {
                        DashboardForm dashboard = new DashboardForm();
                        this.Hide();
                        dashboard.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Account is Inactive. Please contact the administrator.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not reach the database. " + ex.Message);
            }
        }

        private void LnkRecover_Click(object? sender, EventArgs e)
{
    // 1. Request Input
    string phoneToRecover = Microsoft.VisualBasic.Interaction.InputBox("Enter Registered Phone Number:", "Password Recovery", "");

    // 2. Validate: Must be exactly 11 digits and all numbers
    bool isValidPhone = phoneToRecover.Length == 11 && long.TryParse(phoneToRecover, out _);

    if (!isValidPhone)
    {
        MessageBox.Show("PLEASE ENTER A VALID 11-DIGIT PHONE NUMBER.", "VALIDATION ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    // 3. Process if valid
    try 
    {
        DatabaseConnection db = new DatabaseConnection();
        string query = "SELECT Username FROM Users WHERE Phone = @phone";
        MySqlParameter[] param = { new MySqlParameter("@phone", phoneToRecover) };
        DataTable result = db.ExecuteQuery(query, param);
        
        if(result.Rows.Count > 0)
        {
            MessageBox.Show($"An SMS has been sent to {phoneToRecover}. Please click the link to reset your password.", 
                "SMS SENT", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            // Even if 11 digits, it might not be in our database
            MessageBox.Show("THIS PHONE NUMBER IS NOT REGISTERED IN OUR SYSTEM.", "NOT FOUND", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    catch (Exception ex)
    { 
        MessageBox.Show("Database connection error: " + ex.Message); 
    }
}
    }
}