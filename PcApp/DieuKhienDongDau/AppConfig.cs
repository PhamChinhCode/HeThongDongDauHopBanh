using System.Text.Json;

namespace DieuKhienDongDau;

/// <summary>Cài đặt kết nối, lưu ở appsettings.json cạnh file chạy.</summary>
public sealed class AppConfig
{
    public string Ip { get; set; } = "192.168.0.1";
    public short Rack { get; set; } = 0;
    public short Slot { get; set; } = 1;
    public int DbPc { get; set; } = 10;
    public int DbThongSo { get; set; } = 11;
    public int ChuKyMs { get; set; } = 100;
    public bool TuKetNoi { get; set; } = false;

    private static string DuongDan => Path.Combine(AppContext.BaseDirectory, "appsettings.json");
    private static readonly JsonSerializerOptions Opt = new() { WriteIndented = true };

    public static AppConfig Doc()
    {
        try
        {
            if (File.Exists(DuongDan))
                return JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(DuongDan)) ?? new AppConfig();
        }
        catch { /* file hỏng: dùng mặc định */ }
        return new AppConfig();
    }

    public void Luu() => File.WriteAllText(DuongDan, JsonSerializer.Serialize(this, Opt));
}
