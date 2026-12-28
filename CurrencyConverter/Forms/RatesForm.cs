
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using CurrencyConverter.Services;
using CurrencyConverter.Models;

namespace CurrencyConverter.Forms
{
    public partial class RatesForm : Form
    {
        private readonly ArchiveManager manager =
            new ArchiveManager();

        private ExchangeRateArchive archive =
            new ExchangeRateArchive();

        private bool isLoading = true;

        private static readonly CultureInfo EnglishCulture =
            CultureInfo.InvariantCulture;

        public RatesForm()
        {
            InitializeComponent();

            cmbRatesDate.SelectedIndexChanged +=
                cmbRatesDate_SelectedIndexChanged;

            cmbRatesDate.FormatString = "yyyy-MM-dd";
            cmbRatesDate.RightToLeft = RightToLeft.No;

            LoadRates();
        }

        private void LoadRates()
        {
            isLoading = true;

            try
            {
                manager.LoadAllFiles();

                archive = manager.GetArchive();

                SetupGrid();

                var allRates = archive.GetAllRates();

                if (allRates.Count == 0)
                {
                    dgvRates.Rows.Clear();
                    cmbRatesDate.Items.Clear();
                    lblCurrencyCount.Text = "عدد العملات: 0";
                    return;
                }

                UpdateDateComboBox();

                DisplayRates(allRates.Last().Value);
            }
            catch (Exception ex)
            {
                lblCurrencyCount.Text = "عدد العملات: 0";

                MessageBox.Show(
                    "تعذر تحميل بيانات أسعار العملات.\n" +
                    "يرجى التأكد من صحة ملفات JSON.\n\n" +
                    "التفاصيل: " + ex.Message,
                    "خطأ في تحميل البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
            }
        }

        private void SetupGrid()
        {
            dgvRates.Columns.Clear();
            dgvRates.Rows.Clear();

            dgvRates.AutoGenerateColumns = false;
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.ReadOnly = true;
            dgvRates.RowHeadersVisible = false;
            dgvRates.MultiSelect = false;

            dgvRates.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvRates.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvRates.RightToLeft = RightToLeft.Yes;

            dgvRates.Columns.Add("CurrencyCode", "الرمز");
            dgvRates.Columns.Add("CurrencyName", "العملة");
            dgvRates.Columns.Add("ExchangeRate", "لكل دولار");

            foreach (DataGridViewColumn column in dgvRates.Columns)
            {
                column.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                column.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            dgvRates.Columns["ExchangeRate"].ValueType =
                typeof(string);

            dgvRates.Columns["ExchangeRate"]
                .DefaultCellStyle.WrapMode =
                DataGridViewTriState.False;
        }

        private void UpdateDateComboBox()
        {
            var allRates = archive.GetAllRates();

            cmbRatesDate.Items.Clear();

            foreach (var item in allRates)
            {
                cmbRatesDate.Items.Add(item.Key);
            }

            if (cmbRatesDate.Items.Count > 0)
            {
                cmbRatesDate.SelectedIndex =
                    cmbRatesDate.Items.Count - 1;
            }
        }

        private void DisplayRates(ExchangeRateData data)
        {
            dgvRates.Rows.Clear();

            if (data == null ||
                data.Rates == null ||
                data.Rates.Count == 0)
            {
                lblCurrencyCount.Text = "عدد العملات: 0";
                return;
            }

            lblCurrencyCount.Text =
                "عدد العملات: " +
                data.Rates.Count.ToString(EnglishCulture);

            foreach (var rate in data.Rates)
            {
                string currencyName =
                    GetCurrencyName(rate.Key);

                string englishRate =
                    "\u200E" +
                    rate.Value.ToString("0.0000", EnglishCulture) +
                    "\u200E";

                dgvRates.Rows.Add(
                    rate.Key,
                    currencyName,
                    englishRate);
            }
        }

        private string GetCurrencyName(string code)
        {
            switch (code)
            {
                case "USD": return "الدولار الأمريكي";
                case "ILS": return "الشيكل الإسرائيلي";
                case "EUR": return "اليورو";
                case "GBP": return "الجنيه الإسترليني";
                case "JOD": return "الدينار الأردني";
                case "EGP": return "الجنيه المصري";
                case "SAR": return "الريال السعودي";
                case "AED": return "الدرهم الإماراتي";
                case "KWD": return "الدينار الكويتي";
                case "QAR": return "الريال القطري";
                case "BHD": return "الدينار البحريني";
                case "OMR": return "الريال العُماني";
                case "TRY": return "الليرة التركية";
                case "JPY": return "الين الياباني";
                case "CAD": return "الدولار الكندي";
                case "CHF": return "الفرنك السويسري";
                default: return code;
            }
        }

        private void cmbRatesDate_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (isLoading ||
                cmbRatesDate.SelectedItem == null)
                return;

            string selectedDate =
                cmbRatesDate.SelectedItem.ToString();

            var allRates = archive.GetAllRates();

            if (allRates.ContainsKey(selectedDate))
            {
                DisplayRates(allRates[selectedDate]);
            }
            else
            {
                dgvRates.Rows.Clear();
                lblCurrencyCount.Text = "عدد العملات: 0";
            }
        }

        private void btnImportJson_Click(
            object sender, EventArgs e)
        {
            using (OpenFileDialog openFile =
                new OpenFileDialog())
            {
                openFile.Title = "اختيار ملفات أسعار العملات";
                openFile.Filter = "JSON Files (*.json)|*.json";
                openFile.Multiselect = true;

                if (openFile.ShowDialog() != DialogResult.OK)
                    return;

                int successCount = 0;
                int failCount = 0;

                List<string> errors = new List<string>();

                JsonDataService jsonService =
                    new JsonDataService();

                foreach (string file in openFile.FileNames)
                {
                    try
                    {
                        ExchangeRateData data =
                            jsonService.LoadRateFile(file);

                        if (data == null)
                        {
                            throw new Exception(
                                "الملف لا يحتوي على بيانات صحيحة.");
                        }

                        if (archive.GetAllRates().ContainsKey(data.Date))
                        {
                            failCount++;

                            errors.Add(
                                Path.GetFileName(file) +
                                ": هذا التاريخ موجود مسبقًا في الأرشيف.");

                            continue;
                        }

                        archive.AddRate(data);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        failCount++;

                        errors.Add(
                            Path.GetFileName(file) +
                            ": " + ex.Message);
                    }
                }

                if (successCount > 0)
                {
                    isLoading = true;

                    try
                    {
                        UpdateDateComboBox();

                        var allRates = archive.GetAllRates();

                        if (allRates.Count > 0)
                        {
                            DisplayRates(allRates.Last().Value);
                        }
                    }
                    finally
                    {
                        isLoading = false;
                    }
                }

                string result =
                    "تم استيراد " + successCount +
                    " ملف بنجاح.\n" +
                    "عدد الملفات التي لم يتم استيرادها: " +
                    failCount;

                if (errors.Count > 0)
                {
                    result += "\n\nتفاصيل الملفات:\n" +
                        string.Join("\n", errors);
                }

                MessageBox.Show(
                    result,
                    "نتيجة الاستيراد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void dgvRates_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void RatesForm_Load(
            object sender, EventArgs e)
        {
        }
    }
}
