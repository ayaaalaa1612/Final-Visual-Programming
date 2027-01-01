using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Models
{
    // إحصاءات الفترة في شاشة التحليل التاريخي
    public class RateStatistics
    {
        public RateStatistics(int dayCount, decimal minimum, decimal maximum, decimal average)
        {
            DayCount = dayCount;
            Minimum = minimum;
            Maximum = maximum;
            Average = average;
        }

        public int DayCount { get; }

        public decimal Minimum { get; }

        public decimal Maximum { get; }

        public decimal Average { get; }
    }
}
