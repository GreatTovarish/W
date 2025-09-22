using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using PromtWPF.ModelDB; 

namespace PromtWPF.View
{
    public partial class ProductsWindow : Window
    {
        private ObservableCollection<Products> _products;
        private int _userRoleId;

        public ProductsWindow(int userRoleId)
        {
            InitializeComponent();
            _userRoleId = userRoleId;
            LoadProducts();

            
            if (_userRoleId != 1) 
            {
                AddButton.IsEnabled = true;
                EditButton.IsEnabled = false;
                DeleteButton.IsEnabled = false;
            }
        }

        private void LoadProducts()
        {
            using (var db = new PromtEntities1()) 
            {
                
                _products = new ObservableCollection<Products>(db.Products.ToList());
                ProductsDataGrid.ItemsSource = _products;

                
                CollectionViewSource itemCollectionViewSource = (CollectionViewSource)(FindResource("ItemCollectionViewSource"));
                itemCollectionViewSource.Source = _products;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            EditProductWindow editProductWindow = new EditProductWindow(null); 
            if (editProductWindow.ShowDialog() == true)
            {
                LoadProducts(); 
            }
        }
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Products selectedProduct = ProductsDataGrid.SelectedItem as Products;
            if (selectedProduct != null)
            {
                EditProductWindow editProductWindow = new EditProductWindow(selectedProduct);
                if (editProductWindow.ShowDialog() == true)
                {
                    LoadProducts();
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования.");
            }
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Products selectedProduct = ProductsDataGrid.SelectedItem as Products;
            if (selectedProduct != null)
            {
                if (MessageBox.Show("Вы уверены, что хотите удалить этот товар?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (var db = new PromtEntities1())  
                    {
                        
                        Products productToDelete = db.Products.Find(selectedProduct.Id);

                        

                        if (productToDelete != null)
                        {
                            db.Products.Remove(productToDelete);
                            db.SaveChanges();
                            LoadProducts();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось найти продукт для удаления.");
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления.");
            }
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}