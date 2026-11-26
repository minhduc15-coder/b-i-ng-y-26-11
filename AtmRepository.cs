using BaiTapATM_Grid.DTO;

namespace BaiTapATM_Grid.DAL;

public class AtmRepository
{
    private readonly List<AtmStation> _stations = new()
    {
        new() { MaTram = "ATM01", DiaChi = "Hà Đông", SoDu = 500000000, TrangThai = "Hoạt động" },
        new() { MaTram = "ATM02", DiaChi = "Cầu Giấy", SoDu = 320000000, TrangThai = "Hoạt động" },
        new() { MaTram = "ATM03", DiaChi = "Thanh Xuân", SoDu = 80000000, TrangThai = "Bảo trì" }
    };

    public List<AtmStation> GetAll() => _stations;
}
