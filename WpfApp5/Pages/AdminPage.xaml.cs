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
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public static List<Products> products {  get; set; }
        public static List<Suppliers> suppliers { get; set; }
        public Suppliers sup;
        public Products currentProduct;

        public AdminPage()
        {
            InitializeComponent();
            products = ConnectionString.Stroy.Products.ToList();
            suppliers = ConnectionString.Stroy.Suppliers.ToList();
            suppliers.Insert(0, new Suppliers { id = -1, name = "все" });
            FiltCmb.ItemsSource = suppliers;
            Upl();
            this.DataContext = this;

        }

        private void FiltCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            sup = FiltCmb.SelectedItem as Suppliers;
            //if (sp != null) 
            //{
            //    productLs.ItemsSource = products.Where(i =>  i.id_suppliers == sp.id).ToList();
            //}
            Upl();

        }



        private void SortCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (SortCmb.SelectedIndex == 0)
            //{

            //}
            //else if (SortCmb.SelectedIndex == 1)
            //{
            //    productLs.ItemsSource = products.Where(i => i.sale >= 0 && i.sale < 11);
            //}
            //else if (SortCmb.SelectedIndex == 2)
            //{
            //    productLs.ItemsSource = products.Where(i => i.sale >= 11 && i.sale < 15);
            //}
            //else if (SortCmb.SelectedIndex == 3)
            //{
            //    productLs.ItemsSource = products.Where(i => i.sale >= 15);
            //}
            Upl();

        }

        private void Deletebtn_Click(object sender, RoutedEventArgs e)
        {
            var del = productLs.SelectedItem as Products;
            if (del != null) 
            {
                bool isO = ConnectionString.Stroy.OrderItems.Any(i=>i.id_product == del.id);
                var asd = ConnectionString.Stroy.Products.FirstOrDefault(i=> i.id ==  del.id);
                if (!isO)
                {
                    ConnectionString.Stroy.Products.Remove(asd);
                    ConnectionString.Stroy.SaveChanges();
                    products = ConnectionString.Stroy.Products.ToList();
                    productLs.ItemsSource = products;
                }
                MessageBox.Show("есть заказ");
            }

        }

        public void Upl()
        {
            List<Products> filter = products.ToList();

            if (sup != null && sup.id != -1)
            {
                filter = filter.Where(i => i.id_suppliers == sup.id).ToList();
            }


            if (SortCmb.SelectedIndex == 0)
            {

            }
            else if (SortCmb.SelectedIndex == 1)
            {
                filter = filter.Where(i => i.sale >= 0 && i.sale < 11).ToList();
            }
            else if (SortCmb.SelectedIndex == 2)
            {
                filter = filter.Where(i => i.sale >= 11 && i.sale < 15).ToList();
            }
            else if (SortCmb.SelectedIndex == 3)
            {
                filter = filter.Where(i => i.sale >= 15).ToList();
            }

            filter = filter.Where(i => i.name.ToLower().Contains(SearchTb.Text.ToLower())).ToList();

            productLs.ItemsSource = filter;
        }

        private void SearchTb_TextChanged(object sender, TextChangedEventArgs e)
        {
            //productLs.ItemsSource = products.Where(i=> i.name.ToLower().Contains(SearchTb.Text.ToLower()));
            Upl();
        }

        private void productLs_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            currentProduct = productLs.SelectedItem as Products;
            AddEdit addEdit = new AddEdit(currentProduct);
            addEdit.ShowDialog();
            products = ConnectionString.Stroy.Products.ToList();
            productLs.ItemsSource = products;

        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            AddEdit addEdit = new AddEdit(null);
            addEdit.ShowDialog();
            products = ConnectionString.Stroy.Products.ToList();
            productLs.ItemsSource = products;

        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage());
        }
    }
}
