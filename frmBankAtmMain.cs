namespace BaiTapATM_Grid.GUI;

public class frmBankAtmMain : Form
{
    private readonly StatusStrip status = new();
    private readonly ToolStripStatusLabel statusText = new() { Text = "Sẵn sàng | Core Banking: Đã kết nối" };

    public frmBankAtmMain()
    {
        Text = "Hệ thống điều hành mạng lưới cây ATM";
        Width = 1100; Height = 700;
        IsMdiContainer = true;
        var menu = new MenuStrip();

        var system = new ToolStripMenuItem("Hệ thống");
        system.DropDownItems.Add("Đăng xuất", null, (_, _) => MessageBox.Show("Đã đăng xuất."));
        system.DropDownItems.Add("Khóa màn hình", null, (_, _) => MessageBox.Show("Màn hình đã khóa."));
        system.DropDownItems.Add("Thoát", null, (_, _) => Close());

        var atm = new ToolStripMenuItem("Quản lý ATM");
        atm.DropDownItems.Add("Danh sách trạm ATM & tồn quỹ", null, (_, _) => OpenChild<frmAtmStations>());
        atm.DropDownItems.Add("Đối soát giao dịch cuối ngày", null, (_, _) => OpenChild<frmAtmReconciliation>());

        var windows = new ToolStripMenuItem("Cửa sổ");
        windows.DropDownItems.Add("Xếp tầng", null, (_, _) => LayoutMdi(MdiLayout.Cascade));
        windows.DropDownItems.Add("Xếp ngang", null, (_, _) => LayoutMdi(MdiLayout.TileHorizontal));
        windows.DropDownItems.Add("Xếp dọc", null, (_, _) => LayoutMdi(MdiLayout.TileVertical));
        windows.DropDownItems.Add("Đóng tất cả", null, (_, _) => { foreach (Form f in MdiChildren) f.Close(); });

        var grid = new ToolStripMenuItem("Giám sát lưới điện");
        grid.Click += (_, _) => OpenChild<frmPowerGridMonitor>();

        menu.Items.AddRange(new ToolStripItem[] { system, atm, windows, grid });
        MainMenuStrip = menu;
        Controls.Add(menu);

        status.Items.Add(statusText);
        Controls.Add(status);
        status.Dock = DockStyle.Bottom;
    }

    private void OpenChild<T>() where T : Form, new()
    {
        foreach (Form child in MdiChildren)
        {
            if (child is T) { child.Activate(); return; }
        }
        var form = new T { MdiParent = this };
        form.Show();
    }
}
