using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // صنف مجرد: قراءة نص الملف مشتركة، وتحليل النص (Parse) يكتبه الصنف الوارث
    public abstract class RateFileReaderBase : IRateFileReader
    {
        public DailyRates Read(string filePath)
        {
            string content;
            try
            {
                content = File.ReadAllText(filePath);
            }
            catch (Exception ex)
            {
                throw new RateDataException("تعذرت قراءة الملف: " + ex.Message);
            }

            return Parse(content);
        }

        protected abstract DailyRates Parse(string content);
    }
}
