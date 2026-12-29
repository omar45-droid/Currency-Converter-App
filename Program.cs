using System;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;

namespace CurrencyConverterApp
{
    static class Program
    {
   
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }

                using (MainForm mainForm = new MainForm())
                {
                    mainForm.ShowDialog();

                    if (!mainForm.IsLoggedOut)
                    {
                        break;
                    }
                }
            }
        }
    }
}
