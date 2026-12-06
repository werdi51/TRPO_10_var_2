using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Trpo_10_Vaar_2.Models;
using Trpo_10_Vaar_2.Models.Patterns;


namespace Trpo_10_Vaar_2.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddNew.xaml
    /// </summary>
    public partial class AddNew : Page
    {
        public AddNew()
        {
            InitializeComponent();

            Date.SelectedDate = DateTime.Now;
            Category.ItemsSource = new JSON_Manager().ReadCategories();

        }

        private void BackBtn(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void SaveData(object sender, RoutedEventArgs e)
        {
            string Mess = "";
            if (Date.SelectedDate > DateTime.Now)
            {
                Mess += "Нельзя выбрать дату позже текущей или недопустимо старую дату\n";
            }
            if (Category.SelectedIndex == -1)
            {
                Mess += "Выберите категорию\n";
            }
            if (Count.Text == "" || !double.TryParse(Count.Text, out double res) || res <= 0)
            {
                Mess += "Недопустимое число\n";
            }

            if (Mess != "")
            {
                MessageBox.Show(Mess);
            }
            else
            {
                Spend NewSpend = new Spend
                {
                    CategoryName = Category.Text,
                    Count = double.Parse(Count.Text),
                    Date = Date.SelectedDate.Value,
                    Description = Desc.Text
                };

                SingletonPattern.Instance.AddSpend(NewSpend);

                MessageBox.Show("Данные успешно сохранены");
                NavigationService.GoBack();
            }
        }
    }
}
