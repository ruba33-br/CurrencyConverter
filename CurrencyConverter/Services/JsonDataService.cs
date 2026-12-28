
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class JsonDataService
    {
        public ExchangeRateData LoadRateFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("الملف غير موجود.");
            }

            string json = File.ReadAllText(filePath);

            JObject jsonObject;

            try
            {
                jsonObject = JObject.Parse(json);
            }
            catch (JsonReaderException ex)
            {
                throw new Exception("ملف JSON غير صالح: " + ex.Message);
            }

            // قراءة التاريخ سواء كان اسمه date أو Date
            string dateText =
                (string)jsonObject.GetValue(
                    "date",
                    StringComparison.OrdinalIgnoreCase);

            // تحويل الأرقام العربية إلى إنجليزية
            if (dateText != null)
            {
                dateText = new string(
                    dateText.Select(c =>
                    {
                        int digit =
                            CharUnicodeInfo.GetDecimalDigitValue(c);

                        if (digit >= 0 && digit <= 9)
                        {
                            return (char)('0' + digit);
                        }

                        return c;
                    }).ToArray());

                dateText = dateText.Trim();
            }

            DateTime date;

            if (string.IsNullOrWhiteSpace(dateText) ||
                !DateTime.TryParseExact(
                    dateText,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out date))
            {
                throw new Exception(
                    "تاريخ الملف غير صحيح. يجب أن يكون بالشكل yyyy-MM-dd.");
            }

            // قراءة العملة الأساسية
            string baseCurrency =
                (string)jsonObject.GetValue(
                    "base",
                    StringComparison.OrdinalIgnoreCase);

            if (baseCurrency != "USD")
            {
                throw new Exception("العملة الأساسية يجب أن تكون USD.");
            }

            // قراءة أسعار العملات
            JToken ratesToken =
                jsonObject.GetValue(
                    "rates",
                    StringComparison.OrdinalIgnoreCase);

            if (ratesToken == null ||
                ratesToken.Type != JTokenType.Object)
            {
                throw new Exception("بيانات أسعار العملات غير موجودة.");
            }

            JObject ratesObject = (JObject)ratesToken;

            if (ratesObject["USD"] == null)
            {
                throw new Exception("سعر USD غير موجود.");
            }

            foreach (var rate in ratesObject.Properties())
            {
                decimal rateValue;

                if (!decimal.TryParse(
                    rate.Value.ToString(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out rateValue))
                {
                    throw new Exception(
                        "سعر العملة " + rate.Name + " يجب أن يكون رقماً.");
                }

                if (rateValue <= 0)
                {
                    throw new Exception(
                        "سعر العملة " + rate.Name +
                        " يجب أن يكون أكبر من صفر.");
                }
            }

            decimal usdRate = decimal.Parse(
                ratesObject["USD"].ToString(),
                CultureInfo.InvariantCulture);

            if (usdRate != 1)
            {
                throw new Exception("سعر USD يجب أن يساوي 1.");
            }

            ExchangeRateData data =
                new ExchangeRateData();

            // حفظ التاريخ بصيغة إنجليزية موحدة
            data.Date = date.ToString(
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            data.Base = baseCurrency;

            data.Rates =
                ratesObject.ToObject<Dictionary<string, decimal>>();

            return data;
        }

        public void LoadFilesIntoArchive(
            List<string> filePaths,
            ExchangeRateArchive archive)
        {
            if (filePaths == null)
            {
                throw new ArgumentNullException("filePaths");
            }

            if (archive == null)
            {
                throw new ArgumentNullException("archive");
            }

            foreach (string filePath in filePaths)
            {
                ExchangeRateData data = LoadRateFile(filePath);

                archive.AddRate(data);
            }
        }
    }
}
