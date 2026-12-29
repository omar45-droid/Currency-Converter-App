using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class JsonRateLoader : IRateLoader
    {
        public DailyExchangeRate LoadFromFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                throw new FileNotFoundException("الملف غير موجود: " + filePath);
            }

            string jsonText = File.ReadAllText(filePath);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            Dictionary<string, object> data = serializer.Deserialize<Dictionary<string, object>>(jsonText);

            if (data == null)
            {
                throw new FormatException("محتوى ملف JSON غير صالح.");
            }

            if (!data.ContainsKey("date") || !data.ContainsKey("base") || !data.ContainsKey("rates"))
            {
                throw new FormatException("يجب أن يحتوي الملف على الحقول: date و base و rates.");
            }

            string dateText = Convert.ToString(data["date"], CultureInfo.InvariantCulture);
            DateTime parsedDate;
            if (!DateTime.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                throw new FormatException("صيغة التاريخ غير صحيحة في الملف، المطلوب yyyy-MM-dd.");
            }

            string baseCurrency = Convert.ToString(data["base"], CultureInfo.InvariantCulture);
            Dictionary<string, object> rawRates = data["rates"] as Dictionary<string, object>;
            if (rawRates == null || rawRates.Count == 0)
            {
                throw new FormatException("قائمة أسعار العملات (rates) غير صالحة أو فارغة.");
            }

            Dictionary<string, decimal> rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, object> item in rawRates)
            {
                decimal rateValue;
                try
                {
                    rateValue = Convert.ToDecimal(item.Value, CultureInfo.InvariantCulture);
                }
                catch
                {
                    throw new FormatException("سعر العملة " + item.Key + " ليس رقماً صالحاً.");
                }

                rates[item.Key] = rateValue;
            }

            return new DailyExchangeRate(parsedDate, baseCurrency, rates);
        }
    }
}
