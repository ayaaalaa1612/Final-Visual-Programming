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
    // يحمّل ملفات الأسعار ويضيفها إلى الأرشيف
    public class RateImportService
    {
        private readonly IRateFileReader _reader;
        private readonly RateArchive _archive;

        public RateImportService(IRateFileReader reader, RateArchive archive)
        {
            _reader = reader;
            _archive = archive;
        }

        // تحميل كل ملفات JSON الموجودة في مجلد
        public ImportResult LoadFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                var result = new ImportResult();
                result.Errors.Add("مجلد ملفات الأسعار Data غير موجود.");
                return result;
            }

            return ImportFiles(Directory.GetFiles(folderPath, "*.json"));
        }

        // الملف غير الصالح نسجل سببه ونكمل باقي الملفات
        public ImportResult ImportFiles(IEnumerable<string> filePaths)
        {
            var result = new ImportResult();
            foreach (string path in filePaths)
            {
                try
                {
                    DailyRates day = _reader.Read(path);
                    _archive.AddOrReplace(day);
                    result.ImportedDates.Add(day.Date);
                }
                catch (RateDataException ex)
                {
                    result.Errors.Add(Path.GetFileName(path) + ": " + ex.Message);
                }
            }

            return result;
        }
    }
}
