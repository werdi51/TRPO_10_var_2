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

namespace Trpo_10_Vaar_2.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddCategory.xaml
    /// </summary>
    public partial class AddCategory : Window
    {
        public AddCategory()
        {
            InitializeComponent();
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void SaveCategory(object sender, RoutedEventArgs e)
        {
            if (CategoryName.Text == "")
            {
                MessageBox.Show("Введите название категории");
            }
            else
            {
                List<string> categories = new JSON_Manager().ReadCategories();
                categories.Add(CategoryName.Text);
                new JSON_Manager().WriteCategories(categories);

                MessageBox.Show("Категория успешно добавлена");
                this.Close();
            }
        }
    }
}
