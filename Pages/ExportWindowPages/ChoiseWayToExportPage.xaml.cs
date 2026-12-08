using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Trpo_10_Vaar_2.Pages.ExportWindowPages
{

    public partial class ChoiseWayToExportPage : Page
    {
        public ChoiseWayToExportPage()
        {
            InitializeComponent();
        }

        private void JsonExporter(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new JsonExporterPage());
        }

        private void CsvExporteer(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CsvExporterPage());
        }

    }
}

