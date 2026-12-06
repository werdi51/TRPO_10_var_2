using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Trpo_10_Vaar_2.Models.Patterns
{
    public class SingletonPattern
    {
        private static readonly SingletonPattern _instance = new SingletonPattern();

        private readonly List<Spend> _spends = new List<Spend>();

        private readonly JSON_Manager _jsonManager = new JSON_Manager();

        private SingletonPattern()
        {
            _spends.AddRange(_jsonManager.ReadSpends());
        }
        public static SingletonPattern Instance
        {
            get
            {
                return _instance;
            }
        }

        public void AddSpend(Spend spend)
        {
            _spends.Add(spend);
            _jsonManager.WriteSpends(_spends);
        }
        public double GetTotalSpends()
        {
            double total = 0;
            foreach (var spend in _spends)
            {
                total += spend.Count;
            }
            return total;
        }

        public List<Spend> FilterByCategory(string category)
        {
            if (string.IsNullOrEmpty(category))
            {
                return _spends;
            }
            return _spends.Where(s => s.CategoryName == category).ToList();
        }

        public List<Spend> GetSpends()
        {
            return _spends;
        }

        public double FilteredGetSpends(string category)
        {
            double total = 0;
            foreach (var spend in _spends.Where(s => s.CategoryName == category))
            {
                total += spend.Count;
            }
            return total;


        }
    }
}
