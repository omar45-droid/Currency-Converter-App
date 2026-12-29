using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class HistoryForm : Form
    {
        private readonly ExchangeRateArchiveService _archiveService;
        private readonly HistoricalAnalysisService _historyService;

        public HistoryForm(ExchangeRateArchiveService archiveService, HistoricalAnalysisService historyService)
        {
            InitializeComponent();
            _archiveService = archiveService;
            _historyService = historyService;

            LoadFilters();
            DrawChart(false);
        }

        private void LoadFilters()
        {
            cmbCurrency.Items.Clear();

            // قائمة العملات المتوفرة باستثناء USD
            List<string> codes = _archiveService.GetAllCurrencyCodes(true);
            foreach (string code in codes)
            {
                cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Contains("ILS"))
            {
                cmbCurrency.SelectedItem = "ILS";
            }
            else if (cmbCurrency.Items.Count > 0)
            {
                cmbCurrency.SelectedIndex = 0;
            }

            List<DateTime> dates = _archiveService.GetAvailableDates();
            if (dates.Count > 0)
            {
                dtpFrom.Value = dates[0];
                dtpTo.Value = dates[dates.Count - 1];
            }
        }

        private void DrawChart(bool showMessages)
        {
            chartHistory.Series[0].Points.Clear();

            if (cmbCurrency.SelectedItem == null)
            {
                lblStats.Text = "لا توجد عملات متاحة للتحليل.";
                return;
            }

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;

            if (fromDate > toDate)
            {
                lblStats.Text = "تاريخ البداية أكبر من تاريخ النهاية.";
                if (showMessages)
                {
                    MessageBox.Show(
                        "يرجى التأكد أن (من تاريخ) قبل أو يساوي (إلى تاريخ).",
                        "خطأ في الفترة الزمنية",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                return;
            }

            string currencyCode = cmbCurrency.SelectedItem.ToString();
            HistorySummary summary = _historyService.BuildSummary(_archiveService, currencyCode, fromDate, toDate);

            if (summary.DaysCount == 0)
            {
                lblStats.Text = "عدد الأيام: 0  |  لا توجد بيانات ضمن الفترة المحددة.";
                if (showMessages)
                {
                    MessageBox.Show(
                        "لا توجد بيانات أسعار للعملة " + currencyCode + " ضمن الفترة المحددة.",
                        "لا توجد بيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                return;
            }

            Series series = chartHistory.Series[0];
            series.Name = currencyCode + " مقابل USD";

            foreach (HistoryPoint point in summary.Points)
            {
                string label = point.Date.ToString("dd-MM");
                series.Points.AddXY(label, (double)point.Rate);
            }

            // ضبط حدود المحور الرأسي ليكون الرسم واضحاً
            double minVal = (double)summary.MinRate;
            double maxVal = (double)summary.MaxRate;
            double margin = (maxVal - minVal) * 0.25;
            if (margin < 0.005)
            {
                margin = 0.01;
            }

            ChartArea area = chartHistory.ChartAreas[0];
            area.AxisY.Minimum = Math.Floor((minVal - margin) * 100.0) / 100.0;
            area.AxisY.Maximum = Math.Ceiling((maxVal + margin) * 100.0) / 100.0;
            area.AxisY.LabelStyle.Format = "0.00";
            area.AxisX.Interval = 1;
            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "لكل 1 دولار";

            lblStats.Text =
                "عدد الأيام: " + summary.DaysCount +
                "   |   أدنى: " + summary.MinRate.ToString("F4") +
                "   |   أعلى: " + summary.MaxRate.ToString("F4") +
                "   |   المتوسط: " + summary.AverageRate.ToString("F4");
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            DrawChart(true);
        }
    }
}
