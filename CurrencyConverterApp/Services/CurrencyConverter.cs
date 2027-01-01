using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class CurrencyConverter : ICurrencyConverter
    {
        // سعر العملة الهدف ÷ سعر العملة المصدر
        public decimal GetUnitRate(string fromCode, string toCode, DailyRates rates)
        {
            return rates.GetRate(toCode) / rates.GetRate(fromCode);
        }

        // الناتج = المبلغ × (سعر العملة الهدف ÷ سعر العملة المصدر)
        public decimal Convert(decimal amount, string fromCode, string toCode, DailyRates rates)
        {
            if (amount < 0)
            {
                throw new ConversionException("المبلغ يجب ألا يكون سالباً.");
            }

            try
            {
                return amount * GetUnitRate(fromCode, toCode, rates);
            }
            catch (OverflowException)
            {
                throw new ConversionException("المبلغ كبير جداً ولا يمكن حسابه.");
            }
        }
    }
}
