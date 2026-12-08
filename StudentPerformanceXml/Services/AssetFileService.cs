namespace StudentPerformanceXml.Services;

public static class AssetFileService
{
    public static async Task<string> CopyToAppDataAsync(string fileName)
    {
        var target = Path.Combine(FileSystem.AppDataDirectory, fileName);
        await using var source = await FileSystem.OpenAppPackageFileAsync(fileName);
        await using var destination = File.Create(target);
        await source.CopyToAsync(destination);
        return target;
    }
}