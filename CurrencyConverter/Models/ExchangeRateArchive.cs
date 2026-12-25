using System;
using System.Collections.Generic;
using System.Text;

namespace CurrencyConverter.Models
{
    public class ExchangeRateArchive
    {
        private SortedList<string, ExchangeRateData> archive =
            new SortedList<string, ExchangeRateData>();

        public void AddRate(ExchangeRateData data)
        {
            if (!archive.ContainsKey(data.Date))
            {
                archive.Add(data.Date, data);
            }
        }

        public SortedList<string, ExchangeRateData> GetAllRates()
        {
            return new SortedList<string, ExchangeRateData>(archive);
        }
    }
}
