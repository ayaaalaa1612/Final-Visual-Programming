using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Interfaces
{
    // التحقق من بيانات الدخول
    public interface IAuthService
    {
        bool Validate(string username, string password);
    }
}
