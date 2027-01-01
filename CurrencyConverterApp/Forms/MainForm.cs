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
    // الشاشة الرئيسية: قائمة جانبية + منطقة تظهر فيها باقي الشاشات
    public partial class MainForm : Form
    {
        private readonly AppSession _session;
        private BasePageForm _currentPage;
        private bool _menuExpanded = true;

        public MainForm(AppSession session)
        {
            InitializeComponent();
            _session = session;
        }

        // true إذا خرج المستخدم بزر تسجيل الخروج وليس بزر X
        public bool LogoutRequested { get; private set; }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowPage(new HomeForm(_session), btnHome);
        }

        // يعرض شاشة داخل الـ Panel بدل الشاشة الحالية.
        // تعدد الأشكال: page يمكن أن تكون أي شاشة ترث من BasePageForm
        private void ShowPage(BasePageForm page, Button menuButton)
        {
            if (_currentPage != null)
            {
                _currentPage.Dispose();
            }

            page.TopLevel = false; // حتى نقدر نضعها داخل Panel
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            panelContent.Controls.Add(page);
            page.Show();
            page.RefreshPage();
            _currentPage = page;

            foreach (Button button in new[] { btnHome, btnRates, btnConverter, btnFavorites, btnHistory, btnLogout })
            {
                button.BackColor = panelMenu.BackColor;
            }

            menuButton.BackColor = Color.FromArgb(52, 120, 180); // تلوين زر الشاشة الحالية
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowPage(new HomeForm(_session), btnHome);
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            ShowPage(new RatesForm(_session), btnRates);
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            ShowPage(new ConverterForm(_session), btnConverter);
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            var page = new FavoritesForm(_session);
            page.UsePairRequested += FavoritesForm_UsePairRequested;
            ShowPage(page, btnFavorites);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ShowPage(new HistoryForm(_session), btnHistory);
        }

        private void FavoritesForm_UsePairRequested(string from, string to)
        {
            // BeginInvoke تنتظر انتهاء النقر المزدوج قبل إغلاق شاشة المفضلة
            BeginInvoke(new Action(() =>
            {
                var page = new ConverterForm(_session);
                ShowPage(page, btnConverter);
                page.SelectPair(from, to);
            }));
        }

        // طي القائمة الجانبية أو توسيعها
        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
            _menuExpanded = !_menuExpanded;
            panelMenu.Width = _menuExpanded ? 200 : 60;

            foreach (Control control in panelMenu.Controls)
            {
                control.Visible = _menuExpanded || control == btnToggleMenu;
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (UiMessages.Confirm("هل تريد تسجيل الخروج؟ سيتم مسح المفضلة."))
            {
                LogoutRequested = true;
                Close();
            }
        }
    }
}
