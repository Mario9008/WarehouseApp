using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using WarehouseApp.Core.Models;

namespace WarehouseApp;

public partial class ProductDialogWindow : Window
{
    public Product Product { get; private set; }

    public ProductDialogWindow(Product product = null)
    {
        InitializeComponent();
        if (product == null)
            Product = new Product();
        else
            Product = new Product
            {
                Id = product.Id,
                Name = product.Name,
                Category = product.Category,
                Manufacturer = product.Manufacturer,
                Supplier = product.Supplier,
                Price = product.Price,
                Stock = product.Stock,
                Discount = product.Discount,
                ImagePath = product.ImagePath,
                WarehouseId = product.WarehouseId
            };
        DataContext = Product;
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Product.Name))
        {
            MessageBox.Show("Наименование товара не может быть пустым.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            NameTextBox.Focus();
            return;
        }
        if (Product.Price <= 0)
        {
            MessageBox.Show("Цена должна быть положительным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            PriceTextBox.Focus();
            return;
        }
        if (Product.Stock < 0)
        {
            MessageBox.Show("Остаток не может быть отрицательным.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            StockTextBox.Focus();
            return;
        }
        if (Product.Discount < 0 || Product.Discount > 100)
        {
            MessageBox.Show("Скидка должна быть от 0 до 100.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            DiscountTextBox.Focus();
            return;
        }
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
    {
        Regex regex = new Regex("[^0-9,.-]");
        e.Handled = regex.IsMatch(e.Text);
    }
}