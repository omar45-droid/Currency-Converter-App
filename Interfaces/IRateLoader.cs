using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IRateLoader
    {
        DailyExchangeRate LoadFromFile(string filePath);
    }
}
