namespace StudentPerformanceXml.Services;

public sealed class NavigationService : INavigationService
{
    public Task GoToAsync(string route) => Shell.Current.GoToAsync(route);
}
