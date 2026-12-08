namespace StudentPerformanceXml.Services;

public sealed class DialogService : IDialogService
{
    public Task ShowAsync(string title, string message) =>
        Shell.Current.DisplayAlert(title, message, "OK");

    public Task<bool> ConfirmAsync(string title, string message) =>
        Shell.Current.DisplayAlert(title, message, "Так", "Ні");
}