namespace BaiTapATM_Grid.GUI;

public class frmPowerGridMonitor : Form
{
    private readonly Label voltage = new() { AutoSize = true, Text = "Điện áp: -- kV" };
    private readonly Label load = new() { AutoSize = true, Text = "Mức tải: -- %" };
    private readonly Label last = new() { AutoSize = true, Text = "Chưa nhận dữ liệu" };
    private readonly ComboBox station = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly DataGridView logs = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly BindingSource source = new();
    private readonly CancellationTokenSource cts = new();
    private readonly List<LogRow> rows = new();

    public frmPowerGridMonitor()
    {
        Text = "Trung tâm giám sát lưới điện";
        Width = 850; Height = 500;
        station.Items.AddRange(new object[] { "Trạm 110kV Hà Đông", "Trạm 220kV Chèm" });
        station.SelectedIndex = 0;
        var start = new Button { Text = "Bắt đầu Giám sát SCADA" };
        var stop = new Button { Text = "Ngắt Kết nối" };
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 85 };
        top.Controls.AddRange(new Control[] { station, start, stop, voltage, load, last });
        Controls.Add(logs); Controls.Add(top);
        logs.DataSource = source;
        start.Click += (_, _) => { start.Enabled = false; _ = MonitorLoop(cts.Token); };
        stop.Click += (_, _) => cts.Cancel();
        FormClosing += (_, _) => cts.Cancel();
    }

    private async Task MonitorLoop(CancellationToken token)
    {
        var random = new Random();
        try
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(2000, token);
                double v = 108 + random.NextDouble() * 7;
                int percent = random.Next(50, 99);
                // Chuyển về UI thread trước khi cập nhật các Control.
                if (IsDisposed) return;
                if (InvokeRequired)
                    Invoke(new Action(() => UpdateDashboard(v, percent)));
                else
                    UpdateDashboard(v, percent);
            }
        }
        catch (OperationCanceledException) { }
    }

    private void UpdateDashboard(double v, int percent)
    {
        voltage.Text = $"Điện áp: {v:F1} kV";
        load.Text = $"Mức tải: {percent}%";
        load.ForeColor = percent > 85 ? Color.Red : Color.Green;
        last.Text = "Nhận lúc: " + DateTime.Now.ToString("HH:mm:ss");
        rows.Insert(0, new LogRow(DateTime.Now.ToString("HH:mm:ss"), station.Text, $"{v:F1} kV", $"{percent}%"));
        if (rows.Count > 100) rows.RemoveAt(rows.Count - 1);
        source.DataSource = null;
        source.DataSource = rows.ToList();
    }

    private record LogRow(string ThoiGian, string Tram, string DienAp, string MucTai);
}
