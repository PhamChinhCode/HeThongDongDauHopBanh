using System.Drawing.Drawing2D;
using DieuKhienDongDau.Plc;

namespace DieuKhienDongDau.Ui;

/// <summary>
/// Hình nhìn ngang của dây chuyền, vẽ theo tỉ lệ mm của băng tải 600 mm.
/// Đèn cảm biến, băng tải, đầu dập và tay gạt lấy theo dữ liệu đọc từ PLC.
/// Vị trí hộp chỉ là ước đoán theo trạng thái máy (PLC không đo vị trí hộp).
/// </summary>
public class ProcessView : Control
{
    private PlcSnapshot? _s;
    private float _bangChay;   // độ lệch vạch băng tải khi chạy
    private readonly System.Windows.Forms.Timer _hoatHinh = new() { Interval = 40 };

    // Bút vẽ dùng lại, không tạo mới mỗi lần vẽ
    private static readonly SolidBrush BVang = new(Theme.Vang), BXanh = new(Theme.Xanh),
                                       BLuc = new(Theme.Luc), BChu = new(Theme.Chu);

    // Vị trí dọc băng (mm, tính từ đầu băng)
    private const float DaiBang = 600, XCamBien = 130, XGat = 250, XDap = 400, XDanHuong = 520;

    public ProcessView()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        _hoatHinh.Tick += (_, _) => { _bangChay = (_bangChay + 2.5f) % 24; Invalidate(); };
    }

    public void CapNhat(PlcSnapshot? s)
    {
        _s = s;
        bool chay = s != null && s.Ra(4);
        if (chay != _hoatHinh.Enabled) _hoatHinh.Enabled = chay;
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _hoatHinh.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.The);
        Ve.Muot(g);
        var s = _s;

        float x0 = 30, x1 = Width - 150;
        float yBang = Height * 0.70f;                 // mặt băng
        float kx = (x1 - x0) / DaiBang;               // px / mm theo chiều dài
        float k = Math.Min(kx, (yBang - 12) / 175f);  // px / mm theo chiều cao (cụm dập cao ~175 mm)
        float X(float mm) => x0 + mm * kx;

        using var fNho = Theme.F(8.5f);
        using var fDam = Theme.F(8.5f, FontStyle.Bold);
        using var bChu = new SolidBrush(Theme.ChuPhu);

        // ---- Băng tải ----
        float day = 14;
        var rBang = new RectangleF(x0, yBang, x1 - x0, day);
        using (var b = new SolidBrush(Color.FromArgb(51, 65, 85))) g.FillRectangle(b, rBang);
        using (var p = new Pen(Color.FromArgb(100, 116, 139), 2))
        {
            p.DashPattern = new[] { 4f, 8f };
            p.DashOffset = -_bangChay / 2;
            g.DrawLine(p, x0 + 6, yBang + day / 2, x1 - 6, yBang + day / 2);
        }
        foreach (var xr in new[] { x0, x1 })
        {
            using var b = new SolidBrush(Color.FromArgb(71, 85, 105));
            g.FillEllipse(b, xr - day / 2 - 2, yBang - 2, day + 4, day + 4);
        }
        // Chân đỡ
        using (var p = new Pen(Theme.VienThe, 4))
            foreach (var mm in new[] { 40f, 300f, 560f })
                g.DrawLine(p, X(mm), yBang + day, X(mm), Height - 26);
        // Mũi tên chiều chạy
        using (var p = new Pen(s?.Ra(4) == true ? Theme.Luc : Theme.Xam, 2) { EndCap = LineCap.ArrowAnchor })
            g.DrawLine(p, X(250), yBang + day + 14, X(330), yBang + day + 14);
        g.DrawString(s?.Ra(4) == true ? "Băng tải đang chạy" : "Băng tải dừng", fNho, bChu, X(340), yBang + day + 6);

        // ---- Hộp (vị trí ước đoán) ----
        VeHop(g, s, X, yBang, k, kx);

        // ---- Cảm biến B1, B2 ----
        float xCb = X(XCamBien);
        VeCamBien(g, xCb, yBang - 18 * k, s?.Vao(3) == true, "B1", fDam);
        VeCamBien(g, xCb, yBang - 48 * k, s?.Vao(4) == true, "B2", fDam);
        DrawNhan(g, "Cảm biến chiều cao", xCb, Height - 20, fNho, bChu);

        // ---- Tay gạt ----
        float xG = X(XGat), yTruc = yBang - 95 * k;
        bool gat = s != null && ((s.TrangThai == 80 && s.Buoc == 0) || (s.TrangThai == 100 && s.TayGat));
        using (var b = new SolidBrush(Color.FromArgb(30, 41, 59)))
            g.FillRectangle(b, xG - 14, yTruc - 26, 28, 22);
        var st = g.Save();
        g.TranslateTransform(xG, yTruc);
        g.RotateTransform(gat ? -29 : 0);
        using (var b = new SolidBrush(gat ? Theme.Vang : Theme.Xam))
            g.FillRectangle(b, -4, 0, 8, 88 * k);
        g.Restore(st);
        g.FillEllipse(Brushes.White, xG - 4, yTruc - 4, 8, 8);
        DrawNhan(g, "Tay gạt (servo M3)", xG, Height - 20, fNho, bChu);
        // Máng loại
        using (var b = new SolidBrush(Theme.VangNhat))
            g.FillRectangle(b, xG - 34, yBang + day + 28, 68, 16);
        DrawNhan(g, "Máng loại", xG, yBang + day + 30, fNho, BVang);

        // ---- Cụm dập ----
        float xD = X(XDap);
        float yDayGoc = yBang - 92 * k;              // đáy con dấu ở vị trí 0
        float viTri = s?.ViTriTruc ?? 0;
        float yDay = yDayGoc + Math.Clamp(viTri, -3, 60) * k;
        float yKhung = yDayGoc - 75 * k;
        using (var p = new Pen(Theme.VienThe, 6))
        {
            g.DrawLine(p, xD - 40, yKhung, xD - 40, yBang);
            g.DrawLine(p, xD + 40, yKhung, xD + 40, yBang);
            g.DrawLine(p, xD - 40, yKhung, xD + 40, yKhung);
        }
        using (var b = new SolidBrush(Color.FromArgb(30, 41, 59)))
            g.FillRectangle(b, xD + 8, yKhung + 4, 22, 22);              // động cơ bước
        using (var b = new SolidBrush(Theme.Xam))
            g.FillRectangle(b, xD - 4, yKhung, 8, yDay - yKhung - 10);   // thanh răng
        var rDau = new RectangleF(xD - 26, yDay - 12, 52, 12);
        using (var b = new SolidBrush(s?.TrangThai == 60 ? Theme.Xanh : Color.FromArgb(71, 85, 105)))
            g.FillRectangle(b, rDau);
        // Công tắc gốc SQ1 (NC: chạm = 0)
        bool chamGoc = s != null && !s.Vao(6);
        VeDen(g, xD - 62, yKhung + 8, chamGoc, Theme.Vang);
        g.DrawString("SQ1", fDam, bChu, xD - 90, yKhung + 6);
        // B3
        VeCamBien(g, xD + 44, yBang - 18 * k, s?.Vao(5) == true, "B3", fDam);
        g.DrawString($"{viTri:0.0} mm", fDam, BXanh, xD + 34, yKhung + 8);
        DrawNhan(g, "Cụm dập logo (M2)", xD, Height - 20, fNho, bChu);

        // ---- Thanh dẫn hướng và máng đạt ----
        float xT = X(XDanHuong);
        using (var p = new Pen(Theme.Xam, 4)) g.DrawLine(p, xT - 22, yBang - 30 * k, xT + 22, yBang - 4);
        DrawNhan(g, "Thanh dẫn", xT, Height - 20, fNho, bChu);
        var rMang = new RectangleF(x1 + 22, yBang + 4, 100, 30);
        using (var b = new SolidBrush(Theme.LucNhat)) g.FillRectangle(b, rMang);
        using (var p = new Pen(Theme.Luc, 1.5f)) g.DrawRectangle(p, rMang.X, rMang.Y, rMang.Width, rMang.Height);
        DrawNhan(g, "Máng đạt", rMang.X + rMang.Width / 2, rMang.Y + 7, fDam, BLuc);

        if (s == null)
        {
            using var f = Theme.F(11, FontStyle.Bold);
            using var b = new SolidBrush(Color.FromArgb(200, Color.White));
            g.FillRectangle(b, ClientRectangle);
            TextRenderer.DrawText(g, "Chưa có dữ liệu từ PLC", f, ClientRectangle, Theme.ChuPhu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    private static void VeHop(Graphics g, PlcSnapshot? s, Func<float, float> X, float yBang, float k, float kx)
    {
        if (s == null) return;
        float? mm = s.TrangThai switch
        {
            30 when s.Vao(3) => XCamBien,
            40 => XCamBien + 60,
            50 => (XCamBien + XDap) / 2 + 40,
            60 when s.Buoc < 3 => XDap,
            60 => XDap + 50,
            70 => (XCamBien + XGat) / 2 + 40,
            80 => XGat,
            _ => null,
        };
        if (mm == null) return;
        bool cao = s.TrangThai == 30 ? s.Vao(4) : s.HopCao;
        float h = (cao ? 65 : 35) * k, w = 70 * kx;
        var r = new RectangleF(X(mm.Value) - w / 2, yBang - h, w, h);
        bool dat = cao == s.ChonHopCao;
        Color mau = s.TrangThai == 30 ? Theme.Xam : dat ? Theme.Luc : Theme.Vang;
        using var path = Ve.BoGoc(r, 4);
        using (var b = new SolidBrush(Color.FromArgb(60, mau))) g.FillPath(b, path);
        using (var p = new Pen(mau, 2)) g.DrawPath(p, path);
        using var f = Theme.F(8, FontStyle.Bold);
        TextRenderer.DrawText(g, cao ? "CAO" : "THẤP", f, Rectangle.Round(r), Theme.Chu,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private static void VeCamBien(Graphics g, float x, float y, bool on, string ten, Font f)
    {
        using (var b = new SolidBrush(Color.FromArgb(30, 41, 59))) g.FillRectangle(b, x - 34, y - 6, 22, 12);
        if (on)
        {
            using var p = new Pen(Color.FromArgb(160, Theme.Luc), 2) { DashStyle = DashStyle.Dash };
            g.DrawLine(p, x - 12, y, x + 30, y);
        }
        VeDen(g, x - 52, y - 6, on, Theme.Luc);
        g.DrawString(ten, f, BChu, x - 72, y - 8);
    }

    private static void VeDen(Graphics g, float x, float y, bool on, Color mau)
    {
        using var b = new SolidBrush(on ? mau : Theme.XamNhat);
        using var p = new Pen(on ? mau : Theme.Xam);
        g.FillEllipse(b, x, y, 12, 12);
        g.DrawEllipse(p, x, y, 12, 12);
    }

    private static void DrawNhan(Graphics g, string t, float xGiua, float y, Font f, Brush b)
    {
        var sz = g.MeasureString(t, f);
        g.DrawString(t, f, b, xGiua - sz.Width / 2, y);
    }
}
