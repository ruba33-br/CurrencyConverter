
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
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
            catch
            {
                throw new Exception("ملف JSON غير صالح.");
            }

            
            string dateText = (string)jsonObject["Date"];

            DateTime date;

            if (string.IsNullOrWhiteSpace(dateText) ||
                !DateTime.TryParseExact(
                    dateText,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out date))
            {
                throw new Exception("تاريخ الملف غير صحيح.");
            }


            string baseCurrency = (string)jsonObject["Base"];

            if (baseCurrency != "USD")
            {
                throw new Exception("العملة الأساسية يجب أن تكون USD.");
            }

            JToken ratesToken = jsonObject["Rates"];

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
                        "سعر العملة " + rate.Name + " يجب أن يكون أكبر من صفر.");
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
                jsonObject.ToObject<ExchangeRateData>();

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
