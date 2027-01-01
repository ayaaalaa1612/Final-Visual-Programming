using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.IO;
using System.Threading;
using CurrencyConverterApp.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // حتى تكون الفاصلة العشرية نقطة والتقويم ميلادي مهما كانت لغة Windows
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // تحميل ملفات الأسعار من مجلد Data
            var session = new AppSession(Path.Combine(Application.StartupPath, "Data"));
            ImportResult result = session.LoadStartupData();
            if (result.Errors.Count > 0)
            {
                UiMessages.ShowWarning("تعذر تحميل بعض ملفات الأسعار:\n" + string.Join("\n", result.Errors));
            }

            // بعد تسجيل الخروج نرجع لشاشة الدخول، وزر X ينهي البرنامج
            bool showLogin = true;
            while (showLogin)
            {
                var loginForm = new LoginForm(session.Auth);
                if (loginForm.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                var mainForm = new MainForm(session);
                mainForm.ShowDialog();
                showLogin = mainForm.LogoutRequested;
                session.EndSession();
            }
        }
    }
}
