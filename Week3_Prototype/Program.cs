using System;
using System.Windows.Forms;

namespace Week3_Prototype
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (LoginForm loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new frmQueue(loginForm.SignedInUser));
                }
            }
        }
    }
}