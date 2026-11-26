using BaiTapATM_Grid.DAL;
using BaiTapATM_Grid.DTO;

namespace BaiTapATM_Grid.BUS;

public class AtmService
{
    private readonly AtmRepository _repository = new();
    public List<AtmStation> GetStations() => _repository.GetAll();

    public async Task<string> ReconcileAsync(IProgress<int> progress, CancellationToken token)
    {
        // Mô phỏng tải và đối chiếu lượng lớn giao dịch trong 4–6 giây.
        for (int i = 1; i <= 100; i++)
        {
            token.ThrowIfCancellationRequested();
            await Task.Delay(50, token);
            progress.Report(i);
        }
        return "Đối soát hoàn tất. Không phát hiện giao dịch bất thường.";
    }
}
