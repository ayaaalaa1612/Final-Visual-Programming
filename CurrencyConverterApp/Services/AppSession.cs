using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // يجمع خدمات البرنامج في كائن واحد نمرره لكل الشاشات
    public class AppSession
    {
        private readonly string _dataFolder;

        public AppSession(string dataFolder)
        {
            _dataFolder = dataFolder;
            Archive = new RateArchive();
            Importer = new RateImportService(new JsonRateFileReader(), Archive);
            Converter = new CurrencyConverter();
            Favorites = new FavoritesManager();
            Analyzer = new HistoryAnalyzer();
            Auth = new AuthService();
        }

        public RateArchive Archive { get; }

        public RateImportService Importer { get; }

        public ICurrencyConverter Converter { get; }

        public FavoritesManager Favorites { get; }

        public HistoryAnalyzer Analyzer { get; }

        public IAuthService Auth { get; }

        // تحميل ملفات مجلد Data عند تشغيل البرنامج
        public ImportResult LoadStartupData()
        {
            return Importer.LoadFolder(_dataFolder);
        }

        // مسح المفضلة عند تسجيل الخروج
        public void EndSession()
        {
            Favorites.Clear();
        }
    }
}
