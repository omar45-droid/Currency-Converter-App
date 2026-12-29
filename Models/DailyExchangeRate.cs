using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public class DailyExchangeRate
    {
        private DateTime _date;
        private string _baseCurrency;
        private Dictionary<string, decimal> _rates;

        public DateTime Date
        {
            get { return _date; }
        }

        public string BaseCurrency
        {
            get { return _baseCurrency; }
        }

        public Dictionary<string, decimal> Rates
        {
            get { return new Dictionary<string, decimal>(_rates, StringComparer.OrdinalIgnoreCase); }
        }

        public DailyExchangeRate(DateTime date, string baseCurrency, Dictionary<string, decimal> rates)
        {
            if (string.IsNullOrWhiteSpace(baseCurrency))
            {
                throw new ArgumentException("العملة المرجعية غير موجودة في الملف.");
            }

            if (!baseCurrency.Trim().Equals("USD", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("يجب أن تكون العملة المرجعية USD فقط.");
            }

            if (rates == null || rates.Count == 0)
            {
                throw new ArgumentException("الملف لا يحتوي على أسعار صرف.");
            }

            _date = date.Date;
            _baseCurrency = baseCurrency.Trim().ToUpperInvariant();
            _rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (KeyValuePair<string, decimal> item in rates)
            {
                if (string.IsNullOrWhiteSpace(item.Key))
                {
                    throw new ArgumentException("يوجد رمز عملة فارغ داخل الملف.");
                }

                if (item.Value <= 0m)
                {
                    throw new ArgumentException("سعر العملة " + item.Key + " يجب أن يكون أكبر من صفر.");
                }

                _rates[item.Key.Trim().ToUpperInvariant()] = item.Value;
            }

            if (!_rates.ContainsKey("USD") || _rates["USD"] != 1m)
            {
                throw new ArgumentException("يجب أن يحتوي الملف على USD بسعر يساوي 1.");
            }
        }

        public decimal GetRate(string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                throw new ArgumentException("يرجى اختيار العملة.");
            }

            string key = currencyCode.Trim().ToUpperInvariant();
            decimal rate;
            if (!_rates.TryGetValue(key, out rate))
            {
                throw new KeyNotFoundException("العملة غير موجودة في بيانات هذا اليوم: " + key);
            }

            return rate;
        }

        public List<CurrencyRateRow> ToTableRows()
        {
            List<CurrencyRateRow> rows = new List<CurrencyRateRow>();

            foreach (KeyValuePair<string, decimal> item in _rates)
            {
                CurrencyRateRow row = new CurrencyRateRow();
                row.Code = item.Key;
                row.Name = CurrencyNames.GetArabicName(item.Key);
                row.Rate = item.Value;
                rows.Add(row);
            }

            return rows;
        }
    }
}
