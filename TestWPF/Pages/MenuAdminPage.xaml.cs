using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using TestWPF.DbContext;

namespace TestWPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для MenuAdminPage.xaml
    /// </summary>
    public partial class MenuAdminPage : Page
    {
        private ICollectionView _productsView;
        public MenuAdminPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Получаем продукты из вашей базы данных и передаем в ListView
                var lisst = ConnectionClass.db.product.ToList();

                if (lisst.Count == 0)
                {
                    MessageBox.Show("База данных подключена успешно, но в таблице 'product' нет записей!", "Внимание");
                }

                DataGrProduct.ItemsSource = lisst;
            }
            catch (Exception ex)
            {
                // Если возникнет ошибка подключения к SQL Server - программа не зависнет, а покажет её текст
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}\n\n{ex.InnerException?.Message}", "Ошибка");
            }

            var list = ConnectionClass.db.product.ToList();
            _productsView = CollectionViewSource.GetDefaultView(list);
            DataGrProduct.ItemsSource = _productsView;

        }
    }
}
