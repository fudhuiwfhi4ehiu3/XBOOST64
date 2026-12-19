using System.Diagnostics;
namespace XBoost64;

internal sealed class FpsBoostForm : Form
{
    private readonly ComboBox list = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 360 };
    private readonly Label status = new() { AutoSize = true, ForeColor = Color.LightSkyBlue };
    private readonly Dictionary<int, ProcessPriorityClass> old = new();
    public FpsBoostForm()
    {
        Text = "XBOOST 64 — FPS BOOST"; Size = new Size(520, 230); StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(17,20,31); ForeColor = Color.White;
        var p = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), FlowDirection = FlowDirection.TopDown, WrapContents = false };
        Controls.Add(p);
        p.Controls.Add(new Label { Text = "Выберите уже запущенную игру:", AutoSize = true });
        p.Controls.Add(list);
        var row = new FlowLayoutPanel { AutoSize = true };
        var refresh = new Button { Text = "Обновить" };
        var apply = new Button { Text = "Применить FPS BOOST" };
        var restore = new Button { Text = "Вернуть приоритет" };
        row.Controls.Add(refresh); row.Controls.Add(apply); row.Controls.Add(restore); p.Controls.Add(row); p.Controls.Add(status);
        refresh.Click += (_,_) => RefreshList();
        apply.Click += (_,_) => Apply();
        restore.Click += (_,_) => Restore();
        FormClosing += (_,_) => RestoreAll();
        RefreshList();
    }
    private void RefreshList()
    {
        list.Items.Clear();
        foreach (var p in Process.GetProcesses().OrderBy(x => x.ProcessName))
        {
            try { if (new[] {"minecraft","javaw","cs","gta","speed","nfs"}.Any(t => p.ProcessName.Contains(t,StringComparison.OrdinalIgnoreCase))) list.Items.Add(new Choice(p.Id,p.ProcessName)); }
            catch { } finally { p.Dispose(); }
        }
        if (list.Items.Count > 0) list.SelectedIndex = 0;
        status.Text = list.Items.Count == 0 ? "Игры не найдены. Сначала запустите игру." : $"Найдено процессов: {list.Items.Count}";
    }
    private void Apply()
    {
        if (list.SelectedItem is not Choice c) return;
        try { using var p = Process.GetProcessById(c.Id); if (!old.ContainsKey(c.Id)) old[c.Id] = p.PriorityClass; p.PriorityClass = ProcessPriorityClass.AboveNormal; status.Text = "Приоритет установлен на AboveNormal. Прирост FPS не гарантирован."; }
        catch (Exception e) { MessageBox.Show(e.Message); }
    }
    private void Restore()
    {
        if (list.SelectedItem is Choice c) RestoreOne(c.Id);
    }
    private void RestoreOne(int id)
    {
        if (!old.Remove(id,out var v)) return;
        try { using var p = Process.GetProcessById(id); p.PriorityClass = v; } catch { }
        status.Text = "Исходный приоритет восстановлен (если процесс ещё работает).";
    }
    private void RestoreAll() { foreach (var id in old.Keys.ToArray()) RestoreOne(id); }
    private sealed record Choice(int Id,string Name) { public override string ToString() => $"{Name} (PID {Id})"; }
}