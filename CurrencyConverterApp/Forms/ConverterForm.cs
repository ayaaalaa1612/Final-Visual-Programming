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
    // شاشة التحويل، تستخدم دائماً أحدث ملف أسعار
    public partial class ConverterForm : BasePageForm
    {
        private DailyRates _latestRates;

        public ConverterForm(AppSession session) : base(session)
        {
            InitializeComponent();
        }

        public override void RefreshPage()
        {
            _latestRates = Session.Archive.Latest;
            if (_latestRates == null)
            {
                lblLatestDate.Text = "لا توجد أسعار. استورد ملفات JSON من شاشة (أسعار العملات).";
                return;
            }

            foreach (string code in _latestRates.CurrencyCodes)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            lblLatestDate.Text = "أحدث تاريخ للأسعار: " + FormatDate(_latestRates.Date);
            cmbFrom.SelectedItem = "USD";
            cmbTo.SelectedItem = "ILS";
        }

        // تُستدعى من شاشة المفضلة لتحديد العملتين
        public void SelectPair(string fromCode, string toCode)
        {
            if (!cmbFrom.Items.Contains(fromCode) || !cmbTo.Items.Contains(toCode))
            {
                UiMessages.ShowWarning("إحدى العملتين غير متوفرة في أحدث ملف أسعار.");
                return;
            }

            cmbFrom.SelectedItem = fromCode;
            cmbTo.SelectedItem = toCode;
        }

        // يعمل عند تغيير العملتين أو المبلغ
        private void Inputs_Changed(object sender, EventArgs e)
        {
            Calculate();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            Calculate();
            if (lblValidation.Text != "")
            {
                UiMessages.ShowWarning(lblValidation.Text);
            }
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            object from = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = from;
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                UiMessages.ShowWarning("الرجاء اختيار العملتين.");
                return;
            }

            string from = cmbFrom.Text;
            string to = cmbTo.Text;

            if (from == to)
            {
                UiMessages.ShowWarning("لا يمكن إضافة زوج من نفس العملة.");
            }
            else if (Session.Favorites.Add(from, to))
            {
                UiMessages.ShowInfo("تمت إضافة الزوج إلى المفضلة.");
            }
            else
            {
                UiMessages.ShowInfo("الزوج موجود مسبقاً في المفضلة.");
            }
        }

        // يتحقق من المدخلات ويعرض الناتج أو رسالة الخطأ
        private void Calculate()
        {
            txtResult.Text = "";
            lblUnitRate.Text = "";
            lblValidation.Text = "";

            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                lblValidation.Text = "الرجاء اختيار العملتين.";
                return;
            }

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            decimal unitRate = Session.Converter.GetUnitRate(from, to, _latestRates);
            lblUnitRate.Text = LeftToRight("1 " + from + " = " + unitRate.ToString("0.000000") + " " + to);

            // الفاصلة (,) غير مسموحة حتى لا تُقرأ 1,5 على أنها 15
            NumberStyles style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Trim(), style, CultureInfo.InvariantCulture, out amount))
            {
                lblValidation.Text = "الرجاء إدخال مبلغ صحيح، مثل 100 أو 25.5";
                return;
            }

            try
            {
                decimal result = Session.Converter.Convert(amount, from, to, _latestRates);
                txtResult.Text = LeftToRight(result.ToString("0.0000") + " " + to);
            }
            catch (ConversionException ex)
            {
                lblValidation.Text = ex.Message;
            }
        }
    }
}
