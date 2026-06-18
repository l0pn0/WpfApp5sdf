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
using WpfApp5.DbConnection;

namespace WpfApp5.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public static List<Users> users {  get; set; }
        public AuthPage()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string login = loginN.Text.Trim();
            string password = passwordD.Text.Trim();
            Users users = ConnectionString.Stroy.Users.FirstOrDefault(x => x.login == login && x.password == password);
            if (users != null)
            {
                if (users.id_role == 1)
                {
                    NavigationService.Navigate(new AdminPage());
                }
                else if (users.id_role == 2)
                {
                    NavigationService.Navigate(new ManagerPage());
                }
                else if(users.id_role == 3)
                {
                    NavigationService.Navigate(new ClientPage());
                }
            }
            else
                MessageBox.Show("Неправильный логин или пароль");
        }
    }
}
