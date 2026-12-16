namespace DieuKhienDongDau.Ui;

public static class Theme
{
    public static readonly Color Nen = Color.FromArgb(240, 243, 247);
    public static readonly Color The = Color.White;
    public static readonly Color VienThe = Color.FromArgb(222, 227, 234);
    public static readonly Color Header = Color.FromArgb(22, 33, 56);
    public static readonly Color HeaderPhu = Color.FromArgb(150, 165, 190);
    public static readonly Color Chu = Color.FromArgb(30, 41, 59);
    public static readonly Color ChuPhu = Color.FromArgb(100, 116, 139);
    public static readonly Color Xanh = Color.FromArgb(37, 99, 235);
    public static readonly Color XanhNhat = Color.FromArgb(219, 234, 254);
    public static readonly Color Luc = Color.FromArgb(22, 163, 74);
    public static readonly Color LucNhat = Color.FromArgb(220, 252, 231);
    public static readonly Color Do = Color.FromArgb(220, 38, 38);
    public static readonly Color DoNhat = Color.FromArgb(254, 226, 226);
    public static readonly Color Vang = Color.FromArgb(217, 119, 6);
    public static readonly Color VangNhat = Color.FromArgb(254, 243, 199);
    public static readonly Color Xam = Color.FromArgb(148, 163, 184);
    public static readonly Color XamNhat = Color.FromArgb(241, 245, 249);

    public const string Font = "Segoe UI";
    public static Font F(float size, FontStyle s = FontStyle.Regular) => new(Font, size, s);
}

/// <summary>Tên trạng thái, mã lỗi và tên tín hiệu: dùng chung với chương trình SCL.</summary>
public static class Texts
{
    public static readonly (int Ma, string Ten)[] TrangThai =
    {
        (0, "Dừng"), (10, "Cấp động lực"), (20, "Về gốc"), (30, "Chờ hộp"), (40, "Phân loại"),
        (50, "Đưa đến dập"), (60, "Dập logo"), (70, "Đưa đến gạt"), (80, "Gạt hộp"),
        (90, "Lỗi"), (100, "Bằng tay"),
    };

    public static string TenTrangThai(int ma) =>
        TrangThai.FirstOrDefault(t => t.Ma == ma).Ten ?? $"Không rõ ({ma})";

    public static string MoTaLoi(int ma) => ma switch
    {
        0 => "Không có lỗi",
        1 => "Mất điện động lực: KA2 không hút hoặc I0.7 không lên",
        2 => "Về gốc quá thời gian: kiểm tra động cơ bước và công tắc SQ1",
        3 => "Hộp không tới đầu dập: kiểm tra băng tải và cảm biến B3",
        4 => "Lỗi trục dập: trục báo lỗi hoặc không tới vị trí",
        5 => "Công tắc gốc SQ1 không nhả: kẹt hoặc đứt dây",
        6 => "Hộp không rời đầu dập: kiểm tra băng tải và B3",
        9 => "Đã nhấn dừng khẩn",
        _ => $"Mã lỗi {ma}",
    };

    public static readonly (string Dia, string Ten, string MoTa)[] NgoVao =
    {
        ("I0.0", "START", "Nút S1 xanh"),
        ("I0.1", "STOP", "Nút S2 đỏ (NO, nhấn = 1)"),
        ("I0.2", "EMG", "Nút dừng khẩn S3 (NO, nhấn = 1)"),
        ("I0.3", "CB_THAP", "Cảm biến B1 - có hộp"),
        ("I0.4", "CB_CAO", "Cảm biến B2 - hộp cao"),
        ("I0.5", "CB_DAP", "Cảm biến B3 - dưới đầu dập"),
        ("I0.6", "GOC_DAP", "Công tắc gốc SQ1 (NO, chạm = 1)"),
        ("I0.7", "DL_OK", "Động lực có điện"),
    };

    public static readonly (string Dia, string Ten, string MoTa)[] NgoRa =
    {
        ("Q0.0", "DAP_PUL", "Xung động cơ bước (PTO1)"),
        ("Q0.1", "DAP_DIR", "Chiều động cơ bước"),
        ("Q0.2", "SERVO_PWM", "PWM servo tay gạt"),
        ("Q0.3", "DAP_ENA", "Nhả động cơ bước (1 = nhả)"),
        ("Q0.4", "BANG_TAI", "Relay KA1 - băng tải"),
        ("Q0.5", "DONG_LUC", "Relay KA2 - động lực"),
    };
}
