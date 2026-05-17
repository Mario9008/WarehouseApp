using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using WarehouseApp.Core.Models;
using WarehouseApp.Data.Repositories;
using WarehouseApp.ViewModels;

namespace WarehouseApp;

public partial class MainWindow : Window
{
    private OrganizationRepository _orgRepo;
    private ObservableCollection<Organization> Organizations;

    public MainWindow()
    {
        InitializeComponent();
        _orgRepo = new OrganizationRepository();
        Organizations = new ObservableCollection<Organization>(_orgRepo.GetAll());
        OrganizationsListBox.ItemsSource = Organizations;
    }

    private void OrgButton_Click(object sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu();
        menu.Items.Add(new MenuItem { Header = "Новая организация", Tag = "new" });
        menu.Items.Add(new MenuItem { Header = "Изменить организацию", Tag = "edit" });
        menu.Items.Add(new MenuItem { Header = "Удалить организацию", Tag = "delete" });
        foreach (MenuItem item in menu.Items) item.Click += OrgMenuItem_Click;
        menu.PlacementTarget = OrgButton;
        menu.IsOpen = true;
    }

    private void OrgMenuItem_Click(object sender, RoutedEventArgs e)
    {
        var tag = ((MenuItem)sender).Tag.ToString();
        if (tag == "new") NewOrganization_Click(sender, e);
        else if (tag == "edit") EditOrganization_Click(sender, e);
        else if (tag == "delete") DeleteOrganization_Click(sender, e);
    }

    private void OrganizationsListBox_ContextMenuOpening(object sender, ContextMenuEventArgs e) { }

    private void NewOrganization_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OrganizationDialogViewModel();
        var window = new OrganizationDialogWindow { DataContext = dialog };
        if (window.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.OrganizationName))
        {
            _orgRepo.Add(new Organization { Name = dialog.OrganizationName });
            Organizations.Clear();
            foreach (var o in _orgRepo.GetAll()) Organizations.Add(o);
        }
    }

    private void EditOrganization_Click(object sender, RoutedEventArgs e)
    {
        var selected = OrganizationsListBox.SelectedItem as Organization;
        if (selected == null) { MessageBox.Show("Выберите организацию"); return; }
        var dialog = new OrganizationDialogViewModel { OrganizationName = selected.Name };
        var window = new OrganizationDialogWindow { DataContext = dialog };
        if (window.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.OrganizationName))
        {
            selected.Name = dialog.OrganizationName;
            _orgRepo.Update(selected);
            Organizations.Clear();
            foreach (var o in _orgRepo.GetAll()) Organizations.Add(o);
        }
    }

    private void DeleteOrganization_Click(object sender, RoutedEventArgs e)
    {
        var selected = OrganizationsListBox.SelectedItem as Organization;
        if (selected == null) { MessageBox.Show("Выберите организацию"); return; }
        var confirm = new ConfirmDeleteWindow(selected.Name);
        if (confirm.ShowDialog() == true)
        {
            _orgRepo.Delete(selected.Id);
            Organizations.Clear();
            foreach (var o in _orgRepo.GetAll()) Organizations.Add(o);
        }
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        var selected = OrganizationsListBox.SelectedItem as Organization;
        if (selected == null)
        {
            MessageBox.Show("Выберите организацию");
            return;
        }
        var workWindow = new WorkWindow(selected);
        workWindow.Show();
        this.Close(); 
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => this.Close();
}