using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WarehouseApp.Core.Models;
using WarehouseApp.Data.Repositories;
using WarehouseApp.ViewModels;

namespace WarehouseApp;

public partial class WorkWindow : Window
{
    private Organization _currentOrganization;
    private WarehouseRepository _warehouseRepo;
    private ProductRepository _productRepo;
    private ObservableCollection<Warehouse> Warehouses;
    private ObservableCollection<Product> Products;

    public WorkWindow(Organization organization)
    {
        InitializeComponent();
        _currentOrganization = organization;
        CurrentOrgText.Text = $"Организация: {organization.Name}";

        _warehouseRepo = new WarehouseRepository();
        _productRepo = new ProductRepository();

        Warehouses = new ObservableCollection<Warehouse>(_warehouseRepo.GetByOrganizationId(organization.Id));
        WarehousesListBox.ItemsSource = Warehouses;

        Products = new ObservableCollection<Product>();
        ProductsDataGrid.ItemsSource = Products;
    }

    private void WarehousesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = WarehousesListBox.SelectedItem as Warehouse;
        if (selected != null)
            LoadProducts(selected.Id);
    }

    private void LoadProducts(int warehouseId)
    {
        Products.Clear();
        foreach (var p in _productRepo.GetByWarehouseId(warehouseId))
            Products.Add(p);
        ApplyFilterAndSort();
    }

    private void NewWarehouse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new WarehouseDialogViewModel();
        var window = new WarehouseDialogWindow { DataContext = dialog };
        if (window.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.WarehouseName))
        {
            _warehouseRepo.Add(new Warehouse { Name = dialog.WarehouseName, OrganizationId = _currentOrganization.Id });
            RefreshWarehouses();
        }
    }

    private void EditWarehouse_Click(object sender, RoutedEventArgs e)
    {
        var selected = WarehousesListBox.SelectedItem as Warehouse;
        if (selected == null)
        {
            MessageBox.Show("Выберите склад");
            return;
        }
        var dialog = new WarehouseDialogViewModel { WarehouseName = selected.Name };
        var window = new WarehouseDialogWindow { DataContext = dialog };
        if (window.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.WarehouseName))
        {
            selected.Name = dialog.WarehouseName;
            _warehouseRepo.Update(selected);
            RefreshWarehouses();
        }
    }

    private void DeleteWarehouse_Click(object sender, RoutedEventArgs e)
    {
        var selected = WarehousesListBox.SelectedItem as Warehouse;
        if (selected == null)
        {
            MessageBox.Show("Выберите склад");
            return;
        }
        if (MessageBox.Show($"Удалить склад '{selected.Name}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        {
            _warehouseRepo.Delete(selected.Id);
            RefreshWarehouses();
            Products.Clear();
        }
    }

    private void RefreshWarehouses()
    {
        Warehouses.Clear();
        foreach (var w in _warehouseRepo.GetByOrganizationId(_currentOrganization.Id))
            Warehouses.Add(w);
    }

    private void ImportProducts_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Импорт товаров из CSV/Excel будет реализован позже.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilterAndSort();
    private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilterAndSort();

    private void ApplyFilterAndSort()
    {
        var selectedWarehouse = WarehousesListBox.SelectedItem as Warehouse;
        if (selectedWarehouse == null) return;

        var all = _productRepo.GetByWarehouseId(selectedWarehouse.Id).ToList();
        string search = SearchTextBox.Text?.Trim().ToLower() ?? "";
        var filtered = all.Where(p => string.IsNullOrEmpty(search) || p.Name.ToLower().Contains(search)).ToList();

        string sortBy = (SortComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
        switch (sortBy)
        {
            case "По наименованию": filtered = filtered.OrderBy(p => p.Name).ToList(); break;
            case "По цене": filtered = filtered.OrderBy(p => p.Price).ToList(); break;
            case "По остатку": filtered = filtered.OrderBy(p => p.Stock).ToList(); break;
        }
        Products.Clear();
        foreach (var p in filtered) Products.Add(p);
    }

    private void AddProduct_Click(object sender, RoutedEventArgs e)
    {
        var selectedWarehouse = WarehousesListBox.SelectedItem as Warehouse;
        if (selectedWarehouse == null)
        {
            MessageBox.Show("Сначала выберите склад.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var dialog = new ProductDialogWindow();
        if (dialog.ShowDialog() == true)
        {
            var newProduct = dialog.Product;
            newProduct.WarehouseId = selectedWarehouse.Id;
            _productRepo.Add(newProduct);
            LoadProducts(selectedWarehouse.Id);
        }
    }

    private void EditProduct_Click(object sender, RoutedEventArgs e)
    {
        var selectedProduct = ProductsDataGrid.SelectedItem as Product;
        if (selectedProduct == null)
        {
            MessageBox.Show("Выберите товар для редактирования.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var dialog = new ProductDialogWindow(selectedProduct);
        if (dialog.ShowDialog() == true)
        {
            selectedProduct.Name = dialog.Product.Name;
            selectedProduct.Category = dialog.Product.Category;
            selectedProduct.Manufacturer = dialog.Product.Manufacturer;
            selectedProduct.Supplier = dialog.Product.Supplier;
            selectedProduct.Price = dialog.Product.Price;
            selectedProduct.Stock = dialog.Product.Stock;
            selectedProduct.Discount = dialog.Product.Discount;
            selectedProduct.ImagePath = dialog.Product.ImagePath;
            _productRepo.Update(selectedProduct);
            LoadProducts(selectedProduct.WarehouseId);
        }
    }

    private void DeleteProduct_Click(object sender, RoutedEventArgs e)
    {
        var selectedProduct = ProductsDataGrid.SelectedItem as Product;
        if (selectedProduct == null)
        {
            MessageBox.Show("Выберите товар для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (MessageBox.Show($"Удалить товар '{selectedProduct.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            _productRepo.Delete(selectedProduct.Id);
            var selectedWarehouse = WarehousesListBox.SelectedItem as Warehouse;
            if (selectedWarehouse != null)
                LoadProducts(selectedWarehouse.Id);
        }
    }

    private void WarehousesMenu_Click(object sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu();
        menu.Items.Add(new MenuItem { Header = "Добавить", Tag = "add" });
        menu.Items.Add(new MenuItem { Header = "Изменить", Tag = "edit" });
        menu.Items.Add(new MenuItem { Header = "Удалить", Tag = "delete" });
        foreach (MenuItem item in menu.Items)
            item.Click += (s, ev) =>
            {
                var tag = (s as MenuItem).Tag.ToString();
                if (tag == "add") AddProduct_Click(null, null);
                else if (tag == "edit") EditProduct_Click(null, null);
                else if (tag == "delete") DeleteProduct_Click(null, null);
            };
        menu.PlacementTarget = sender as FrameworkElement;
        menu.IsOpen = true;
    }

    private void ProductsMenu_Click(object sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu();
        menu.Items.Add(new MenuItem { Header = "Добавить товар", Tag = "add" });
        menu.Items.Add(new MenuItem { Header = "Изменить товар", Tag = "edit" });
        menu.Items.Add(new MenuItem { Header = "Удалить товар", Tag = "delete" });
        foreach (MenuItem item in menu.Items)
            item.Click += (s, ev) =>
            {
                var tag = (s as MenuItem).Tag.ToString();
                if (tag == "add") AddProduct_Click(null, null);
                else if (tag == "edit") EditProduct_Click(null, null);
                else if (tag == "delete") DeleteProduct_Click(null, null);
            };
        menu.PlacementTarget = sender as FrameworkElement;
        menu.IsOpen = true;
    }

    private void OpenInvoicesList_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Список накладных будет реализован позже.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void CreateInvoice_Click(object sender, RoutedEventArgs e)
    {
        var selectedWarehouse = WarehousesListBox.SelectedItem as Warehouse;
        if (selectedWarehouse == null)
        {
            MessageBox.Show("Выберите склад");
            return;
        }
        var invoiceWin = new InvoiceWindow(_productRepo, selectedWarehouse);
        if (invoiceWin.ShowDialog() == true)
            LoadProducts(selectedWarehouse.Id);
    }

    private void EditInvoice_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Редактирование накладной будет реализовано позже.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void DeleteInvoice_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Удаление накладной будет реализовано позже.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void DirectoriesMenu_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Справочники будут реализованы позже.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => this.Close();
}