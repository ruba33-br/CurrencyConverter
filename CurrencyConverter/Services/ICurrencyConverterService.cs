namespace CurrencyConverter.Services
{
    public interface ICurrencyConverterService
    {
        decimal ConvertCurrency(
            decimal amount,
            decimal sourceRate,
            decimal targetRate
        );
    }
}