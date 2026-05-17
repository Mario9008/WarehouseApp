using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WarehouseApp.Core.Models;
using WarehouseApp.Data.Repositories;
using WarehouseApp.ViewModels;

namespace WarehouseApp;

public partial class InvoiceWindow : Window
{
    private ProductRepository _productRepo;
    private Warehouse _currentWarehouse;
    public ObservableCollection<InvoiceLine> InvoiceLines { get; set; }
    public ObservableCollection<Product> AvailableProducts { get; set; }

    public InvoiceWindow(ProductRepository productRepo, Warehouse currentWarehouse)
    {
        InitializeComponent();
        DataContext = this;

        _productRepo = productRepo;
        _currentWarehouse = currentWarehouse;

        AvailableProducts = new ObservableCollection<Product>(_productRepo.GetByWarehouseId(currentWarehouse.Id));
        InvoiceLines = new ObservableCollection<InvoiceLine>();
        ProductsGrid.ItemsSource = InvoiceLines;
    }

    private void AddRow_Click(object sender, RoutedEventArgs e)
    {
        InvoiceLines.Add(new InvoiceLine());
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        bool isIncome = (InvoiceTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() == "Приход";

        var nonEmptyLines = InvoiceLines.Where(l => l.SelectedProduct != null || l.Quantity > 0).ToList();

        if (nonEmptyLines.Count == 0)
        {
            MessageBox.Show("Добавьте хотя бы один товар.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        foreach (var line in nonEmptyLines)
        {
            if (line.SelectedProduct == null)
            {
                MessageBox.Show("В каждой заполненной строке выберите товар.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (line.Quantity <= 0)
            {
                MessageBox.Show($"Количество товара '{line.SelectedProduct.Name}' должно быть больше нуля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!isIncome && line.Quantity > line.SelectedProduct.Stock)
            {
                MessageBox.Show($"Недостаточно товара '{line.SelectedProduct.Name}' на складе. Остаток: {line.SelectedProduct.Stock}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }

        foreach (var line in nonEmptyLines)
        {
            var product = _productRepo.GetById(line.SelectedProduct.Id);
            if (product != null)
            {
                if (isIncome)
                    product.Stock += line.Quantity;
                else
                    product.Stock -= line.Quantity;
                _productRepo.Update(product);
            }
        }
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

public class InvoiceLine : BaseViewModel
{
    private Product _selectedProduct;
    public Product SelectedProduct
    {
        get => _selectedProduct;
        set { _selectedProduct = value; OnPropertyChanged(); }
    }

    private int _quantity;
    public int Quantity
    {
        get => _quantity;
        set { _quantity = value; OnPropertyChanged(); }
    }
}