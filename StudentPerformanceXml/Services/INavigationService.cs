namespace StudentPerformanceXml.Services;

public interface INavigationService
{
    Task GoToAsync(string route);
}