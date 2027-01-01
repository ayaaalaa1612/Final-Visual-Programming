using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // يجهز نقاط الرسم البياني والإحصاءات
    public class HistoryAnalyzer
    {
        // أسعار العملة في الأيام الموجودة داخل الفترة فقط، مرتبة زمنياً
        public List<RatePoint> GetSeries(RateArchive archive, string code, DateTime from, DateTime to)
        {
            if (from > to)
            {
                throw new AppException("تاريخ البداية يجب أن يكون قبل تاريخ النهاية أو مساوياً له.");
            }

            var points = new List<RatePoint>();
            foreach (DailyRates day in archive.Days)
            {
                if (day.Date >= from && day.Date <= to && day.HasCurrency(code))
                {
                    points.Add(new RatePoint(day.Date, day.GetRate(code)));
                }
            }

            return points;
        }

        public RateStatistics Calculate(List<RatePoint> points)
        {
            return new RateStatistics(
                points.Count,
                points.Min(p => p.Rate),
                points.Max(p => p.Rate),
                points.Average(p => p.Rate));
        }
    }
}
