using System.Buffers.Binary;

namespace DieuKhienDongDau.Plc;

/// <summary>Một lần đọc DB_PC và DB_THONG_SO.</summary>
public sealed class PlcSnapshot
{
    public byte[] Pc { get; }
    public byte[] Ts { get; }
    public DateTime ThoiGian { get; } = DateTime.Now;

    public PlcSnapshot(byte[] pc, byte[] ts)
    {
        Pc = pc;
        Ts = ts;
    }

    // ---- DB_PC ----
    public bool TayBangTai => Bit(Pc, PlcMap.CmdByte, PlcMap.BitTayBangTai);
    public bool TayGat => Bit(Pc, PlcMap.CmdByte, PlcMap.BitTayGat);
    public short PlcSong => I16(Pc, PlcMap.PlcSong);
    public int TrangThai => I16(Pc, PlcMap.TrangThai);
    public int Buoc => I16(Pc, PlcMap.Buoc);
    public int MaLoi => I16(Pc, PlcMap.MaLoi);
    public float ViTriTruc => F32(Pc, PlcMap.ViTriTruc);
    public byte NgoVao => Pc[PlcMap.NgoVao];
    public byte NgoRa => Pc[PlcMap.NgoRa];
    public bool KetNoiPc => Bit(Pc, PlcMap.CoByte, 0);
    public bool DaVeGoc => Bit(Pc, PlcMap.CoByte, 1);
    public bool HopCao => Bit(Pc, PlcMap.CoByte, 2);

    public bool Vao(int bit) => ((NgoVao >> bit) & 1) == 1;
    public bool Ra(int bit) => ((NgoRa >> bit) & 1) == 1;

    // ---- DB_THONG_SO ----
    public bool CheDoTuDong => Bit(Ts, PlcMap.CheDoByte, PlcMap.BitCheDoTd);
    public bool ChonHopCao => Bit(Ts, PlcMap.CheDoByte, PlcMap.BitChonHopCao);
    public int DemDat => I32(Ts, PlcMap.DemDat);
    public int DemLoai => I32(Ts, PlcMap.DemLoai);

    public decimal DocThongSo(ThongSo t) => t.Kieu switch
    {
        KieuSo.Real => Math.Round((decimal)F32(Ts, t.Offset), t.SoLe),
        KieuSo.TimeMs => I32(Ts, t.Offset),
        _ => I16(Ts, t.Offset),
    };

    // S7 lưu số theo kiểu big-endian
    public static bool Bit(byte[] b, int i, int bit) => ((b[i] >> bit) & 1) == 1;
    public static short I16(byte[] b, int i) => BinaryPrimitives.ReadInt16BigEndian(b.AsSpan(i));
    public static int I32(byte[] b, int i) => BinaryPrimitives.ReadInt32BigEndian(b.AsSpan(i));
    public static float F32(byte[] b, int i) => BinaryPrimitives.ReadSingleBigEndian(b.AsSpan(i));

    public static byte[] MaHoa(ThongSo t, decimal v)
    {
        var b = new byte[t.Kieu == KieuSo.Int ? 2 : 4];
        switch (t.Kieu)
        {
            case KieuSo.Real: BinaryPrimitives.WriteSingleBigEndian(b, (float)v); break;
            case KieuSo.TimeMs: BinaryPrimitives.WriteInt32BigEndian(b, (int)v); break;
            default: BinaryPrimitives.WriteInt16BigEndian(b, (short)v); break;
        }
        return b;
    }
}
