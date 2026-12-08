namespace StudentPerformanceXml.Services;

public interface IDialogService
{
    Task ShowAsync(string title, string message);
    Task<bool> ConfirmAsync(string title, string message);
}