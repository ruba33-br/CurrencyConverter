
namespace CurrencyConverter.Services
{
    public abstract class CurrencyServiceBase
    {
        public abstract decimal ConvertCurrency(
            decimal amount,
            decimal sourceRate,
            decimal targetRate
        );
    }
}
