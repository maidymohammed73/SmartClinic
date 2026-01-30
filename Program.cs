using SmartClinic.Forms;
using System;
using System.Windows.Forms;

namespace SmartClinic
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}
