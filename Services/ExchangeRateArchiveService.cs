using System;
using System.Collections.Generic;
using System.IO;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class ExchangeRateArchiveService
    {
        private readonly IRateLoader _loader;
        private readonly SortedList<DateTime, DailyExchangeRate> _archive;

        public ExchangeRateArchiveService(IRateLoader loader)
        {
            _loader = loader;
            _archive = new SortedList<DateTime, DailyExchangeRate>();
        }

        public int Count
        {
            get { return _archive.Count; }
        }

        public List<string> LoadFromFolder(string folderPath)
        {
            List<string> errors = new List<string>();

            if (!Directory.Exists(folderPath))
            {
                return errors;
            }

            string[] files = Directory.GetFiles(folderPath, "*.json");
            foreach (string file in files)
            {
                try
                {
                    AddOrUpdateFromFile(file);
                }
                catch (Exception ex)
                {
                    errors.Add(Path.GetFileName(file) + ": " + ex.Message);
                }
            }

            return errors;
        }

        public DailyExchangeRate AddOrUpdateFromFile(string filePath)
        {
            DailyExchangeRate dailyRate = _loader.LoadFromFile(filePath);
            _archive[dailyRate.Date] = dailyRate;
            return dailyRate;
        }

        public List<DateTime> GetAvailableDates()
        {
            return new List<DateTime>(_archive.Keys);
        }

        public DailyExchangeRate GetByDate(DateTime date)
        {
            DailyExchangeRate dailyRate;
            if (_archive.TryGetValue(date.Date, out dailyRate))
            {
                return dailyRate;
            }

            return null;
        }

        public DailyExchangeRate GetLatestRate()
        {
            if (_archive.Count == 0)
            {
                return null;
            }

            return _archive.Values[_archive.Count - 1];
        }

        public List<string> GetAllCurrencyCodes(bool excludeUsd)
        {
            List<string> codes = new List<string>();
            DailyExchangeRate latest = GetLatestRate();

            if (latest == null)
            {
                return codes;
            }

            foreach (string code in latest.Rates.Keys)
            {
                if (excludeUsd && code.Equals("USD", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                codes.Add(code);
            }

            return codes;
        }

        public List<DailyExchangeRate> GetRatesInRange(DateTime fromDate, DateTime toDate)
        {
            List<DailyExchangeRate> result = new List<DailyExchangeRate>();
            DateTime start = fromDate.Date;
            DateTime end = toDate.Date;

            foreach (KeyValuePair<DateTime, DailyExchangeRate> item in _archive)
            {
                if (item.Key >= start && item.Key <= end)
                {
                    result.Add(item.Value);
                }
            }

            return result;
        }
    }
}
