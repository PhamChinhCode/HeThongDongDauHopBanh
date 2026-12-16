namespace DieuKhienDongDau.Plc;

/// <summary>
/// Địa chỉ byte trong hai DB không tối ưu của PLC.
/// Phải khớp với bảng ghi trong PLC/DongDauHopBanh.scl.
/// </summary>
public static class PlcMap
{
    // ---- DB_PC (mặc định DB10), 20 byte ----
    public const int PcSize = 20;
    public const int CmdByte = 0;          // các bit lệnh ở byte 0
    public const int BitCmdStart = 0;
    public const int BitCmdStop = 1;
    public const int BitTayBangTai = 2;
    public const int BitTayDapXuong = 3;
    public const int BitTayDapLen = 4;
    public const int BitTayGat = 5;
    public const int BitXoaDem = 6;
    public const int PcSong = 2;           // Int
    public const int PlcSong = 4;          // Int
    public const int TrangThai = 6;        // Int
    public const int Buoc = 8;             // Int
    public const int MaLoi = 10;           // Int
    public const int ViTriTruc = 12;       // Real
    public const int NgoVao = 16;          // Byte
    public const int NgoRa = 17;           // Byte
    public const int CoByte = 18;          // 18.0 KET_NOI_PC, 18.1 DA_VE_GOC, 18.2 HOP_CAO

    // ---- DB_THONG_SO (mặc định DB11), 62 byte ----
    public const int TsSize = 62;
    public const int CheDoByte = 0;        // 0.0 CHE_DO_TD, 0.1 CHON_HOP_CAO
    public const int BitCheDoTd = 0;
    public const int BitChonHopCao = 1;
    public const int DemDat = 50;          // DInt
    public const int DemLoai = 54;         // DInt
}

public enum KieuSo { Real, TimeMs, Int }

/// <summary>Một thông số chỉnh được trong DB_THONG_SO.</summary>
public sealed record ThongSo(string Ten, string MoTa, int Offset, KieuSo Kieu, string DonVi,
                             decimal Min, decimal Max, int SoLe, string GhiChu);

public static class DanhSachThongSo
{
    public static readonly ThongSo[] TatCa =
    {
        new("HANH_TRINH_THAP", "Hành trình dập hộp thấp", 2, KieuSo.Real, "mm", 0, 57.5m, 1, "57 mm = 1210 xung"),
        new("HANH_TRINH_CAO", "Hành trình dập hộp cao", 6, KieuSo.Real, "mm", 0, 57.5m, 1, "27 mm = 573 xung"),
        new("HANH_TRINH_MAX", "Giới hạn dưới khi chạy tay", 10, KieuSo.Real, "mm", 0, 57.5m, 1, "Không vượt 57,5 mm"),
        new("KHOANG_LUI_GOC", "Khoảng lùi sau khi chạm gốc", 14, KieuSo.Real, "mm", 0.5m, 5, 1, "Lấy làm điểm 0"),
        new("V_DAP", "Tốc độ dập", 18, KieuSo.Real, "mm/s", 1, 60, 1, "Chỉnh khi chạy thử"),
        new("V_VE_GOC", "Tốc độ về gốc và chạy tay", 22, KieuSo.Real, "mm/s", 1, 20, 1, "Chỉnh khi chạy thử"),
        new("T_GIU_DAP", "Thời gian giữ con dấu", 26, KieuSo.TimeMs, "ms", 0, 5000, 0, ""),
        new("T_GAT", "Trễ gạt sau khi hộp rời B1", 30, KieuSo.TimeMs, "ms", 0, 20000, 0, "Đặt 100 ms"),
        new("T_GIU_GAT", "Thời gian giữ tay gạt", 34, KieuSo.TimeMs, "ms", 100, 5000, 0, "Cũng là thời gian trả về"),
        new("T_DEN_DAP", "Quá thời gian tới/rời đầu dập", 38, KieuSo.TimeMs, "ms", 1000, 60000, 0, "Báo lỗi 3 hoặc 6"),
        new("T_VE_GOC", "Quá thời gian về gốc", 42, KieuSo.TimeMs, "ms", 1000, 60000, 0, "Báo lỗi 2"),
        new("SERVO_NGHI_US", "Servo ở vị trí nghỉ", 46, KieuSo.Int, "µs", 500, 2500, 0, "Độ rộng xung"),
        new("SERVO_GAT_US", "Servo ở vị trí gạt", 48, KieuSo.Int, "µs", 500, 2500, 0, "Quay khoảng 29°"),
        new("T_TRE_DAP", "Trễ dập sau khi hộp rời B3", 58, KieuSo.TimeMs, "ms", 0, 20000, 0, "Đặt 100 ms"),
    };
}
