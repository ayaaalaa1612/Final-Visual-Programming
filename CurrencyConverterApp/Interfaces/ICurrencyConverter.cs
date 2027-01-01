using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    // منطق التحويل، منفصل عن أحداث الأزرار
    public interface ICurrencyConverter
    {
        // سعر صرف وحدة واحدة من العملة المصدر
        decimal GetUnitRate(string fromCode, string toCode, DailyRates rates);

        // تحويل مبلغ من عملة إلى أخرى
        decimal Convert(decimal amount, string fromCode, string toCode, DailyRates rates);
    }
}
