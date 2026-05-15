using System.Drawing;
using System.Windows.Forms;

namespace PropertyManagement
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            this.Text = "About the Program";
            this.Size = new Size(300, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;

            Label lblTitle = new Label { Text = "Property Management System", Left = 20, Top = 20, Width = 250, Font = new Font("Arial", 10, FontStyle.Bold) };
            Label lblVersion = new Label { Text = "Version: 1.0.0", Left = 20, Top = 50, Width = 250 };
            Label lblAuthor = new Label { Text = "Developer: Admin Staff", Left = 20, Top = 80, Width = 250 };
            Label lblDB = new Label { Text = "Database: MySQL (Activity2)", Left = 20, Top = 110, Width = 250 };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblVersion);
            this.Controls.Add(lblAuthor);
            this.Controls.Add(lblDB);
        }
    }
}
