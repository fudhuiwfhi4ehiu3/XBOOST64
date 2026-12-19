using System.Text.Json;

namespace XBoost64;

internal sealed class AppSettings
{
    public string DisplayMode { get; set; } = "32-bit";
    public Dictionary<string, string> GamePaths { get; set; } = new();
    public string VideoFolder { get; set; } =
        Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "XBOOST64", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new();
        }
        catch { }
        return new();
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this,
            new JsonSerializerOptions { WriteIndented = true }));
    }
}
