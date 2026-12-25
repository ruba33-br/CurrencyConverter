using System;
using System.Collections.Generic;
using System.Text;


namespace CurrencyConverter.Services
{
    public class FavoritesService
    {
        private List<Tuple<string, string>> favorites =
            new List<Tuple<string, string>>();

        public void AddFavorite(string from, string to)
        {
            Tuple<string, string> pair =
                Tuple.Create(from, to);

            if (!favorites.Contains(pair))
            {
                favorites.Add(pair);
            }
        }

        public void RemoveFavorite(string from, string to)
        {
            Tuple<string, string> pair =
                Tuple.Create(from, to);

            favorites.Remove(pair);
        }

        public List<Tuple<string, string>> GetFavorites()
        {
            return new List<Tuple<string, string>>(favorites);
        }
    }
}
