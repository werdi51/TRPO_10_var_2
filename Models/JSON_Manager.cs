using System.IO;
using System.Linq;
using System.Text.Json;

namespace Trpo_10_Vaar_2.Models
{
    public class JSON_Manager
    {
        private const string CategoriesFileName = "categories.json";
        private const string SpendsFileName = "spends.json";

        private readonly string categoriesFilePath = Path.Combine(AppContext.BaseDirectory, CategoriesFileName);
        private readonly string spendsFilePath = Path.Combine(AppContext.BaseDirectory, SpendsFileName);

        public List<string> ReadCategories()
        {
            if (!File.Exists(categoriesFilePath))
            {
                return new List<string>();
            }

            string json = File.ReadAllText(categoriesFilePath);
            List<string> categories = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();

            if (categories.Count == 0 || categories[0] != "")
            {
                categories.Insert(0, "");
            }

            return categories;
        }

        public void WriteCategories(List<string> categories)
        {
            List<string> categoriesToWrite = new List<string>(categories);

            if (categoriesToWrite.Count == 0 || categoriesToWrite[0] != "")
            {
                categoriesToWrite.Insert(0, "");
            }

            string json = JsonSerializer.Serialize(categoriesToWrite);
            File.WriteAllText(categoriesFilePath, json);
        }


        //______________________________________________________________________________________________________________________________
        public List<Spend> ReadSpends()
        {
            if (!File.Exists(spendsFilePath))
            {
                return new List<Spend>();
            }
            string json = File.ReadAllText(spendsFilePath);
            List<Spend> spends = JsonSerializer.Deserialize<List<Spend>>(json) ?? new List<Spend>();
            return spends;
        }

        public void WriteSpends(List<Spend> spends)
        {
            string json = JsonSerializer.Serialize(spends);
            File.WriteAllText(spendsFilePath, json);
        }
        //______________________________________________________________________________________________________________________________

    }
}
