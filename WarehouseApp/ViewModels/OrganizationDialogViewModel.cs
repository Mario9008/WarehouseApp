using System.Windows;

namespace WarehouseApp.ViewModels;

public class OrganizationDialogViewModel : BaseViewModel
{
    private string _organizationName = "";
    public string OrganizationName
    {
        get => _organizationName;
        set { _organizationName = value; OnPropertyChanged(); }
    }

    public RelayCommand OkCommand { get; }
    public RelayCommand CancelCommand { get; }
    public bool IsConfirmed { get; private set; }

    public OrganizationDialogViewModel()
    {
        OkCommand = new RelayCommand(_ =>
        {
            if (string.IsNullOrWhiteSpace(OrganizationName))
            {
                MessageBox.Show("Наименование организации не может быть пустым.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
            if (window is OrganizationDialogWindow w && w.DataContext == this)
            {
                w.DialogResult = IsConfirmed;
                w.Close();
                break;
            }
    }
}