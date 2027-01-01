using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    // شاشة التحليل التاريخي: رسم بياني وإحصاءات لسعر عملة خلال فترة
    public partial class HistoryForm : BasePageForm
    {
        public HistoryForm(AppSession session) : base(session)
        {
            InitializeComponent();

            ChartArea area = chartHistory.ChartAreas[0];
            area.AxisX.Title = "التاريخ";
            area.AxisX.LabelStyle.Format = "dd-MM";
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            area.AxisY.Title = "عدد وحدات العملة لكل دولار";
            area.AxisY.LabelStyle.Format = "0.####";
            area.AxisY.IsStartedFromZero = false; // حتى يظهر التغير بوضوح
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
        }

        public override void RefreshPage()
        {
            if (Session.Archive.Count == 0)
            {
                lblStats.Text = "لا توجد أسعار. استورد ملفات JSON من شاشة (أسعار العملات).";
                btnShowChart.Enabled = false;
                return;
            }

            // كل العملات الموجودة في الملفات بدون تكرار، ما عدا الدولار
            foreach (DailyRates day in Session.Archive.Days)
            {
                foreach (string code in day.CurrencyCodes)
                {
                    if (code != "USD" && !cmbCurrency.Items.Contains(code))
                    {
                        cmbCurrency.Items.Add(code);
                    }
                }
            }

            if (cmbCurrency.Items.Count > 0)
            {
                cmbCurrency.SelectedIndex = 0;
            }

            dtpFrom.Value = Session.Archive.Dates.First();
            dtpTo.Value = Session.Archive.Dates.Last();
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            Series series = chartHistory.Series[0];
            series.Points.Clear();
            lblStats.Text = "";

            try
            {
                List<RatePoint> points = Session.Analyzer.GetSeries(Session.Archive, cmbCurrency.Text,
                    dtpFrom.Value.Date, dtpTo.Value.Date);

                if (points.Count == 0)
                {
                    UiMessages.ShowInfo("لا توجد بيانات لهذه العملة في الفترة المحددة.");
                    return;
                }

                // نرسم الأيام الموجودة فقط. أداة Chart تتعامل مع double
                foreach (RatePoint point in points)
                {
                    series.Points.AddXY(point.Date, (double)point.Rate);
                }

                chartHistory.ChartAreas[0].RecalculateAxesScale();

                RateStatistics stats = Session.Analyzer.Calculate(points);
                lblStats.Text = "عدد الأيام: " + stats.DayCount
                    + "   |   أدنى: " + stats.Minimum.ToString("0.0000")
                    + "   |   أعلى: " + stats.Maximum.ToString("0.0000")
                    + "   |   المتوسط: " + stats.Average.ToString("0.0000");
            }
            catch (AppException ex)
            {
                UiMessages.ShowWarning(ex.Message);
            }
        }
    }
}
