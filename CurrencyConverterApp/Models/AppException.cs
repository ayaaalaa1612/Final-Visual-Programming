using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Models
{
    // الصنف الأب لأخطاء البرنامج التي نعرض رسالتها للمستخدم
    public class AppException : Exception
    {
        public AppException(string message) : base(message)
        {
        }
    }

    // خطأ في ملف أسعار
    public class RateDataException : AppException
    {
        public RateDataException(string message) : base(message)
        {
        }
    }

    // خطأ أثناء التحويل
    public class ConversionException : AppException
    {
        public ConversionException(string message) : base(message)
        {
        }
    }
}
