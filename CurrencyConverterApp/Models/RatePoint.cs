using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Models
{
    // نقطة واحدة في الرسم البياني
    public class RatePoint
    {
        public RatePoint(DateTime date, decimal rate)
        {
            Date = date;
            Rate = rate;
        }

        public DateTime Date { get; }

        public decimal Rate { get; }
    }
}
