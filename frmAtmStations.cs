using BaiTapATM_Grid.BUS;

namespace BaiTapATM_Grid.GUI;

public class frmAtmStations : Form
{
    public frmAtmStations()
    {
        Text = "Danh sách trạm ATM";
        Width = 750; Height = 400;
        var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, DataSource = new AtmService().GetStations() };
        var button = new Button { Text = "Nạp danh sách từ tệp", Dock = DockStyle.Bottom, Height = 38 };
        button.Click += (_, _) =>
        {
            using var dialog = new OpenFileDialog { Filter = "Tệp dữ liệu|*.csv;*.txt|Tất cả tệp|*.*" };
            if (dialog.ShowDialog() == DialogResult.OK)
                MessageBox.Show("Đã chọn: " + dialog.FileName);
        };
        Controls.Add(grid);
        Controls.Add(button);
    }
}
