namespace Smogorguard.App.ViewModels;

public sealed class NavigationItemViewModel
{
    public NavigationItemViewModel(string title, ViewModelBase viewModel)
    {
        Title = title;
        ViewModel = viewModel;
    }

    public string Title { get; }

    public ViewModelBase ViewModel { get; }
}
