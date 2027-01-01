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
    // الصفحة الترحيبية
    public partial class HomeForm : BasePageForm
    {
        public HomeForm(AppSession session) : base(session)
        {
            InitializeComponent();
        }
    }
}
