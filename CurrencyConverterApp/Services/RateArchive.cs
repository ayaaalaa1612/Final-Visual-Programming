using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // أرشيف الأسعار: كل تاريخ مع أسعاره.
    // SortedList ترتب التواريخ تلقائياً، فأحدث يوم هو آخر عنصر.
    public class RateArchive
    {
        private readonly SortedList<DateTime, DailyRates> _days = new SortedList<DateTime, DailyRates>();

        public int Count
        {
            get { return _days.Count; }
        }

        public List<DateTime> Dates
        {
            get { return _days.Keys.ToList(); }
        }

        public List<DailyRates> Days
        {
            get { return _days.Values.ToList(); }
        }

        // أحدث يوم، أو null إذا لم توجد أسعار
        public DailyRates Latest
        {
            get { return _days.Values.LastOrDefault(); }
        }

        // إذا كان التاريخ موجوداً تُستبدل أسعاره
        public void AddOrReplace(DailyRates day)
        {
            _days[day.Date] = day;
        }

        public DailyRates GetByDate(DateTime date)
        {
            return _days[date];
        }
    }
}
