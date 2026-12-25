
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using System.Globalization;
using System.Threading;
using System.IO;

using CurrencyConverter.Services;
using CurrencyConverter.Models;

namespace CurrencyConverter.Forms
{
    public partial class RatesForm : Form
    {
        private ArchiveManager manager = new ArchiveManager();

        private ExchangeRateArchive archive =
            new ExchangeRateArchive();

        private bool isLoading = true;

        public RatesForm()
        {
            CultureInfo culture = new CultureInfo("en-US");

            culture.DateTimeFormat.Calendar =
                new GregorianCalendar();

            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            InitializeComponent();

            dtpRatesDate.RightToLeft = RightToLeft.No;
            dtpRatesDate.Format = DateTimePickerFormat.Custom;
            dtpRatesDate.CustomFormat = "yyyy-MM-dd";
            dtpRatesDate.ShowUpDown = false;

            LoadRates();
        }

        private void LoadRates()
        {
            try
            {
                isLoading = true;

                manager.LoadAllFiles();
                archive = manager.GetArchive();

                SetupGrid();

                var allRates = archive.GetAllRates();

                if (allRates.Count == 0)
                {
                    dgvRates.Rows.Clear();
                    lblCurrencyCount.Text = "عدد العملات: 0";

                    MessageBox.Show(
                        "لا توجد بيانات أسعار متاحة للعرض.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                UpdateDateRange();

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
            dgvRates.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvRates.MultiSelect = false;
            dgvRates.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvRates.Columns.Add("CurrencyCode", "الرمز");
            dgvRates.Columns.Add("CurrencyName", "العملة");
            dgvRates.Columns.Add("ExchangeRate", "لكل دولار");

            dgvRates.Columns["ExchangeRate"]
                .DefaultCellStyle.Format = "F4";
        }


        private void UpdateDateRange()
        {
            var allRates = archive.GetAllRates();

            if (allRates.Count == 0)
                return;

            DateTime firstDate = DateTime.ParseExact(
                allRates.First().Key,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            DateTime latestDate = DateTime.ParseExact(
                allRates.Last().Key,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            dtpRatesDate.MinDate = firstDate;
            dtpRatesDate.MaxDate = latestDate;
            dtpRatesDate.Value = latestDate;
        }

     
        private void DisplayRates(ExchangeRateData data)
        {
            dgvRates.Rows.Clear();

            if (data == null || data.Rates == null ||
                data.Rates.Count == 0)
            {
                lblCurrencyCount.Text = "عدد العملات: 0";

                MessageBox.Show(
                    "لا توجد أسعار مسجلة لهذا التاريخ.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            lblCurrencyCount.Text =
                "عدد العملات: " + data.Rates.Count;

            foreach (var rate in data.Rates)
            {
                string currencyName = rate.Key;

                switch (rate.Key)
                {
                    case "USD":
                        currencyName = "الدولار الأمريكي";
                        break;
                    case "ILS":
                        currencyName = "الشيكل الإسرائيلي";
                        break;
                    case "EUR":
                        currencyName = "اليورو";
                        break;
                    case "GBP":
                        currencyName = "الجنيه الإسترليني";
                        break;
                    case "JOD":
                        currencyName = "الدينار الأردني";
                        break;
                    case "SAR":
                        currencyName = "الريال السعودي";
                        break;
                    case "AED":
                        currencyName = "الدرهم الإماراتي";
                        break;
                    case "EGP":
                        currencyName = "الجنيه المصري";
                        break;
                    case "TRY":
                        currencyName = "الليرة التركية";
                        break;
                    case "JPY":
                        currencyName = "الين الياباني";
                        break;
                    case "CAD":
                        currencyName = "الدولار الكندي";
                        break;
                    case "CHF":
                        currencyName = "الفرنك السويسري";
                        break;
                }

                dgvRates.Rows.Add(
                    rate.Key,
                    currencyName,
                    rate.Value.ToString("F4")
                );
            }
        }

  
        private void dtpRatesDate_ValueChanged(
            object sender, EventArgs e)
        {
            if (isLoading)
                return;

            string selectedDate =
                dtpRatesDate.Value.ToString(
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture);

            var allRates = archive.GetAllRates();

            if (allRates.ContainsKey(selectedDate))
            {
                DisplayRates(allRates[selectedDate]);
            }
            else
            {
                dgvRates.Rows.Clear();
                lblCurrencyCount.Text = "عدد العملات: 0";

                MessageBox.Show(
                    "لا توجد أسعار مسجلة في التاريخ المحدد.\n" +
                    "يرجى اختيار تاريخ آخر.",
                    "لا توجد بيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnImportJson_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFile = new OpenFileDialog())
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
                            ": تعذر قراءة الملف. " + ex.Message);
                    }
                }

                if (successCount > 0)
                {
                    isLoading = true;

                    try
                    {
                        UpdateDateRange();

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

        private void RatesForm_Load(object sender, EventArgs e)
        {
        }
    }
}

