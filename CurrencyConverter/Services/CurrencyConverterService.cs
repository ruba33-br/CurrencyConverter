using System;
using System.Collections.Generic;
using System.Text;

namespace CurrencyConverter.Services
{
    public class CurrencyConverterService : CurrencyServiceBase, ICurrencyConverterService
    {
        public override decimal ConvertCurrency(
             decimal amount,
            decimal sourceRate,
            decimal targetRate)
        {
            if (sourceRate <= 0 || targetRate <= 0)
            {
                throw new ArgumentException("Invalid exchange rate");
            }

            decimal result = amount * (targetRate / sourceRate);

            return result;
        }
    }
}
