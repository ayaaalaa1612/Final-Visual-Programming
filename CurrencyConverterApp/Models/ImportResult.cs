using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Models
{
    // نتيجة تحميل الملفات: التواريخ التي نجحت، وأخطاء الملفات التي فشلت
    public class ImportResult
    {
        public List<DateTime> ImportedDates { get; } = new List<DateTime>();

        public List<string> Errors { get; } = new List<string>();
    }
}
