using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Models
{
    // صف واحد في جدول الأسعار
    public class RateRow
    {
        public RateRow(string code, string name, decimal perDollar)
        {
            Code = code;
            Name = name;
            PerDollar = perDollar;
        }

        public string Code { get; }

        public string Name { get; }

        public decimal PerDollar { get; }
    }
}
