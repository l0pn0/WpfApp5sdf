using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    /// Логика взаимодействия для AddEdit.xaml
    /// </summary>
    public partial class AddEdit : Window
    {
        public bool isEd = false;
        public Products product;
        public static List<Suppliers> suppliers { get; set; }
        public static List<Proizvods> proizvods{ get; set; }
        public static List<Categories> categories { get; set; }
        public static List<Units> Units { get; set; }


        public AddEdit(Products products)
        {
            InitializeComponent();
            product = products;
            suppliers = ConnectionString.Stroy.Suppliers.ToList();
            proizvods = ConnectionString.Stroy.Proizvods.ToList();
            categories = ConnectionString.Stroy.Categories.ToList();
            Units = ConnectionString.Stroy.Units.ToList();
            cBSuppliers.ItemsSource = suppliers;
            cBProizv.ItemsSource = proizvods;
            cBCategories.ItemsSource = categories;
            cBUnits.ItemsSource = Units;
            if (products != null) 
            {
                isEd = true;
                product = products;
                txbName.Text = product.name;
                txbPrice.Text = product.price.ToString();
                txbSale.Text = product.sale.ToString();
                txbCount.Text = product.count.ToString();
                cBSuppliers.SelectedItem = cBSuppliers.Items.Cast<Suppliers>().FirstOrDefault(i=> i.id == product.id_suppliers);
                cBProizv.SelectedItem = cBProizv.Items.Cast<Proizvods>().FirstOrDefault(i => i.id == product.id_proizvods);
                cBCategories.SelectedItem = cBCategories.Items.Cast<Categories>().FirstOrDefault(i=> i.id == product.id_categories);
                cBUnits.SelectedItem = cBUnits.Items.Cast<Units>().FirstOrDefault(i => i.id == product.id_units);

            }
            else
            {
                product = new Products();
                isEd = false;
            }
                DataContext = product;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txbName.Text != string.Empty && txbPrice.Text != string.Empty && txbSale.Text != string.Empty && txbCount.Text != string.Empty && cBSuppliers.SelectedItem != null && cBProizv.SelectedItem != null && cBCategories.SelectedItem != null && cBUnits.SelectedItem != null)
                {
                    product.name = txbName.Text;
                    product.price = Convert.ToInt32(txbPrice.Text);
                    product.sale = Convert.ToInt32(txbSale.Text);
                    product.count = Convert.ToInt32(txbCount.Text);
                    product.id_categories = (cBCategories.SelectedItem as Categories).id;
                    product.id_proizvods = (cBProizv.SelectedItem as Proizvods).id;
                    product.id_suppliers = (cBSuppliers.SelectedItem as Suppliers).id;
                    product.id_units = (cBUnits.SelectedItem as Units).id;
                    if (product.price < 0 || product.sale < 0 || product.count < 0 )
                    {

                    }
                    else if (!isEd)
                    {
                        ConnectionString.Stroy.Products.Add(product);
                        ConnectionString.Stroy.SaveChanges();
                        MessageBox.Show($"добавилось");
                        Close();
                    }
                    else
                    {
                        ConnectionString.Stroy.SaveChanges();
                        Close();
                        MessageBox.Show($"редакнулось");
                    }
                }
            }
            catch(Exception ex) 
            {
                MessageBox.Show($"Ошибка{ex}");
            }
        }
    }
}
