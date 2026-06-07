using System.Collections.ObjectModel;

namespace Smogorguard.App.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private NavigationItemViewModel _selectedNavigationItem;

    public MainWindowViewModel()
    {
        NavigationItems = new ObservableCollection<NavigationItemViewModel>
        {
            new("Dashboard", new DashboardViewModel()),
            new("Setup Wizard", new SetupWizardViewModel()),
            new("Sessions", new SessionsViewModel()),
            new("Server", new ServerViewModel()),
            new("Client", new ClientViewModel()),
            new("Pro Mode", new ProModeViewModel()),
            new("Logs", new LogsViewModel()),
            new("Settings", new SettingsViewModel())
        };

        _selectedNavigationItem = NavigationItems[0];
    }

    public ObservableCollection<NavigationItemViewModel> NavigationItems { get; }

    public NavigationItemViewModel SelectedNavigationItem
    {
        get => _selectedNavigationItem;
        set => SetProperty(ref _selectedNavigationItem, value);
    }
}
