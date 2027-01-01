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
    // شاشة المفضلة: استخدام الأزواج المحفوظة أو حذفها
    public partial class FavoritesForm : BasePageForm
    {
        public FavoritesForm(AppSession session) : base(session)
        {
            InitializeComponent();
            StyleGrid(gridFavorites);
        }

        // حدث يخبر الشاشة الرئيسية أن المستخدم اختار زوجاً (من عملة، إلى عملة)
        public event Action<string, string> UsePairRequested;

        public override void RefreshPage()
        {
            gridFavorites.DataSource = Session.Favorites.GetPairs();
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void gridFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // RowIndex = -1 يعني النقر على رأس العمود، فنتجاهله
            if (e.RowIndex >= 0)
            {
                UseSelectedPair();
            }
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair != null)
            {
                Session.Favorites.Remove(pair);
                RefreshPage();
            }
        }

        private void UseSelectedPair()
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair != null && UsePairRequested != null)
            {
                UsePairRequested(pair.Item1, pair.Item2);
            }
        }

        private Tuple<string, string> GetSelectedPair()
        {
            if (gridFavorites.CurrentRow == null)
            {
                UiMessages.ShowWarning("الرجاء اختيار زوج من الجدول.");
                return null;
            }

            return (Tuple<string, string>)gridFavorites.CurrentRow.DataBoundItem;
        }
    }
}
