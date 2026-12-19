using System.Diagnostics;
namespace XBoost64;

internal sealed class ScreenRecorderService : IDisposable
{
    private Process? process;
    public bool IsRecording => process is { HasExited: false };
    public Task StartAsync(string ffmpegPath, string outputPath, int fps)
    {
        if (IsRecording) throw new InvalidOperationException("Запись уже выполняется.");
        if (!File.Exists(ffmpegPath)) throw new FileNotFoundException("Не найден ffmpeg.exe.", ffmpegPath);
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        var psi = new ProcessStartInfo(ffmpegPath) { UseShellExecute = false, CreateNoWindow = true };
        foreach (var arg in new[] { "-y", "-f", "gdigrab", "-framerate", Math.Clamp(fps,5,30).ToString(), "-i", "desktop", "-c:v", "libx264", "-preset", "ultrafast", "-crf", "30", outputPath }) psi.ArgumentList.Add(arg);
        process = Process.Start(psi) ?? throw new InvalidOperationException("Не удалось запустить FFmpeg.");
        return Task.CompletedTask;
    }
    public async Task StopAsync()
    {
        if (!IsRecording) return;
        try { process!.Kill(entireProcessTree: true); await process.WaitForExitAsync(); } catch { }
        process?.Dispose(); process = null;
    }
    public void Dispose() { try { if (IsRecording) process!.Kill(true); } catch { } process?.Dispose(); process = null; }
}