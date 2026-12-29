using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public class HistorySummary
    {
        public List<HistoryPoint> Points { get; set; }
        public int DaysCount { get; set; }
        public decimal MinRate { get; set; }
        public decimal MaxRate { get; set; }
        public decimal AverageRate { get; set; }

        public HistorySummary()
        {
            Points = new List<HistoryPoint>();
        }
    }
}
