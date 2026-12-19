using System.Diagnostics;
namespace XBoost64;

internal sealed class MainForm : Form
{
    private readonly AppSettings settings = AppSettings.Load();
    private readonly SystemInfo system = SystemInfo.Read();
    private readonly Label status = new() { AutoSize = true, ForeColor = Color.LightSkyBlue };
    public MainForm()
    {
        Text = "XBOOST 64";
        Size = new Size(900, 620);
        MinimumSize = new Size(760, 520);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(12, 15, 25);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        var root = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
        Controls.Add(root);
        root.Controls.Add(new Label { Text = "XBOOST 64", Font = new Font("Segoe UI", 28, FontStyle.Bold), ForeColor = Color.DeepSkyBlue, AutoSize = true });
        root.Controls.Add(new Label { Text = "Игровой центр • производительность • запись экрана", AutoSize = true });
        root.Controls.Add(new Label { Text = $"Windows: {system.WindowsArchitecture}   |   Процесс: {system.ProcessArchitecture}   |   CPU: {system.CpuArchitecture}", AutoSize = true });
        root.Controls.Add(new Label { Text = system.SupportExplanation, AutoSize = true });
        var mode = new FlowLayoutPanel { AutoSize = true };
        mode.Controls.Add(new Label { Text = "Режим интерфейса:", AutoSize = true, Padding = new Padding(0,8,0,0) });
        var m32 = new Button { Text = "32-BIT", AutoSize = true };
        var m64 = new Button { Text = "64-BIT", AutoSize = true };
        m32.Click += (_,_) => SaveMode("32-bit");
        m64.Click += (_,_) => SaveMode("64-bit");
        mode.Controls.Add(m32); mode.Controls.Add(m64); root.Controls.Add(mode);
        var fps = new Button { Text = "FPS BOOST", Width = 220, Height = 42 };
        fps.Click += (_,_) => { using var f = new FpsBoostForm(); f.ShowDialog(this); };
        var video = new Button { Text = "ЗАПИСЬ ЭКРАНА", Width = 220, Height = 42 };
        video.Click += (_,_) => { using var f = new RecorderForm(); f.ShowDialog(this); };
        root.Controls.Add(fps); root.Controls.Add(video);
        root.Controls.Add(new Label { Text = "Выбор и запуск игры", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true });
        foreach (var game in new[] { "Minecraft Java", "Counter-Strike", "GTA San Andreas", "Need for Speed" })
        {
            var row = new FlowLayoutPanel { AutoSize = true };
            row.Controls.Add(new Label { Text = game, Width = 220, AutoSize = false, Padding = new Padding(0,8,0,0) });
            var choose = new Button { Text = "Выбрать EXE" };
            var launch = new Button { Text = "Запустить" };
            choose.Click += (_,_) => Choose(game);
            launch.Click += (_,_) => Launch(game);
            row.Controls.Add(choose); row.Controls.Add(launch); root.Controls.Add(row);
        }
        root.Controls.Add(status);
    }
    private void SaveMode(string mode) { settings.DisplayMode = mode; settings.Save(); status.Text = $"Режим интерфейса сохранён: {mode}. Архитектура Windows не меняется."; }
    private void Choose(string game)
    {
        using var d = new OpenFileDialog { Filter = "Программы (*.exe)|*.exe", Title = $"Выбрать {game}" };
        if (d.ShowDialog(this) == DialogResult.OK) { settings.GamePaths[game] = d.FileName; settings.Save(); status.Text = $"Путь сохранён: {game}"; }
    }
    private void Launch(string game)
    {
        if (!settings.GamePaths.TryGetValue(game, out var path) || !File.Exists(path)) { MessageBox.Show("Сначала выберите EXE-файл игры."); return; }
        if (!PeInspector.CanLaunch(path, system)) { MessageBox.Show(PeInspector.Compatibility(path, system), "Несовместимая архитектура"); return; }
        try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(path)! }); status.Text = "Команда запуска отправлена Windows."; }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
}