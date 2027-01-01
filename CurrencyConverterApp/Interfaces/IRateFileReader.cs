using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    // أي صنف يقرأ ملف أسعار ويحوله إلى DailyRates
    public interface IRateFileReader
    {
        DailyRates Read(string filePath);
    }
}
