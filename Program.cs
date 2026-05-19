using System;
using System.Windows.Forms;

namespace LibTrack
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (!DatabaseHelper.TestConnection())
                return;

            Application.Run(new LoginForm());
        }
    }
}
