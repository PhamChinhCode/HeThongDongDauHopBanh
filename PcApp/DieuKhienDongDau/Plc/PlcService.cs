using System.Collections.Concurrent;
using S7.Net;

namespace DieuKhienDongDau.Plc;

/// <summary>
/// Kết nối S7-1200 bằng S7.Net trên một luồng nền duy nhất:
/// mỗi vòng gửi các lệnh đang chờ, tăng tín hiệu sống, đọc DB_PC và DB_THONG_SO.
/// Mất kết nối thì tự kết nối lại sau 2 giây.
/// </summary>
public sealed class PlcService : IAsyncDisposable
{
    private readonly ConcurrentQueue<Func<S7.Net.Plc, CancellationToken, Task>> _lenh = new();
    private CancellationTokenSource? _cts;
    private Task? _vong;
    private short _pcSong;
    private bool _daBao;

    public AppConfig Config { get; private set; } = new();
    public bool DaKetNoi { get; private set; }
    public bool DangChay => _vong is { IsCompleted: false };
    public double ThoiGianVongMs { get; private set; }

    /// <summary>Gọi trên luồng nền; giao diện phải tự chuyển về luồng UI.</summary>
    public event Action<PlcSnapshot>? CoDuLieu;
    public event Action<bool, string>? DoiKetNoi;

    public void BatDau(AppConfig cfg)
    {
        if (DangChay) return;
        Config = cfg;
        _cts = new CancellationTokenSource();
        _vong = Task.Run(() => VongLapAsync(_cts.Token));
    }

    public async Task DungAsync()
    {
        if (_cts == null) return;
        _cts.Cancel();
        try { if (_vong != null) await _vong; } catch (OperationCanceledException) { }
        _cts.Dispose();
        _cts = null;
        while (_lenh.TryDequeue(out _)) { }
    }

    public async ValueTask DisposeAsync() => await DungAsync();

    // ---- Lệnh gửi xuống PLC (xếp hàng, gửi ở vòng kế tiếp) ----

    public void GhiBitPc(int bit, bool giaTri) =>
        _lenh.Enqueue((p, ct) => p.WriteBitAsync(DataType.DataBlock, Config.DbPc, PlcMap.CmdByte, bit, giaTri, ct));

    public void GhiBitThongSo(int bit, bool giaTri) =>
        _lenh.Enqueue((p, ct) => p.WriteBitAsync(DataType.DataBlock, Config.DbThongSo, PlcMap.CheDoByte, bit, giaTri, ct));

    public void GhiThongSo(ThongSo t, decimal giaTri)
    {
        var b = PlcSnapshot.MaHoa(t, giaTri);
        _lenh.Enqueue((p, ct) => p.WriteBytesAsync(DataType.DataBlock, Config.DbThongSo, t.Offset, b, ct));
    }

    // ---- Vòng lặp nền ----

    private async Task VongLapAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var plc = new S7.Net.Plc(CpuType.S71200, Config.Ip, Config.Rack, Config.Slot)
            {
                ReadTimeout = 1000,
                WriteTimeout = 1000,
            };
            try
            {
                await plc.OpenAsync(ct);
                DatKetNoi(true, $"Đã kết nối PLC {Config.Ip}");
                var dongHo = System.Diagnostics.Stopwatch.StartNew();
                while (!ct.IsCancellationRequested)
                {
                    dongHo.Restart();
                    while (_lenh.TryDequeue(out var lenh))
                        await lenh(plc, ct);

                    _pcSong = (short)(_pcSong >= 30000 ? 1 : _pcSong + 1);
                    var song = new byte[2];
                    System.Buffers.Binary.BinaryPrimitives.WriteInt16BigEndian(song, _pcSong);
                    await plc.WriteBytesAsync(DataType.DataBlock, Config.DbPc, PlcMap.PcSong, song, ct);

                    var pc = await plc.ReadBytesAsync(DataType.DataBlock, Config.DbPc, 0, PlcMap.PcSize, ct);
                    var ts = await plc.ReadBytesAsync(DataType.DataBlock, Config.DbThongSo, 0, PlcMap.TsSize, ct);
                    ThoiGianVongMs = dongHo.Elapsed.TotalMilliseconds;
                    CoDuLieu?.Invoke(new PlcSnapshot(pc, ts));

                    await Task.Delay(Config.ChuKyMs, ct);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                DatKetNoi(false, $"Mất kết nối: {ex.Message}");
                try { await Task.Delay(2000, ct); } catch (OperationCanceledException) { break; }
            }
            finally
            {
                try { plc.Close(); } catch { /* bỏ qua */ }
            }
        }
        DaKetNoi = false;
        _daBao = false;
        DoiKetNoi?.Invoke(false, "Đã ngắt kết nối");
    }

    private void DatKetNoi(bool ok, string thongBao)
    {
        if (_daBao && DaKetNoi == ok) return;   // chỉ báo khi đổi trạng thái
        _daBao = true;
        DaKetNoi = ok;
        DoiKetNoi?.Invoke(ok, thongBao);
    }
}
