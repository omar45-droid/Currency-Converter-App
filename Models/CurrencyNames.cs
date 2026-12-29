using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public static class CurrencyNames
    {
        private static readonly Dictionary<string, string> _names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "USD", "دولار أمريكي" },
            { "ILS", "شيكل" },
            { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" },
            { "SAR", "ريال سعودي" },
            { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" },
            { "QAR", "ريال قطري" },
            { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" },
            { "TRY", "ليرة تركية" }
        };

        public static string GetArabicName(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return "";
            }

            string arabicName;
            if (_names.TryGetValue(code.Trim(), out arabicName))
            {
                return arabicName;
            }

            return code.Trim().ToUpperInvariant();
        }
    }
}
