using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Json;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // يقرأ ملفات JSON: يحول النص إلى RateFileDto ثم إلى DailyRates
    public class JsonRateFileReader : RateFileReaderBase
    {
        protected override DailyRates Parse(string content)
        {
            RateFileDto file = Deserialize(content);

            DateTime date;
            if (file == null || !DateTime.TryParseExact(file.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date))
            {
                throw new RateDataException("التاريخ غير صحيح، الصيغة المطلوبة yyyy-MM-dd.");
            }

            return new DailyRates(date, file.Base, file.Rates);
        }

        private RateFileDto Deserialize(string content)
        {
            // هذا الخيار يسمح بقراءة rates مباشرة إلى Dictionary
            var settings = new DataContractJsonSerializerSettings { UseSimpleDictionaryFormat = true };
            var serializer = new DataContractJsonSerializer(typeof(RateFileDto), settings);

            try
            {
                using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
                {
                    return (RateFileDto)serializer.ReadObject(stream);
                }
            }
            catch (Exception)
            {
                throw new RateDataException("محتوى الملف ليس بصيغة JSON صحيحة.");
            }
        }
    }
}
