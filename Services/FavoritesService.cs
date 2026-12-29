using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class FavoritesService
    {
        private readonly List<Tuple<string, string>> _favorites;

        public FavoritesService()
        {
            _favorites = new List<Tuple<string, string>>();
        }

        public bool AddPair(string fromCode, string toCode)
        {
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
            {
                throw new ArgumentException("يرجى اختيار العملتين أولاً.");
            }

            string from = fromCode.Trim().ToUpperInvariant();
            string to = toCode.Trim().ToUpperInvariant();

            if (ContainsPair(from, to))
            {
                return false;
            }

            _favorites.Add(Tuple.Create(from, to));
            return true;
        }

        public bool ContainsPair(string fromCode, string toCode)
        {
            string from = fromCode.Trim().ToUpperInvariant();
            string to = toCode.Trim().ToUpperInvariant();

            foreach (Tuple<string, string> pair in _favorites)
            {
                if (pair.Item1 == from && pair.Item2 == to)
                {
                    return true;
                }
            }

            return false;
        }

        public bool RemovePair(string fromCode, string toCode)
        {
            string from = fromCode.Trim().ToUpperInvariant();
            string to = toCode.Trim().ToUpperInvariant();

            for (int i = 0; i < _favorites.Count; i++)
            {
                if (_favorites[i].Item1 == from && _favorites[i].Item2 == to)
                {
                    _favorites.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public void Clear()
        {
            _favorites.Clear();
        }

        public List<FavoritePairRow> GetAllRows()
        {
            List<FavoritePairRow> rows = new List<FavoritePairRow>();

            foreach (Tuple<string, string> pair in _favorites)
            {
                FavoritePairRow row = new FavoritePairRow();
                row.FromCurrency = pair.Item1;
                row.ToCurrency = pair.Item2;
                rows.Add(row);
            }

            return rows;
        }
    }
}
