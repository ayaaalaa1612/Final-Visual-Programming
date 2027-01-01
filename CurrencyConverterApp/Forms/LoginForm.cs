using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Forms
{
    // شاشة تسجيل الدخول
    public partial class LoginForm : Form
    {
        private readonly IAuthService _authService;

        public LoginForm(IAuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (_authService.Validate(txtUsername.Text.Trim(), txtPassword.Text))
            {
                // Program.cs يفتح الشاشة الرئيسية عند رجوع OK
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            UiMessages.ShowError("اسم المستخدم أو كلمة المرور غير صحيحة.");
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}
