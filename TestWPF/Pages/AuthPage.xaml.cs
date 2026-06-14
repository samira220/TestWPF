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
using TestWPF.DbContext;

namespace TestWPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void BtnAuth_Click(object sender, RoutedEventArgs e)
        {
            var CurrentUser = ConnectionClass.db.users.FirstOrDefault(u => LoginTxt.Text == u.Login && PasswordTxt.Text == u.Password);
            if (CurrentUser != null)
            {
                if (CurrentUser.ID_role == 2)
                {
                    NavigationService.Navigate(new MenuUserPage());
                }
                else if (CurrentUser.ID_role == 3)
                {
                    NavigationService.Navigate(new MenuAdminPage());
                }
                else if (CurrentUser.ID_role == 4)
                {
                    NavigationService.Navigate(new MenuZakazchikPage());
                }
            }
            else
            {
                MessageBox.Show("Заполните все поля или зарегистрируйтесь!", "Ошибка");
            }


        }

        private void BtnGhost_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
