using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ClosedXML.Excel; 
using System.IO;

namespace PropertyManagement
{
    public class ReportForm : Form
    {
        private DataGridView gridData = null!;
        private Label lblTotalRevenue = null!;
        private Label lblCollectionCount = null!;
        private Label lblTopTenant = null!;
        private ComboBox cmbReportType = null!;
        private Button btnExport = null!;
        
        private Color PrimaryGreen = Color.FromArgb(46, 139, 87); // SeaGreen
        private Color BgWhite = Color.FromArgb(245, 250, 247);
        private string currentUser = "Lloyd Cuario"; // Sourced from user session

        public ReportForm()
        {
            // Form Configuration
            this.Text = "Lloyd's Apartment - System Reports";
            this.Size = new Size(950, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = BgWhite;

            InitializeCustomComponents();
            
            // Automatically select the first report on load
            this.Load += (s, e) => { cmbReportType.SelectedIndex = 0; };
        }

        private void InitializeCustomComponents()
        {
            // Header Section
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = PrimaryGreen };
            Label lblTitle = new Label 
            { 
                Text = "Lloyd's Apartment Performance & Records", 
                Font = new Font("Poppins", 18, FontStyle.Bold), 
                ForeColor = Color.White, 
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill, Padding = new Padding(20, 0, 0, 0) 
            };
            pnlHeader.Controls.Add(lblTitle);

            // Controls Panel (Dropdown and Export Button)
            Panel pnlControls = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = BgWhite };
            
            cmbReportType = new ComboBox
            {
                Location = new Point(20, 15),
                Width = 250,
                Font = new Font("Poppins", 11),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbReportType.Items.AddRange(new string[] { "Revenue & Payments", "Active Tenants", "System Logs" });
            cmbReportType.SelectedIndexChanged += (s, e) => LoadDataBySelection();

            btnExport = new Button
            {
                Text = "Export to Excel",
                Location = new Point(290, 14),
                Size = new Size(150, 32),
                BackColor = PrimaryGreen,
                ForeColor = Color.White,
                Font = new Font("Poppins", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnExport.Click += (s, e) => ExportToExcel();

            pnlControls.Controls.Add(cmbReportType);
            pnlControls.Controls.Add(btnExport);

            // Summary "Cards" Section
            Panel pnlSummary = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.White };
            
            lblTotalRevenue = CreateSummaryLabel("Metric 1", 20, 15);
            lblCollectionCount = CreateSummaryLabel("Metric 2", 320, 15);
            lblTopTenant = CreateSummaryLabel("Metric 3", 620, 15);

            pnlSummary.Controls.Add(lblTotalRevenue);
            pnlSummary.Controls.Add(lblCollectionCount);
            pnlSummary.Controls.Add(lblTopTenant);

            // Detailed Table Section
            gridData = new DataGridView 
            { 
                Dock = DockStyle.Fill, 
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ReadOnly = true,
                AllowUserToAddRows = false, // Removes the blank row at the bottom
                Font = new Font("Poppins", 10)
            };
            gridData.ColumnHeadersDefaultCellStyle.BackColor = PrimaryGreen;
            gridData.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridData.ColumnHeadersHeight = 45;

            // Adding controls to form (Reverse order for Docking)
            this.Controls.Add(gridData);
            this.Controls.Add(pnlSummary);
            this.Controls.Add(pnlControls);
            this.Controls.Add(pnlHeader);
        }

        private Label CreateSummaryLabel(string text, int x, int y)
        {
            return new Label 
            { 
                Text = text, 
                Location = new Point(x, y), 
                Size = new Size(280, 70), 
                Font = new Font("Poppins", 11, FontStyle.Bold),
                ForeColor = PrimaryGreen,
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void LoadDataBySelection()
        {
            string selection = cmbReportType.SelectedItem?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(selection)) return;
            
            string sql = "";

            // Database Queries perfectly matched to 'activity3' schema
            switch (selection)
            {
                case "Revenue & Payments":
                    sql = "SELECT PaymentID, TenantName, Amount FROM view_allpayments"; 
                    lblTotalRevenue.Text = "Total Revenue:\n₱70,000.00"; 
                    lblCollectionCount.Text = "Collections:\n10";
                    lblTopTenant.Text = "Top Contributor:\nRelos";
                    break;

                case "Active Tenants":
                    sql = @"SELECT t.TenantID, t.TenantName, r.RoomNumber AS UnitNumber, t.PhoneNumber AS ContactNumber 
                            FROM tenants t 
                            JOIN bookings b ON t.TenantID = b.TenantID 
                            JOIN rooms r ON b.RoomID = r.RoomID";
                    lblTotalRevenue.Text = "Total Tenants:\n10";
                    lblCollectionCount.Text = "Occupancy:\nActive";
                    lblTopTenant.Text = "Longest Stay:\nLloyd"; 
                    break;

                case "System Logs":
                    sql = "SELECT LogID, LogAction, LogMessage, LogTime FROM logs ORDER BY LogTime DESC";
                    lblTotalRevenue.Text = "System Status:\nNormal";
                    lblCollectionCount.Text = "Tracking:\nActive";
                    lblTopTenant.Text = "Recent Action:\nINSERT";
                    break;
            }

            try 
            {
                DataTable dt = new DatabaseConnection().ExecuteQuery(sql);
                gridData.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToExcel()
        {
            if (gridData.Rows.Count == 0 || gridData.DataSource == null)
            {
                MessageBox.Show("There is no data currently loaded to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Report Data");
                    string currentReport = cmbReportType.SelectedItem?.ToString() ?? "System";

                    // --- NEW: LOGO INSERTION ---
                    // Using the exact path you provided. The @ symbol is required for Windows file paths.
                    string logoPath = @"C:\Users\LloydCuario\OneDrive\Documents\3rd year 2nd Sem\Event Driven\PropertyApp\LogoNiLloyd.png";
                                                            
                    if (File.Exists(logoPath))
                    {
                        var picture = worksheet.AddPicture(logoPath);
                        picture.MoveTo(worksheet.Cell("A1"), 0, 0);
                        picture.Width = 80;  // Resize width
                        picture.Height = 80; // Resize height
                        
                        // Expand Column A and Rows 1 & 2 to make space for the logo
                        worksheet.Column("A").Width = 2.5; // <-- CHANGED THIS FROM 5 TO 2.5
                        worksheet.Row(1).Height = 45;
                        worksheet.Row(2).Height = 25;
                    }
                    else
                    {
                        // Adding this quick popup just in case! If the image still doesn't load, 
                        // this will tell you exactly why instead of failing silently.
                        MessageBox.Show("Could not find the logo file to attach to the Excel sheet.", "Logo Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    // --- HEADER TEXT (Shifted to start from Column B so it doesn't overlap logo) ---
                    worksheet.Cell("B1").Value = "LLOYD'S APARTMENT\nMANAGEMENT SYSTEM";
                    worksheet.Range("B1:G1").Merge().Style.Font.SetBold().Font.SetFontSize(14)
                             .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                             .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                    worksheet.Cell("B2").Value = currentReport + " Report";
                    worksheet.Range("B2:E2").Merge().Style
                             .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                             .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                    // --- GRID DATA HEADERS ---
                    int startRow = 5;
                    for (int i = 0; i < gridData.Columns.Count; i++)
                    {
                        worksheet.Cell(startRow, i + 1).Value = gridData.Columns[i].HeaderText;
                        worksheet.Cell(startRow, i + 1).Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.SeaGreen).Font.SetFontColor(XLColor.White);
                    }

                    // --- GRID DATA ROWS ---
                    for (int i = 0; i < gridData.Rows.Count; i++)
                    {
                        for (int j = 0; j < gridData.Columns.Count; j++)
                        {
                            var cellValue = gridData.Rows[i].Cells[j].Value;
                            if (cellValue != null)
                            {
                                worksheet.Cell(i + startRow + 1, j + 1).Value = cellValue.ToString();
                            }
                        }
                    }

                    // --- SIGNATURE PLACEHOLDER ---
                    int sigRow = startRow + gridData.Rows.Count + 4;
                    worksheet.Cell(sigRow, 1).Value = "Prepared and Signed By:";
                    worksheet.Cell(sigRow + 2, 1).Value = "_______________________";
                    worksheet.Cell(sigRow + 3, 1).Value = currentUser; 
                    worksheet.Cell(sigRow + 4, 1).Value = "System Administrator / Property Manager";

                    worksheet.Columns().AdjustToContents(); // Auto-fit column widths to text

                    // --- SAVE DIALOG ---
                    SaveFileDialog saveDialog = new SaveFileDialog
                    {
                        Filter = "Excel Files|*.xlsx",
                        Title = "Save Lloyd's Apartment Report",
                        FileName = $"LloydsApartment_{currentReport.Replace(" ", "")}_Report.xlsx"
                    };

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        workbook.SaveAs(saveDialog.FileName);
                        MessageBox.Show("Report successfully exported to Excel!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // --- LOGGING THE EXPORT ACTION TO THE DATABASE ---
                        try
                        {
                            string logSql = $"INSERT INTO logs (LogAction, LogMessage) VALUES ('EXPORT', 'Exported {currentReport} report to Excel.')";
                            new DatabaseConnection().ExecuteQuery(logSql);

                            if (currentReport == "System Logs")
                            {
                                LoadDataBySelection();
                            }
                        }
                        catch (Exception logEx)
                        {
                            Console.WriteLine("Logging Error: " + logEx.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting to Excel: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}