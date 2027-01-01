using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Models
{
    // أسعار يوم واحد (ملف JSON واحد).
    // التغليف: القاموس private، والتحقق من البيانات يتم داخل الـ constructor.
    public class DailyRates
    {
        private readonly Dictionary<string, decimal> _rates;

        public DailyRates(DateTime date, string baseCurrency, Dictionary<string, decimal> rates)
        {
            if (baseCurrency != "USD")
            {
                throw new RateDataException("العملة المرجعية (base) يجب أن تكون USD.");
            }

            if (rates == null || rates.Count == 0)
            {
                throw new RateDataException("لا توجد أسعار (rates) في الملف.");
            }

            foreach (KeyValuePair<string, decimal> item in rates)
            {
                if (item.Value <= 0)
                {
                    throw new RateDataException("سعر العملة " + item.Key + " يجب أن يكون أكبر من صفر.");
                }
            }

            if (!rates.ContainsKey("USD") || rates["USD"] != 1)
            {
                throw new RateDataException("سعر الدولار USD يجب أن يكون موجوداً ويساوي 1.");
            }

            Date = date;
            _rates = rates;
        }

        public DateTime Date { get; }

        public List<string> CurrencyCodes
        {
            get { return _rates.Keys.ToList(); }
        }

        public bool HasCurrency(string code)
        {
            return _rates.ContainsKey(code);
        }

        public decimal GetRate(string code)
        {
            if (!HasCurrency(code))
            {
                throw new ConversionException("العملة " + code + " غير متوفرة.");
            }

            return _rates[code];
        }
    }
}
