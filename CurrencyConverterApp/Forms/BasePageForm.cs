using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    // الصنف الأب لكل الشاشات التي تظهر داخل الشاشة الرئيسية
    public class BasePageForm : Form
    {
        // يحتاجه مصمم Visual Studio لعرض الشاشات
        public BasePageForm()
        {
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.Yes;
        }

        public BasePageForm(AppSession session) : this()
        {
            Session = session;
        }

        protected AppSession Session { get; }

        // كل شاشة تكتب نسختها الخاصة لتحميل بياناتها (override)
        public virtual void RefreshPage()
        {
        }

        // يضيف علامة غير مرئية (LRM) حتى لا ينعكس التاريخ أو المعادلة داخل النص العربي
        protected static string LeftToRight(string text)
        {
            return "\u200E" + text + "\u200E";
        }

        protected static string FormatDate(DateTime date)
        {
            return LeftToRight(date.ToString("yyyy-MM-dd"));
        }

        // تنسيق مشترك لجدول الأسعار وجدول المفضلة
        protected static void StyleGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = false; // الأعمدة المحددة في التصميم فقط
            grid.BackgroundColor = Color.White;
            grid.RowTemplate.Height = 32;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(36, 74, 122);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(36, 74, 122);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 230, 242);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.EnableHeadersVisualStyles = false; // حتى يظهر لون رأس الجدول
        }
    }
}
