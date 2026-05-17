using System.Windows;

namespace WarehouseApp.ViewModels;

public class WarehouseDialogViewModel : BaseViewModel
{
    private string _warehouseName = "";
    public string WarehouseName
    {
        get => _warehouseName;
        set { _warehouseName = value; OnPropertyChanged(); }
    }

    public RelayCommand OkCommand { get; }
    public RelayCommand CancelCommand { get; }
    public bool IsConfirmed { get; private set; }

    public WarehouseDialogViewModel()
    {
        OkCommand = new RelayCommand(_ =>
        {
            if (string.IsNullOrWhiteSpace(WarehouseName))
            {
                MessageBox.Show("Наименование склада не может быть пустым.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            IsConfirmed = true;
            CloseWindow();
        });
        CancelCommand = new RelayCommand(_ => CloseWindow());
    }

    private void CloseWindow()
    {
        foreach (var window in Application.Current.Windows)
            if (window is WarehouseDialogWindow w && w.DataContext == this)
            {
                w.DialogResult = IsConfirmed;
                w.Close();
                break;
            }
    }
}