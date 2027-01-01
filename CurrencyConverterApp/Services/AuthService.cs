using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Services
{
    public class AuthService : IAuthService
    {
        // بيانات الدخول المحددة في وثيقة المشروع
        private const string ValidUsername = "Admin";
        private const string ValidPassword = "123";

        public bool Validate(string username, string password)
        {
            return username == ValidUsername && password == ValidPassword;
        }
    }
}
