using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace CurrencyConverterApp.Services
{
    // صنف بنفس شكل ملف JSON، وكل خاصية مربوطة باسم الحقل في الملف
    [DataContract]
    public class RateFileDto
    {
        [DataMember(Name = "date")]
        public string Date { get; set; }

        [DataMember(Name = "base")]
        public string Base { get; set; }

        [DataMember(Name = "rates")]
        public Dictionary<string, decimal> Rates { get; set; }
    }
}
