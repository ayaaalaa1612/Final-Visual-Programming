using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    // شاشة أسعار العملات: عرض أسعار أي يوم واستيراد ملفات JSON
    public partial class RatesForm : BasePageForm
    {
        public RatesForm(AppSession session) : base(session)
        {
            InitializeComponent();
            StyleGrid(gridRates);

            // صيغة التاريخ داخل القائمة، مع علامة LRM حتى لا ينعكس
            cmbDates.FormatInfo = CultureInfo.InvariantCulture;
            cmbDates.FormatString = "\u200Edd-MM-yyyy";
        }

        public override void RefreshPage()
        {
            List<DateTime> dates = Session.Archive.Dates;
            if (dates.Count == 0)
            {
                lblStatus.Text = "لا توجد أسعار. استخدم زر (استيراد JSON) لإضافة ملفات.";
                return;
            }

            cmbDates.DataSource = dates;
            cmbDates.SelectedItem = dates.Last(); // أحدث تاريخ
        }

        // عند اختيار تاريخ يتحدث الجدول تلقائياً
        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem == null)
            {
                return;
            }

            DailyRates day = Session.Archive.GetByDate((DateTime)cmbDates.SelectedItem);

            var rows = new List<RateRow>();
            foreach (string code in day.CurrencyCodes)
            {
                rows.Add(new RateRow(code, CurrencyCatalog.GetArabicName(code), day.GetRate(code)));
            }

            gridRates.DataSource = rows;
            lblStatus.Text = "عدد العملات: " + rows.Count + "   |   تاريخ البيانات: " + FormatDate(day.Date);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "اختر ملفات الأسعار";
                dialog.Filter = "ملفات JSON (*.json)|*.json";
                dialog.Multiselect = true; // اختيار أكثر من ملف

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    ImportResult result = Session.Importer.ImportFiles(dialog.FileNames);
                    RefreshPage();
                    ShowImportResult(result);
                }
            }
        }

        private void ShowImportResult(ImportResult result)
        {
            string message = "عدد الملفات المستوردة بنجاح: " + result.ImportedDates.Count;
            if (result.Errors.Count == 0)
            {
                UiMessages.ShowInfo(message);
            }
            else
            {
                UiMessages.ShowWarning(message + "\n\nملفات لم يتم استيرادها:\n" + string.Join("\n", result.Errors));
            }
        }
    }
}
