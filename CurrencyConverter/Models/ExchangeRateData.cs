using System;
using System.Collections.Generic;
using System.Text;
namespace CurrencyConverter.Models
{
    public class ExchangeRateData
    {
        public string Date { get; set; }

        public string Base { get; set; }

        public Dictionary<string, decimal> Rates { get; set; }
    }
}
