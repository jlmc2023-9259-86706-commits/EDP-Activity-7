using System;
using System.Windows.Forms;

namespace PropertyManagement
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Launches the Login form first
            Application.Run(new LoginForm()); 
        }
    }
}
