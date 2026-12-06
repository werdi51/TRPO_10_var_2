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
using Trpo_10_Vaar_2.Windows;
using Trpo_10_Vaar_2.Models;
using Trpo_10_Vaar_2.Models.Patterns;

namespace Trpo_10_Vaar_2.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();

            Update();

        }

        private void NewEl(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddNew());
            Update();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ExportWindow ExWin = new ExportWindow();

            ExWin.ShowDialog();
        }

        private void AddCategoryWindow(object sender, RoutedEventArgs e)
        {
            AddCategory addCategoryWindow = new AddCategory();
            addCategoryWindow.ShowDialog();
            Update();
        }

        private void CategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CategoryFilter.SelectedIndex == -1 || CategoryFilter.SelectedIndex == 0)
            {
                Grid.ItemsSource = SingletonPattern.Instance.GetSpends();
                CategorySpendsText.Text = "...";

            }
            else
            {
                string selectedCategory = CategoryFilter.SelectedItem.ToString();
                Grid.ItemsSource = SingletonPattern.Instance.FilterByCategory(selectedCategory);
                CategorySpendsText.Text = SingletonPattern.Instance.FilteredGetSpends(selectedCategory).ToString();
            }
        }

        public void Update()
        {
            CategoryFilter.ItemsSource = new JSON_Manager().ReadCategories();

            Grid.ItemsSource = SingletonPattern.Instance.GetSpends();
            TotalSpendsText.Text = SingletonPattern.Instance.GetTotalSpends().ToString();
        }
    }
}
