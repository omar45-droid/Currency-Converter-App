using System;

namespace CurrencyConverterApp.Services
{
    public abstract class ExchangeServiceBase
    {
        public abstract string GetServiceName();

        protected void ValidateCurrencyCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("يرجى اختيار العملة.");
            }
        }

        public virtual string FormatValue(decimal value)
        {
            return value.ToString("F4");
        }
    }
}
