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
using WpfApp5.Windows;

namespace WpfApp5.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        public static List<Orders> orders { get; set; }
        public Orders currentOrders;
        public OrderPage()
        {
            InitializeComponent();
            orders = ConnectionString.Stroy.Orders.ToList();
            this.DataContext = this;
        }
        private void Deletebtn_Click(object sender, RoutedEventArgs e)
        {


                                   

            var del = productLs.SelectedItem as Orders;
            if (del != null)
            {
                var pr = ConnectionString.Stroy.Orders.FirstOrDefault(i => i.id == del.id);
                var it = ConnectionString.Stroy.OrderItems.Where(i => i.id_order == del.id);
                ConnectionString.Stroy.OrderItems.RemoveRange(it);
                ConnectionString.Stroy.Orders.Remove(pr);
                ConnectionString.Stroy.SaveChanges();
                orders = ConnectionString.Stroy.Orders.ToList();
                productLs.ItemsSource = orders;


            }

        }
        private void productLs_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            currentOrders = productLs.SelectedItem as Orders;
            AddEdOr addEdit = new AddEdOr(currentOrders);
            addEdit.ShowDialog();
            orders = ConnectionString.Stroy.Orders.ToList();
            productLs.ItemsSource = orders;

        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            AddEdOr addEdit = new AddEdOr(null);
            addEdit.ShowDialog();
            orders = ConnectionString.Stroy.Orders.ToList();
            productLs.ItemsSource = orders;

        }
    }
}
