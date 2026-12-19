namespace XBoost64;

internal sealed class RecorderForm : Form
{
    private readonly ScreenRecorderService recorder = new();
    private readonly TextBox ffmpeg = new() { Width = 330, ReadOnly = true, Text = "Выберите ffmpeg.exe" };
    private readonly TextBox folder = new() { Width = 330, ReadOnly = true, Text = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos) };
    private readonly NumericUpDown fps = new() { Minimum = 5, Maximum = 30, Value = 15, Width = 70 };
    private readonly Label state = new() { AutoSize = true, ForeColor = Color.LightSkyBlue, Text = "Запись не выполняется." };
    private readonly Button start = new() { Text = "Начать запись" };
    private readonly Button stop = new() { Text = "Остановить", Enabled = false };
    public RecorderForm()
    {
        Text = "XBOOST 64 — запись экрана"; Size = new Size(560,270); StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(17,20,31); ForeColor = Color.White;
        var p = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), FlowDirection = FlowDirection.TopDown, WrapContents = false };
        Controls.Add(p);
        p.Controls.Add(new Label { Text = "FFmpeg — выберите ffmpeg.exe:", AutoSize = true });
        var r1 = new FlowLayoutPanel { AutoSize = true }; var b1 = new Button { Text = "Обзор" }; b1.Click += (_,_) => { using var d = new OpenFileDialog { Filter = "ffmpeg.exe|ffmpeg.exe|EXE|*.exe" }; if (d.ShowDialog(this)==DialogResult.OK) ffmpeg.Text=d.FileName; }; r1.Controls.Add(ffmpeg); r1.Controls.Add(b1); p.Controls.Add(r1);
        p.Controls.Add(new Label { Text = "Папка сохранения:", AutoSize = true });
        var r2 = new FlowLayoutPanel { AutoSize = true }; var b2 = new Button { Text = "Обзор" }; b2.Click += (_,_) => { using var d = new FolderBrowserDialog(); if (d.ShowDialog(this)==DialogResult.OK) folder.Text=d.SelectedPath; }; r2.Controls.Add(folder); r2.Controls.Add(b2); p.Controls.Add(r2);
        var r3 = new FlowLayoutPanel { AutoSize = true }; r3.Controls.Add(new Label { Text = "FPS:", AutoSize = true }); r3.Controls.Add(fps); p.Controls.Add(r3);
        var r4 = new FlowLayoutPanel { AutoSize = true }; r4.Controls.Add(start); r4.Controls.Add(stop); p.Controls.Add(r4); p.Controls.Add(state);
        start.Click += async (_,_) => await StartRecording(); stop.Click += async (_,_) => await StopRecording();
        FormClosing += async (_,_) => await recorder.StopAsync();
    }
    private async Task StartRecording()
    {
        try
        {
            if (!File.Exists(ffmpeg.Text)) { MessageBox.Show("Укажите ffmpeg.exe. Он не входит в приложение."); return; }
            var output = Path.Combine(folder.Text,$"XBOOST-recording-{DateTime.Now:yyyyMMdd-HHmmss}.mp4");
            await recorder.StartAsync(ffmpeg.Text,output,(int)fps.Value);
            state.Text = "Запись запущена. Не сворачивайте предупреждение Windows о захвате экрана, если оно появится.";
            start.Enabled=false; stop.Enabled=true;
        }
        catch(Exception ex) { MessageBox.Show(ex.Message,"Ошибка записи"); }
    }
    private async Task StopRecording()
    {
        await recorder.StopAsync(); state.Text="Запись остановлена."; start.Enabled=true; stop.Enabled=false;
    }
}