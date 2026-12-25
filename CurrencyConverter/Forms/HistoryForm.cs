using CurrencyConverter.Models;
using CurrencyConverter.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace CurrencyConverter.Forms
{
    public partial class HistoryForm : Form

    {
        private Chart chartHistory = null!;
        private ArchiveManager manager = new ArchiveManager();
        private ExchangeRateArchive archive = null!;
        public HistoryForm()
        {
            InitializeComponent();

            CreateHistoryChart();

            LoadCurrencies();
        }

        private void dtpEndDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {

        }
        private void CreateHistoryChart()
        {
            chartHistory = new Chart();

            chartHistory.Size = new Size(550, 200);
            chartHistory.Location = new Point(30, 170);
            chartHistory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            ChartArea area = new ChartArea("MainArea");

            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "عدد وحدات العملة لكل دولار";

            area.AxisY.IsStartedFromZero = false;
            area.AxisY.LabelStyle.Format = "0.0000";
            area.AxisY.Minimum = double.NaN;
            area.AxisY.Maximum = double.NaN;
            area.AxisY.Interval = double.NaN;

            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -45;
            chartHistory.ChartAreas.Add(area);

            Series series = new Series("سعر العملة");

            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;

            chartHistory.Series.Add(series);

            this.Controls.Add(chartHistory);

            chartHistory.BringToFront();
        }

        private void LoadCurrencies()
        {
            archive = manager.LoadAllFiles();

            if (archive == null || archive.GetAllRates().Count == 0)
            {
                MessageBox.Show("لا توجد بيانات عملات.");
                return;
            }

            var latestData = archive.GetAllRates().Last().Value;

            cmbHistoryCurrency.Items.Clear();

            foreach (var currency in latestData.Rates.Keys)
            {
                if (currency != "USD")
                {
                    cmbHistoryCurrency.Items.Add(currency);
                }
            }

            if (cmbHistoryCurrency.Items.Count > 0)
            {
                cmbHistoryCurrency.SelectedIndex = 0;
            }
        }

        private void lblStartDate_Click(object sender, EventArgs e)
        {

        }


        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (cmbHistoryCurrency.SelectedItem == null)
            {
                MessageBox.Show("اختاري العملة أولاً.");
                return;
            }

            if (dtpStartDate.Value.Date > dtpEndDate.Value.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.");
                return;
            }

            string currency = cmbHistoryCurrency.SelectedItem.ToString() ?? "";

            var selectedRates = archive.GetAllRates().Values
                .Where(item =>
                {
                    DateTime date = DateTime.ParseExact(
                        item.Date,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture);

                    return date >= dtpStartDate.Value.Date &&
                           date <= dtpEndDate.Value.Date &&
                           item.Rates.ContainsKey(currency);

                })
                .ToList();

            chartHistory.Series[0].Points.Clear();

            if (selectedRates.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات للعملة خلال الفترة المحددة.");

                lblDays.Text = "عدد الأيام: 0";
                lblMin.Text = "أقل سعر: -";
                lblMax.Text = "أعلى سعر: -";
                lblAverage.Text = "المتوسط: -";

                return;
            }

            List<decimal> prices = new List<decimal>();

            foreach (var item in selectedRates)
            {
                DateTime date = DateTime.ParseExact(
                    item.Date,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture);

                decimal rate = item.Rates[currency];

                prices.Add(rate);

                chartHistory.Series[0].Points.AddXY(
                    date.ToString("yyyy-MM-dd"),
                    (double)rate);
            }

            lblDays.Text = "عدد الأيام: " + prices.Count;
            lblMin.Text = "أقل سعر: " + prices.Min().ToString("0.0000");
            lblMax.Text = "أعلى سعر: " + prices.Max().ToString("0.0000");
            lblAverage.Text = "المتوسط: " + prices.Average().ToString("0.0000");
        }

        private void dtpStartDate_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
