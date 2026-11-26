using BaiTapATM_Grid.BUS;

namespace BaiTapATM_Grid.GUI;

public class frmAtmReconciliation : Form
{
    private readonly Button run = new() { Text = "Chạy Đối Soát Tự Động", Width = 190 };
    private readonly Button stop = new() { Text = "Dừng Đối Soát", Width = 140, Enabled = false };
    private readonly ProgressBar progress = new() { Dock = DockStyle.Top, Height = 24 };
    private readonly Label result = new() { Dock = DockStyle.Fill, Text = "Sẵn sàng đối soát.", TextAlign = ContentAlignment.MiddleCenter };
    private CancellationTokenSource? cts;

    public frmAtmReconciliation()
    {
        Text = "Đối soát giao dịch ATM";
        Width = 600; Height = 250;
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48 };
        buttons.Controls.AddRange(new Control[] { run, stop });
        Controls.Add(result); Controls.Add(progress); Controls.Add(buttons);
        run.Click += async (_, _) => await RunReconciliation();
        stop.Click += (_, _) => cts?.Cancel();
        FormClosing += (_, _) => cts?.Cancel();
    }

    private async Task RunReconciliation()
    {
        cts = new CancellationTokenSource();
        run.Enabled = false; stop.Enabled = true; progress.Value = 0;
        var reporter = new Progress<int>(value => progress.Value = value);
        try
        {
            result.Text = await new AtmService().ReconcileAsync(reporter, cts.Token);
        }
        catch (OperationCanceledException) { result.Text = "Đã dừng đối soát."; }
        finally { run.Enabled = true; stop.Enabled = false; cts.Dispose(); cts = null; }
    }
}
