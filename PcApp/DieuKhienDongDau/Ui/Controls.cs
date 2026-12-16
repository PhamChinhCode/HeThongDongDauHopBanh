using System.Drawing.Drawing2D;

namespace DieuKhienDongDau.Ui;

internal static class Ve
{
    public static GraphicsPath BoGoc(RectangleF r, float rad)
    {
        var p = new GraphicsPath();
        float d = rad * 2;
        if (d <= 0) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static void Muot(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
    }
}

/// <summary>Thẻ nền trắng bo góc, có tiêu đề.</summary>
public class Card : Panel
{
    private string _tieuDe = "";
    public string TieuDe { get => _tieuDe; set { _tieuDe = value; Invalidate(); } }
    public const int CaoTieuDe = 34;

    public Card()
    {
        DoubleBuffered = true;
        BackColor = Theme.The;   // con bên trong kế thừa nền trắng
        Padding = new Padding(14, CaoTieuDe + 6, 14, 12);
        SetStyle(ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? Theme.Nen);
        Ve.Muot(g);
        var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using var path = Ve.BoGoc(r, 8);
        using (var b = new SolidBrush(Theme.The)) g.FillPath(b, path);
        using (var p = new Pen(Theme.VienThe)) g.DrawPath(p, path);
        if (_tieuDe.Length > 0)
        {
            using var f = Theme.F(9.5f, FontStyle.Bold);
            TextRenderer.DrawText(g, _tieuDe.ToUpperInvariant(), f, new Point(14, 11), Theme.ChuPhu);
        }
    }
}

/// <summary>Đèn báo tròn có nhãn.</summary>
public class Led : Control
{
    private bool _sang;
    public bool Sang { get => _sang; set { if (_sang != value) { _sang = value; Invalidate(); } } }
    public Color MauSang { get; set; } = Theme.Luc;
    public string Nhan { get; set; } = "";
    public string Phu { get; set; } = "";
    public Color MauChu { get; set; } = Theme.Chu;

    public Led()
    {
        DoubleBuffered = true;
        Height = 34;
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Ve.Muot(g);
        int d = 16, y = (Height - d) / 2;
        var r = new Rectangle(2, y, d, d);
        if (_sang)
        {
            using var halo = new SolidBrush(Color.FromArgb(60, MauSang));
            g.FillEllipse(halo, r.X - 3, r.Y - 3, d + 6, d + 6);
        }
        using (var b = new SolidBrush(_sang ? MauSang : Theme.XamNhat)) g.FillEllipse(b, r);
        using (var p = new Pen(_sang ? MauSang : Theme.Xam, 1.4f)) g.DrawEllipse(p, r);
        using var f1 = Theme.F(9.5f, FontStyle.Bold);
        using var f2 = Theme.F(8.5f);
        int x = d + 12;
        if (Phu.Length == 0)
            TextRenderer.DrawText(g, Nhan, f1, new Rectangle(x, 0, Width - x, Height), MauChu,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        else
        {
            TextRenderer.DrawText(g, Nhan, f1, new Point(x, Height / 2 - 17), MauChu);
            TextRenderer.DrawText(g, Phu, f2, new Rectangle(x, Height / 2 + 1, Width - x, 18), Theme.ChuPhu,
                TextFormatFlags.EndEllipsis);
        }
    }
}

/// <summary>Nút phẳng bo góc, có kiểu nổi bật và kiểu được chọn.</summary>
public class FlatBtn : Button
{
    public Color Mau { get; set; } = Theme.Xanh;
    public bool Vien { get; set; }          // true = nền trắng, viền màu
    private bool _chon;
    public bool Chon { get => _chon; set { _chon = value; Invalidate(); } }
    private bool _hover, _nhan;

    public FlatBtn()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = Theme.F(10.5f, FontStyle.Bold);
        Cursor = Cursors.Hand;
        Height = 44;
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _nhan = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _nhan = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _nhan = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor == Color.Transparent ? Theme.The : Parent?.BackColor ?? Theme.The);
        Ve.Muot(g);
        var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using var path = Ve.BoGoc(r, 7);
        Color nen, chu, vien;
        if (!Enabled) { nen = Theme.XamNhat; chu = Theme.Xam; vien = Theme.VienThe; }
        else if (Vien && !_chon && !_nhan)
        {
            nen = _hover ? Color.FromArgb(18, Mau) : Theme.The; chu = Mau; vien = Mau;
        }
        else
        {
            nen = _nhan ? ControlPaint.Dark(Mau, 0.1f) : _hover ? ControlPaint.Light(Mau, 0.15f) : Mau;
            chu = Color.White; vien = nen;
        }
        using (var b = new SolidBrush(nen)) g.FillPath(b, path);
        using (var p = new Pen(vien, 1.2f)) g.DrawPath(p, path);
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, chu,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
    }
}

/// <summary>Nút nhấn giữ: báo Nhan(true) khi nhấn, Nhan(false) khi nhả hoặc rời chuột.</summary>
public class HoldBtn : FlatBtn
{
    public event Action<bool>? DoiTrangThai;
    private bool _dangGiu;
    public bool DangGiu => _dangGiu;

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && Enabled) Dat(true);
    }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); Dat(false); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); Dat(false); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); if (!Enabled) Dat(false); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Dat(false); }

    public void Dat(bool v)
    {
        if (_dangGiu == v) return;
        _dangGiu = v;
        Chon = v;
        DoiTrangThai?.Invoke(v);
    }
}

/// <summary>Ô số liệu lớn: tiêu đề nhỏ, giá trị to.</summary>
public class StatTile : Control
{
    public string TieuDe { get; set; } = "";
    private string _giaTri = "0";
    public string GiaTri { get => _giaTri; set { if (_giaTri != value) { _giaTri = value; Invalidate(); } } }
    public Color Mau { get; set; } = Theme.Xanh;
    public Color MauNen { get; set; } = Theme.XanhNhat;

    public StatTile() { DoubleBuffered = true; Height = 74; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.The);
        Ve.Muot(g);
        using var path = Ve.BoGoc(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 7);
        using (var b = new SolidBrush(MauNen)) g.FillPath(b, path);
        using var f1 = Theme.F(9f, FontStyle.Bold);
        using var f2 = Theme.F(20f, FontStyle.Bold);
        TextRenderer.DrawText(g, TieuDe, f1, new Point(10, 8), Mau);
        TextRenderer.DrawText(g, _giaTri, f2, new Rectangle(6, 26, Width - 12, Height - 28), Theme.Chu,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
    }
}

/// <summary>Dải các trạng thái của máy, tô màu trạng thái hiện tại.</summary>
public class StateFlow : Control
{
    private int _hienTai = -1;
    public int HienTai { get => _hienTai; set { if (_hienTai != value) { _hienTai = value; Invalidate(); } } }
    public bool CoKetNoi { get; set; }

    public StateFlow() { DoubleBuffered = true; Height = 64; SetStyle(ControlStyles.ResizeRedraw, true); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.The);
        Ve.Muot(g);
        var ds = Texts.TrangThai;
        float gap = 6, w = (Width - gap * (ds.Length - 1)) / ds.Length, h = Height - 4;
        using var f1 = Theme.F(8f, FontStyle.Bold);
        using var f2 = Theme.F(8.5f);
        for (int i = 0; i < ds.Length; i++)
        {
            var (ma, ten) = ds[i];
            var r = new RectangleF(i * (w + gap), 2, w, h);
            bool on = CoKetNoi && ma == _hienTai;
            Color mau = ma == 90 ? Theme.Do : ma == 100 ? Theme.Vang : ma == 0 ? Theme.ChuPhu : Theme.Xanh;
            using var path = Ve.BoGoc(r, 6);
            using (var b = new SolidBrush(on ? mau : Theme.XamNhat)) g.FillPath(b, path);
            using (var p = new Pen(on ? mau : Theme.VienThe)) g.DrawPath(p, path);
            var rr = Rectangle.Round(r);
            TextRenderer.DrawText(g, ma.ToString(), f1, new Rectangle(rr.X, rr.Y + 6, rr.Width, 16),
                on ? Color.White : Theme.ChuPhu, TextFormatFlags.HorizontalCenter);
            TextRenderer.DrawText(g, ten, f2, new Rectangle(rr.X + 2, rr.Y + 22, rr.Width - 4, rr.Height - 24),
                on ? Color.White : Theme.Chu, TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak);
        }
    }
}
