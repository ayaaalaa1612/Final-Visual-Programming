using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Models
{
    // الأسماء العربية للعملات، لأن ملفات JSON فيها الرموز فقط
    public static class CurrencyCatalog
    {
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" },
            { "ILS", "شيكل" },
            { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" },
            { "SAR", "ريال سعودي" },
            { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" },
            { "QAR", "ريال قطري" },
            { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" },
            { "TRY", "ليرة تركية" }
        };

        // إذا لم يكن الاسم موجوداً نعرض الرمز نفسه
        public static string GetArabicName(string code)
        {
            return Names.ContainsKey(code) ? Names[code] : code;
        }
    }
}
