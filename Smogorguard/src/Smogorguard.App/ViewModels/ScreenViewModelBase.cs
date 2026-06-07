namespace Smogorguard.App.ViewModels;

public abstract class ScreenViewModelBase : ViewModelBase
{
    protected ScreenViewModelBase(string title, string summary)
    {
        Title = title;
        Summary = summary;
    }

    public string Title { get; }

    public string Summary { get; }
}
