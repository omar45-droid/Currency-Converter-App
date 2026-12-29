using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface ICurrencyConverter
    {
        decimal Convert(decimal amount, string fromCode, string toCode, DailyExchangeRate dailyRate);
        decimal GetUnitRate(string fromCode, string toCode, DailyExchangeRate dailyRate);
    }
}
