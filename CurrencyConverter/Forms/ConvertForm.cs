
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using System.Globalization;

using CurrencyConverter.Services;
using CurrencyConverter.Models;

namespace CurrencyConverter.Forms
{
    public partial class ConvertForm : Form
    {
        public static string SelectedSource = "";
        public static string SelectedTarget = "";

        private ArchiveManager manager = new ArchiveManager();

        private ExchangeRateArchive archive =
            new ExchangeRateArchive();

        private ExchangeRateData latestData;

        public static FavoritesService Favorites { get; } =
            new FavoritesService();

        public ConvertForm()
        {
            InitializeComponent();

            txtAmount.TextChanged += txtAmount_TextChanged;

            cmbSource.SelectedIndexChanged +=
                Currency_SelectedIndexChanged;

            cmbTarget.SelectedIndexChanged +=
                Currency_SelectedIndexChanged;

            btnConvert.Click += btnConvert_Click;
            btnSwap.Click += btnSwap_Click;
            btnAddFavorite.Click += btnAddFavorite_Click;

            lblResult.ReadOnly = true;

            LoadCurrencies();
        }

        private void LoadCurrencies()
        {
            try
            {
                manager.LoadAllFiles();

                archive = manager.GetArchive();

                if (archive.GetAllRates().Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات أسعار!");
                    return;
                }

                latestData =
                    archive.GetAllRates().Last().Value;

                cmbSource.Items.Clear();
                cmbTarget.Items.Clear();

                foreach (var rate in latestData.Rates)
                {
                    cmbSource.Items.Add(rate.Key);
                    cmbTarget.Items.Add(rate.Key);
                }

                if (!string.IsNullOrEmpty(SelectedSource) &&
                    !string.IsNullOrEmpty(SelectedTarget) &&
                    cmbSource.Items.Contains(SelectedSource) &&
                    cmbTarget.Items.Contains(SelectedTarget))
                {
                    cmbSource.SelectedItem = SelectedSource;
                    cmbTarget.SelectedItem = SelectedTarget;

                    SelectedSource = "";
                    SelectedTarget = "";
                }
                else
                {
                    cmbSource.SelectedItem = "USD";
                    cmbTarget.SelectedItem = "ILS";
                }

                lblResult.Text = "0.0000";

                UpdateCurrencyInfo();
                CalculateConversion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "خطأ في تحميل العملات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateCurrencyInfo()
        {
            if (latestData == null ||
                cmbSource.SelectedItem == null ||
                cmbTarget.SelectedItem == null)
            {
                return;
            }

            string sourceCurrency =
                cmbSource.SelectedItem.ToString();

            string targetCurrency =
                cmbTarget.SelectedItem.ToString();

            decimal sourceRate =
                latestData.Rates[sourceCurrency];

            decimal targetRate =
                latestData.Rates[targetCurrency];

            decimal exchangeRate =
                targetRate / sourceRate;

            // تحويل أرقام التاريخ إلى أرقام إنجليزية
            string englishDate = new string(
                latestData.Date.Select(c =>
                {
                    int digit =
                        CharUnicodeInfo.GetDecimalDigitValue(c);

                    if (digit >= 0 && digit <= 9)
                    {
                        return (char)('0' + digit);
                    }

                    return c;
                }).ToArray());

            // عرض العبارة بالعربية والتاريخ بالأرقام الإنجليزية
            lblLatestDate.RightToLeft = RightToLeft.Yes;

            lblLatestDate.Text =
                "أحدث تاريخ للأسعار: \u200E" +
                englishDate +
                "\u200E";

            // عرض سعر الصرف بست خانات عشرية
            lblSourceRate.Text =
                "1 " + sourceCurrency +
                " = " + exchangeRate.ToString(
                    "0.000000",
                    CultureInfo.InvariantCulture) +
                " " + targetCurrency;
        }

        private void txtAmount_TextChanged(
            object sender, EventArgs e)
        {
            CalculateConversion();
        }

        private void Currency_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            UpdateCurrencyInfo();
            CalculateConversion();
        }

        private void btnConvert_Click(
            object sender, EventArgs e)
        {
            CalculateConversion(true);
        }

        private void CalculateConversion(bool showMessage = false)
        {
            if (latestData == null ||
                cmbSource.SelectedItem == null ||
                cmbTarget.SelectedItem == null)
            {
                return;
            }

            decimal amount;

            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                lblResult.Text = "0.0000";

                if (showMessage)
                {
                    MessageBox.Show("يرجى إدخال المبلغ المراد تحويله.");
                }

                return;
            }

            if (!decimal.TryParse(
                txtAmount.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out amount))
            {
                lblResult.Text = "0.0000";

                if (showMessage)
                {
                    MessageBox.Show("يرجى إدخال مبلغ رقمي صحيح.");
                }

                return;
            }

            if (amount < 0)
            {
                lblResult.Text = "0.0000";

                if (showMessage)
                {
                    MessageBox.Show("لا يمكن إدخال مبلغ سالب.");
                }

                return;
            }

            string sourceCurrency =
                cmbSource.SelectedItem.ToString();

            string targetCurrency =
                cmbTarget.SelectedItem.ToString();

            decimal sourceRate =
                latestData.Rates[sourceCurrency];

            decimal targetRate =
                latestData.Rates[targetCurrency];

            try
            {
                CurrencyServiceBase converter =
                    new CurrencyConverterService();

                decimal result = converter.ConvertCurrency(
                    amount,
                    sourceRate,
                    targetRate);

                lblResult.Text = result.ToString("N4");
            }
            catch (Exception ex)
            {
                lblResult.Text = "0.0000";

                if (showMessage)
                {
                    MessageBox.Show(
                        "تعذر إجراء عملية التحويل:\n" + ex.Message);
                }
            }
        }

        private void btnSwap_Click(
            object sender, EventArgs e)
        {
            if (cmbSource.SelectedItem == null ||
                cmbTarget.SelectedItem == null)
            {
                return;
            }

            string oldSource =
                cmbSource.SelectedItem.ToString();

            string oldTarget =
                cmbTarget.SelectedItem.ToString();

            cmbSource.SelectedItem = oldTarget;
            cmbTarget.SelectedItem = oldSource;

            UpdateCurrencyInfo();
            CalculateConversion();
        }

        private void btnAddFavorite_Click(
            object sender, EventArgs e)
        {
            if (cmbSource.SelectedItem == null ||
                cmbTarget.SelectedItem == null)
            {
                MessageBox.Show("اختاري العملتين أولاً.");
                return;
            }

            string source =
                cmbSource.SelectedItem.ToString();

            string target =
                cmbTarget.SelectedItem.ToString();

            var existingFavorites = Favorites.GetFavorites();

            if (existingFavorites.Contains(
                Tuple.Create(source, target)))
            {
                MessageBox.Show(
                    "زوج العملات موجود مسبقًا في المفضلة.");

                return;
            }

            Favorites.AddFavorite(source, target);

            MessageBox.Show(
                "تمت إضافة زوج العملات إلى المفضلة بنجاح!");
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void ConvertForm_Load(object sender, EventArgs e) { }

        private void lblAmount_Click(object sender, EventArgs e) { }

        private void cmbTarget_SelectedIndexChanged(
            object sender, EventArgs e)
        { }

        private void lblLatestDate_Click(
            object sender, EventArgs e)
        { }

        private void label3_Click(object sender, EventArgs e) { }
    }
}
