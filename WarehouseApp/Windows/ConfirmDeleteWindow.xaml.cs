using System.Windows;

namespace WarehouseApp;
public partial class ConfirmDeleteWindow : Window
{
    private readonly string _orgName;
    public ConfirmDeleteWindow(string orgName)
    {
        InitializeComponent();
        _orgName = orgName;
        ConfirmTextBox.TextChanged += (s, e) => OkButton.IsEnabled = ConfirmTextBox.Text == _orgName;
    }
    private void OkButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;
    private void CancelButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}