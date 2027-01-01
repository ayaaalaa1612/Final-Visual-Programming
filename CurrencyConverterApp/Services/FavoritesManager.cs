using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Services
{
    // الأزواج المفضلة، محفوظة في الذاكرة فقط.
    // Item1 = من عملة، Item2 = إلى عملة
    public class FavoritesManager
    {
        private readonly List<Tuple<string, string>> _pairs = new List<Tuple<string, string>>();

        // نسخة من القائمة لعرضها في الجدول
        public List<Tuple<string, string>> GetPairs()
        {
            return new List<Tuple<string, string>>(_pairs);
        }

        // ترجع false إذا كان الزوج موجوداً من قبل
        public bool Add(string fromCode, string toCode)
        {
            Tuple<string, string> pair = Tuple.Create(fromCode, toCode);

            // Contains تعمل هنا لأن Tuple يقارن القيم
            if (_pairs.Contains(pair))
            {
                return false;
            }

            _pairs.Add(pair);
            return true;
        }

        public void Remove(Tuple<string, string> pair)
        {
            _pairs.Remove(pair);
        }

        public void Clear()
        {
            _pairs.Clear();
        }
    }
}
