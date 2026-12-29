using System;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class CurrencyConverterService : ExchangeServiceBase, ICurrencyConverter
    {
        public override string GetServiceName()
        {
            return "خدمة تحويل العملات";
        }

        public decimal Convert(decimal amount, string fromCode, string toCode, DailyExchangeRate dailyRate)
        {
            if (dailyRate == null)
            {
                throw new InvalidOperationException("لا توجد أسعار صرف متاحة للتحويل.");
            }

            if (amount < 0m)
            {
                throw new ArgumentException("يجب إدخال مبلغ غير سالب (صفر أو أكبر).");
            }

            ValidateCurrencyCode(fromCode);
            ValidateCurrencyCode(toCode);

            decimal rateFrom = dailyRate.GetRate(fromCode);
            decimal rateTo = dailyRate.GetRate(toCode);

            return amount * (rateTo / rateFrom);
        }

        public decimal GetUnitRate(string fromCode, string toCode, DailyExchangeRate dailyRate)
        {
            return Convert(1m, fromCode, toCode, dailyRate);
        }
    }
}
