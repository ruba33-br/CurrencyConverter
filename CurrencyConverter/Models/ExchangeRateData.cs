
using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    public class ExchangeRateData
    {
        public string Date { get; set; } = string.Empty;

        public string Base { get; set; } = string.Empty;

        public Dictionary<string, decimal> Rates { get; set; } =
            new Dictionary<string, decimal>();
    }
}
