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
using System.Windows.Shapes;
using WpfApp5.DbConnection;

namespace WpfApp5.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddEdOr.xaml
    /// </summary>
    public partial class AddEdOr : Window
    {
        public bool isEd = false;
        public Orders order;
        public static List<Users> users { get; set; }
        public static List<Pvz> pvzs { get; set; }
        public static List<Status> statuses { get; set; }

        public AddEdOr(Orders orders)
        {
            InitializeComponent();
            order = orders;

            users = ConnectionString.Stroy.Users.ToList();
            pvzs = ConnectionString.Stroy.Pvz.ToList();
            statuses = ConnectionString.Stroy.Status.ToList();

            CbUser.ItemsSource = users;
            CbPvz.ItemsSource = pvzs;
            CbStatus.ItemsSource = statuses;
            if (orders != null)
            {
                isEd = true;
                order = orders;


                    calDateOrder.SelectedDate = order.dateOrder;

                    calDateDelivery.SelectedDate = order.dateDelivery;

                CbUser.SelectedItem = CbUser.Items.Cast<Users>().FirstOrDefault(i => i.id == order.id_user);
                CbPvz.SelectedItem = CbPvz.Items.Cast<Pvz>().FirstOrDefault(i => i.id == order.id_pvz);
                CbStatus.SelectedItem = CbStatus.Items.Cast<Status>().FirstOrDefault(i => i.id == order.id_status);
            }
            else
            {
                order = new Orders();
                isEd = false;
            }

            DataContext = order;
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if ( calDateOrder.SelectedDate != null &&
                    calDateDelivery.SelectedDate != null && CbUser.SelectedItem != null &&
                    CbPvz.SelectedItem != null && CbStatus.SelectedItem != null)
                {
                    
                    order.dateOrder = calDateOrder.SelectedDate;
                    order.dateDelivery = calDateDelivery.SelectedDate;
                    order.id_user = (CbUser.SelectedItem as Users).id;
                    order.id_pvz = (CbPvz.SelectedItem as Pvz).id;
                    order.id_status = (CbStatus.SelectedItem as Status).id;

                    if (!isEd)
                    {
                        ConnectionString.Stroy.Orders.Add(order);
                        ConnectionString.Stroy.SaveChanges();
                        MessageBox.Show("Заказ успешно добавлен");
                        Close();
                    }
                    else
                    {
                        ConnectionString.Stroy.SaveChanges();
                        MessageBox.Show("Заказ отредактирован");
                        Close();
                    }
                }
                else
                {
                    MessageBox.Show("Заполните все поля");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
