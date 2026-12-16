using System.Text;

namespace DieuKhienDongDau;

/// <summary>Nhật ký sự kiện: hiện trên giao diện và ghi file CSV theo ngày.</summary>
public sealed class NhatKy
{
    public string ThuMuc { get; } = Path.Combine(AppContext.BaseDirectory, "NhatKy");
    public event Action<DateTime, string, string>? CoDong;
    private readonly object _khoa = new();

    public void Ghi(string loai, string noiDung)
    {
        var tg = DateTime.Now;
        try
        {
            lock (_khoa)
            {
                Directory.CreateDirectory(ThuMuc);
                var f = Path.Combine(ThuMuc, $"{tg:yyyy-MM-dd}.csv");
                bool moi = !File.Exists(f);
                using var w = new StreamWriter(f, true, new UTF8Encoding(true));
                if (moi) w.WriteLine("Thời gian;Loại;Nội dung");
                w.WriteLine($"{tg:yyyy-MM-dd HH:mm:ss};{loai};{noiDung.Replace(';', ',')}");
            }
        }
        catch { /* không ghi được file thì vẫn hiện trên giao diện */ }
        CoDong?.Invoke(tg, loai, noiDung);
    }
}
