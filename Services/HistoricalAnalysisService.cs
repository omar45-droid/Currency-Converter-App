using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class HistoricalAnalysisService : ExchangeServiceBase
    {
        public override string GetServiceName()
        {
            return "خدمة التحليل التاريخي";
        }

        public HistorySummary BuildSummary(ExchangeRateArchiveService archive, string currencyCode, DateTime fromDate, DateTime toDate)
        {
            ValidateCurrencyCode(currencyCode);

            if (fromDate.Date > toDate.Date)
            {
                throw new ArgumentException("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ النهاية.");
            }

            string code = currencyCode.Trim().ToUpperInvariant();
            List<DailyExchangeRate> days = archive.GetRatesInRange(fromDate, toDate);
            HistorySummary summary = new HistorySummary();

            foreach (DailyExchangeRate day in days)
            {
                if (day.Rates.ContainsKey(code))
                {
                    HistoryPoint point = new HistoryPoint();
                    point.Date = day.Date;
                    point.Rate = day.GetRate(code);
                    summary.Points.Add(point);
                }
            }

            if (summary.Points.Count == 0)
            {
                return summary;
            }

            decimal min = summary.Points[0].Rate;
            decimal max = summary.Points[0].Rate;
            decimal sum = 0m;

            foreach (HistoryPoint point in summary.Points)
            {
                if (point.Rate < min)
                {
                    min = point.Rate;
                }

                if (point.Rate > max)
                {
                    max = point.Rate;
                }

                sum += point.Rate;
            }

            summary.DaysCount = summary.Points.Count;
            summary.MinRate = min;
            summary.MaxRate = max;
            summary.AverageRate = sum / summary.Points.Count;

            return summary;
        }
    }
}
