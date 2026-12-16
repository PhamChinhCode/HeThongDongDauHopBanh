using DieuKhienDongDau.Plc;

namespace DieuKhienDongDau.Ui;

public class MainForm : Form
{
    private readonly PlcService _plc = new();
    private AppConfig _cfg = AppConfig.Doc();
    private readonly NhatKy _nhatKy = new();
    private PlcSnapshot? _s;
    private int _trangThaiCu = -1, _maLoiCu = -1;

    // Header
    private readonly TextBox _txtIp = new();
    private readonly FlatBtn _btnKetNoi = new() { Text = "Kết nối", Width = 120, Height = 34 };
    private readonly Led _ledKetNoi = new() { Width = 170, Nhan = "Chưa kết nối", MauSang = Theme.Luc };
    private readonly Label _lblGio = new();

    // Khu giữa
    private readonly ProcessView _process = new() { Dock = DockStyle.Fill };
    private readonly StateFlow _flow = new() { Dock = DockStyle.Fill };
    private readonly Panel _noiDungTab = new() { Dock = DockStyle.Fill, BackColor = Theme.The };
    private readonly List<FlatBtn> _nutTab = new();

    // Cột phải
    private readonly Label _lblTrangThai = new();
    private readonly Label _lblTrangThaiPhu = new();
    private readonly Panel _pnlLoi = new();
    private readonly Label _lblLoi = new();
    private readonly Led _ledPlcNhan = new() { Nhan = "PLC nhận lệnh từ máy tính", Height = 28 };
    private readonly FlatBtn _btnStart = new() { Text = "▶  START", Mau = Theme.Luc, Height = 56 };
    private readonly FlatBtn _btnStop = new() { Text = "■  STOP", Mau = Theme.Do, Height = 56 };
    private readonly FlatBtn _btnTuDong = new() { Text = "Tự động", Vien = true, Height = 38 };
    private readonly FlatBtn _btnBangTay = new() { Text = "Bằng tay", Vien = true, Height = 38, Mau = Theme.Vang };
    private readonly FlatBtn _btnHopCao = new() { Text = "Hộp cao (65)", Vien = true, Height = 38 };
    private readonly FlatBtn _btnHopThap = new() { Text = "Hộp thấp (35)", Vien = true, Height = 38 };
    private readonly StatTile _tDat = new() { TieuDe = "ĐẠT · ĐÃ DẬP", Mau = Theme.Luc, MauNen = Theme.LucNhat };
    private readonly StatTile _tLoai = new() { TieuDe = "LOẠI · ĐÃ GẠT", Mau = Theme.Vang, MauNen = Theme.VangNhat };
    private readonly StatTile _tTong = new() { TieuDe = "TỔNG", Mau = Theme.Xanh, MauNen = Theme.XanhNhat };
    private readonly FlatBtn _btnXoaDem = new() { Text = "Xóa bộ đếm", Vien = true, Height = 32, Mau = Theme.ChuPhu };
    private readonly Label _lblViTri = new();
    private readonly ThanhViTri _thanhViTri = new();
    private readonly Led _ledVeGoc = new() { Nhan = "Đã có điểm gốc", Height = 28 };
    private readonly Led _ledSq1 = new() { Nhan = "Chạm công tắc gốc SQ1", Height = 28, MauSang = Theme.Vang };

    // Tab bằng tay
    private readonly HoldBtn _hBang = new() { Text = "Chạy băng tải", Height = 70 };
    private readonly HoldBtn _hXuong = new() { Text = "▼  Trục dập xuống", Height = 70 };
    private readonly HoldBtn _hLen = new() { Text = "▲  Trục dập lên", Height = 70 };
    private readonly HoldBtn _hGat = new() { Text = "Tay gạt ra", Height = 70, Mau = Theme.Vang };
    private readonly Label _lblTayGhiChu = new();

    // Tab thông số
    private readonly Dictionary<ThongSo, NumericUpDown> _o = new();
    private readonly HashSet<ThongSo> _daSua = new();
    private bool _dangNapThongSo, _daNapThongSo;

    // Tab I/O
    private readonly Led[] _ledVao = new Led[8];
    private readonly Led[] _ledRa = new Led[6];

    // Tab nhật ký
    private readonly ListView _lv = new();

    // Thanh trạng thái
    private readonly Label _lblStatus = new();

    public MainForm()
    {
        Text = "Điều khiển hệ thống phân loại và đóng dấu hộp bánh";
        BackColor = Theme.Nen;
        Font = Theme.F(9.5f);
        MinimumSize = new Size(1280, 860);
        Size = new Size(1440, 900);
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;

        Controls.Add(TaoThan());
        Controls.Add(TaoStatus());
        Controls.Add(TaoHeader());

        _plc.CoDuLieu += s => { if (IsHandleCreated) BeginInvoke(() => NhanDuLieu(s)); };
        _plc.DoiKetNoi += (ok, msg) => { if (IsHandleCreated) BeginInvoke(() => DoiKetNoi(ok, msg)); };

        var dongHo = new System.Windows.Forms.Timer { Interval = 1000, Enabled = true };
        dongHo.Tick += (_, _) => _lblGio.Text = DateTime.Now.ToString("HH:mm:ss  dd/MM/yyyy");

        CapNhatGiaoDien();
        Shown += (_, _) => { if (_cfg.TuKetNoi) BatKetNoi(); };
    }

    // =====================================================================
    // Bố cục
    // =====================================================================

    private Control TaoHeader()
    {
        var h = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Theme.Header };
        var t1 = new Label
        {
            Text = "HỆ THỐNG PHÂN LOẠI VÀ ĐÓNG DẤU HỘP BÁNH", ForeColor = Color.White,
            Font = Theme.F(15, FontStyle.Bold), AutoSize = true, Location = new Point(22, 12),
        };
        var t2 = new Label
        {
            Text = "PLC S7-1200 CPU 1214C DC/DC/DC  ·  giám sát và điều khiển qua Ethernet (S7.Net)",
            ForeColor = Theme.HeaderPhu, Font = Theme.F(9.5f), AutoSize = true, Location = new Point(24, 44),
        };
        var phai = new FlowLayoutPanel
        {
            Dock = DockStyle.Right, Width = 720, FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 19, 18, 0), BackColor = Theme.Header, WrapContents = false,
        };
        _lblGio.ForeColor = Theme.HeaderPhu;
        _lblGio.Font = Theme.F(9.5f);
        _lblGio.AutoSize = true;
        _lblGio.Margin = new Padding(16, 9, 0, 0);
        _lblGio.Text = DateTime.Now.ToString("HH:mm:ss  dd/MM/yyyy");

        _ledKetNoi.BackColor = Theme.Header;
        _ledKetNoi.MauChu = Color.White;
        _ledKetNoi.MauSang = Theme.Luc;
        _ledKetNoi.Margin = new Padding(14, 0, 0, 0);
        var ledHost = new MauNenLed(_ledKetNoi);

        _btnKetNoi.Margin = new Padding(8, 0, 0, 0);
        _btnKetNoi.Click += (_, _) => { if (_plc.DangChay) _ = NgatKetNoiAsync(); else BatKetNoi(); };

        _txtIp.Text = _cfg.Ip;
        _txtIp.Font = Theme.F(11);
        _txtIp.Width = 150;
        _txtIp.Margin = new Padding(6, 3, 0, 0);
        _txtIp.BorderStyle = BorderStyle.FixedSingle;
        var lblIp = new Label { Text = "IP PLC", ForeColor = Theme.HeaderPhu, AutoSize = true, Margin = new Padding(0, 9, 0, 0) };

        phai.Controls.AddRange(new Control[] { _lblGio, ledHost, _btnKetNoi, _txtIp, lblIp });
        h.Controls.Add(phai);
        h.Controls.Add(t1);
        h.Controls.Add(t2);
        return h;
    }

    private Control TaoStatus()
    {
        var p = new Panel { Dock = DockStyle.Bottom, Height = 28, BackColor = Theme.The };
        p.Paint += (_, e) => { using var pen = new Pen(Theme.VienThe); e.Graphics.DrawLine(pen, 0, 0, p.Width, 0); };
        _lblStatus.Dock = DockStyle.Fill;
        _lblStatus.ForeColor = Theme.ChuPhu;
        _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblStatus.Padding = new Padding(16, 0, 0, 0);
        p.Controls.Add(_lblStatus);
        return p;
    }

    private Control TaoThan()
    {
        var than = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(12),
            BackColor = Theme.Nen,
        };
        than.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        than.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 370));

        // ---- Cột trái ----
        var trai = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Margin = new Padding(0) };
        trai.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
        trai.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
        trai.RowStyles.Add(new RowStyle(SizeType.Percent, 48));

        var cProcess = new Card { TieuDe = "Sơ đồ dây chuyền", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 10) };
        cProcess.Controls.Add(_process);
        var cFlow = new Card { TieuDe = "Trình tự hoạt động", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 10) };
        cFlow.Controls.Add(_flow);
        trai.Controls.Add(cProcess, 0, 0);
        trai.Controls.Add(cFlow, 0, 1);
        trai.Controls.Add(TaoKhuTab(), 0, 2);

        // ---- Cột phải ----
        var phai = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1, Margin = new Padding(0) };
        phai.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));
        phai.RowStyles.Add(new RowStyle(SizeType.Absolute, 262));
        phai.RowStyles.Add(new RowStyle(SizeType.Absolute, 186));
        phai.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        phai.Controls.Add(TaoTheTrangThai(), 0, 0);
        phai.Controls.Add(TaoTheDieuKhien(), 0, 1);
        phai.Controls.Add(TaoTheSanLuong(), 0, 2);
        phai.Controls.Add(TaoTheTruc(), 0, 3);

        than.Controls.Add(trai, 0, 0);
        than.Controls.Add(phai, 1, 0);
        return than;
    }

    private Card TaoTheTrangThai()
    {
        var c = new Card { TieuDe = "Trạng thái máy", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 10) };
        _lblTrangThai.Font = Theme.F(20, FontStyle.Bold);
        _lblTrangThai.AutoSize = false;
        _lblTrangThai.SetBounds(14, 36, 330, 38);
        _lblTrangThaiPhu.ForeColor = Theme.ChuPhu;
        _lblTrangThaiPhu.SetBounds(16, 74, 330, 20);
        _pnlLoi.SetBounds(14, 126, 330, 42);
        _pnlLoi.BackColor = Theme.DoNhat;
        _lblLoi.Dock = DockStyle.Fill;
        _lblLoi.ForeColor = Theme.Do;
        _lblLoi.Font = Theme.F(8.5f, FontStyle.Bold);
        _lblLoi.TextAlign = ContentAlignment.MiddleLeft;
        _lblLoi.Padding = new Padding(8, 0, 4, 0);
        _pnlLoi.Controls.Add(_lblLoi);
        _ledPlcNhan.SetBounds(14, 96, 330, 26);
        c.Controls.AddRange(new Control[] { _lblTrangThai, _lblTrangThaiPhu, _pnlLoi, _ledPlcNhan });
        c.Resize += (_, _) =>
        {
            int w = c.Width - 28;
            _lblTrangThai.Width = _lblTrangThaiPhu.Width = _pnlLoi.Width = _ledPlcNhan.Width = w;
        };
        return c;
    }

    private Card TaoTheDieuKhien()
    {
        var c = new Card { TieuDe = "Điều khiển", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 10) };
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, BackColor = Theme.The };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        foreach (var b in new[] { _btnStart, _btnStop, _btnTuDong, _btnBangTay, _btnHopCao, _btnHopThap })
            b.Dock = DockStyle.Fill;
        _btnStart.Margin = new Padding(0, 0, 5, 8);
        _btnStop.Margin = new Padding(5, 0, 0, 8);
        _btnTuDong.Margin = _btnHopCao.Margin = new Padding(0, 0, 4, 6);
        _btnBangTay.Margin = _btnHopThap.Margin = new Padding(4, 0, 0, 6);
        t.Controls.Add(_btnStart, 0, 0);
        t.Controls.Add(_btnStop, 1, 0);
        t.Controls.Add(NhanNho("Chế độ"), 0, 1);
        t.Controls.Add(_btnTuDong, 0, 2);
        t.Controls.Add(_btnBangTay, 1, 2);
        t.Controls.Add(NhanNho("Hộp đạt (được dập logo)"), 0, 3);
        t.SetColumnSpan(t.GetControlFromPosition(0, 3)!, 2);
        t.Controls.Add(_btnHopCao, 0, 4);
        t.Controls.Add(_btnHopThap, 1, 4);
        c.Controls.Add(t);

        _btnStart.Click += (_, _) => { _plc.GhiBitPc(PlcMap.BitCmdStart, true); _nhatKy.Ghi("Lệnh", "Nhấn START trên máy tính"); };
        _btnStop.Click += (_, _) => { _plc.GhiBitPc(PlcMap.BitCmdStop, true); _nhatKy.Ghi("Lệnh", "Nhấn STOP trên máy tính"); };
        _btnTuDong.Click += (_, _) => DatCheDo(true);
        _btnBangTay.Click += (_, _) => DatCheDo(false);
        _btnHopCao.Click += (_, _) => DatHop(true);
        _btnHopThap.Click += (_, _) => DatHop(false);
        return c;
    }

    private Card TaoTheSanLuong()
    {
        var c = new Card { TieuDe = "Sản lượng", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 10) };
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, BackColor = Theme.The };
        for (int i = 0; i < 3; i++) t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        foreach (var (tile, col) in new[] { (_tDat, 0), (_tLoai, 1), (_tTong, 2) })
        {
            tile.Dock = DockStyle.Fill;
            tile.Margin = new Padding(col == 0 ? 0 : 3, 0, col == 2 ? 0 : 3, 6);
            t.Controls.Add(tile, col, 0);
        }
        _btnXoaDem.Dock = DockStyle.Right;
        _btnXoaDem.Width = 130;
        _btnXoaDem.Margin = new Padding(0, 2, 0, 0);
        t.Controls.Add(_btnXoaDem, 2, 1);
        c.Controls.Add(t);
        _btnXoaDem.Click += (_, _) =>
        {
            if (MessageBox.Show(this, "Xóa số hộp đạt và số hộp loại trong PLC?", "Xóa bộ đếm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _plc.GhiBitPc(PlcMap.BitXoaDem, true);
            _nhatKy.Ghi("Lệnh", $"Xóa bộ đếm (đạt {_s?.DemDat}, loại {_s?.DemLoai})");
        };
        return c;
    }

    private Card TaoTheTruc()
    {
        var c = new Card { TieuDe = "Trục dập", Dock = DockStyle.Fill, Margin = new Padding(0) };
        _lblViTri.Font = Theme.F(22, FontStyle.Bold);
        _lblViTri.ForeColor = Theme.Xanh;
        _lblViTri.SetBounds(14, 32, 160, 40);
        var lbl = new Label { Text = "0 = gốc, dương = xuống", ForeColor = Theme.ChuPhu, AutoSize = true, Location = new Point(16, 72) };
        _ledVeGoc.Nhan = "Đã có điểm gốc";
        _ledSq1.Nhan = "Chạm gốc SQ1";
        _ledVeGoc.SetBounds(180, 34, 160, 26);
        _ledSq1.SetBounds(180, 62, 160, 26);
        _thanhViTri.SetBounds(14, 90, 330, 16);
        c.Controls.AddRange(new Control[] { _lblViTri, lbl, _thanhViTri, _ledVeGoc, _ledSq1 });
        c.Resize += (_, _) =>
        {
            _thanhViTri.Width = c.Width - 28;
            _ledVeGoc.Left = _ledSq1.Left = c.Width - 14 - _ledVeGoc.Width;
        };
        return c;
    }

    private Control TaoKhuTab()
    {
        var c = new Card { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 0), Padding = new Padding(14, 10, 14, 12) };
        var dai = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, BackColor = Theme.The, WrapContents = false };
        var tabs = new (string Ten, Control NoiDung)[]
        {
            ("Bằng tay", TaoTabBangTay()),
            ("Thông số", TaoTabThongSo()),
            ("Tín hiệu I/O", TaoTabIo()),
            ("Nhật ký", TaoTabNhatKy()),
            ("Cài đặt kết nối", TaoTabCaiDat()),
        };
        for (int i = 0; i < tabs.Length; i++)
        {
            var (ten, nd) = tabs[i];
            var b = new FlatBtn { Text = ten, Vien = true, Height = 34, Width = 140, Mau = Theme.Xanh, Margin = new Padding(0, 0, 8, 0) };
            b.Font = Theme.F(9.5f, FontStyle.Bold);
            nd.Dock = DockStyle.Fill;
            b.Click += (_, _) => ChonTab(b, nd);
            _nutTab.Add(b);
            dai.Controls.Add(b);
        }
        c.Controls.Add(_noiDungTab);
        c.Controls.Add(dai);
        ChonTab(_nutTab[0], tabs[0].NoiDung);
        return c;
    }

    private void ChonTab(FlatBtn b, Control nd)
    {
        foreach (var x in _nutTab) x.Chon = x == b;
        _noiDungTab.SuspendLayout();
        _noiDungTab.Controls.Clear();
        _noiDungTab.Controls.Add(nd);
        _noiDungTab.ResumeLayout();
    }

    private Control TaoTabBangTay()
    {
        var p = new TableLayoutPanel { ColumnCount = 4, RowCount = 2, BackColor = Theme.The, Padding = new Padding(0, 10, 0, 0) };
        for (int i = 0; i < 4; i++) p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        p.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        p.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var ds = new (HoldBtn B, int Bit)[]
        {
            (_hBang, PlcMap.BitTayBangTai), (_hXuong, PlcMap.BitTayDapXuong),
            (_hLen, PlcMap.BitTayDapLen), (_hGat, PlcMap.BitTayGat),
        };
        for (int i = 0; i < ds.Length; i++)
        {
            var (b, bit) = ds[i];
            b.Dock = DockStyle.Fill;
            b.Margin = new Padding(i == 0 ? 0 : 5, 0, i == 3 ? 0 : 5, 0);
            b.Font = Theme.F(11, FontStyle.Bold);
            b.DoiTrangThai += v => _plc.GhiBitPc(bit, v);
            p.Controls.Add(b, i, 0);
        }
        _lblTayGhiChu.Dock = DockStyle.Fill;
        _lblTayGhiChu.ForeColor = Theme.ChuPhu;
        _lblTayGhiChu.Padding = new Padding(0, 12, 0, 0);
        p.Controls.Add(_lblTayGhiChu, 0, 1);
        p.SetColumnSpan(_lblTayGhiChu, 4);
        return p;
    }

    private Control TaoTabThongSo()
    {
        var ngoai = new Panel { BackColor = Theme.The };
        var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, FlowDirection = FlowDirection.RightToLeft, BackColor = Theme.The, Padding = new Padding(0, 6, 0, 0) };
        var btnGhi = new FlatBtn { Text = "Ghi xuống PLC", Width = 160, Height = 36 };
        var btnDoc = new FlatBtn { Text = "Đọc lại từ PLC", Width = 160, Height = 36, Vien = true, Margin = new Padding(0, 0, 10, 0) };
        var lbl = new Label { Text = "Ô màu vàng là giá trị đã sửa, chưa ghi.", AutoSize = true, ForeColor = Theme.ChuPhu, Margin = new Padding(0, 10, 16, 0) };
        thanhNut.Controls.AddRange(new Control[] { btnGhi, btnDoc, lbl });

        var luoi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, AutoScroll = true, BackColor = Theme.The, Padding = new Padding(0, 6, 12, 0) };
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56));
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        int r = 0;
        foreach (var t in DanhSachThongSo.TatCa)
        {
            luoi.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            var ten = new Label { Text = t.MoTa, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Theme.Chu };
            var o = new NumericUpDown
            {
                Minimum = t.Min, Maximum = t.Max, DecimalPlaces = t.SoLe, Increment = t.SoLe > 0 ? 0.5m : t.Kieu == KieuSo.Int ? 10 : 100,
                Width = 120, Font = Theme.F(10.5f), TextAlign = HorizontalAlignment.Right, Margin = new Padding(0, 4, 0, 0),
            };
            o.ValueChanged += (_, _) =>
            {
                if (_dangNapThongSo) return;
                _daSua.Add(t);
                o.BackColor = Theme.VangNhat;
            };
            _o[t] = o;
            var dv = new Label { Text = t.DonVi, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Theme.ChuPhu };
            var gc = new Label { Text = $"{t.Ten}   {t.GhiChu}", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Theme.Xam, Font = Theme.F(8.5f) };
            luoi.Controls.Add(ten, 0, r);
            luoi.Controls.Add(o, 1, r);
            luoi.Controls.Add(dv, 2, r);
            luoi.Controls.Add(gc, 3, r);
            r++;
        }
        luoi.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));

        btnDoc.Click += (_, _) => { _daSua.Clear(); NapThongSo(); };
        btnGhi.Click += (_, _) => GhiThongSo();
        ngoai.Controls.Add(luoi);
        ngoai.Controls.Add(thanhNut);
        return ngoai;
    }

    private Control TaoTabIo()
    {
        var t = new TableLayoutPanel { ColumnCount = 2, RowCount = 9, BackColor = Theme.The, Padding = new Padding(0, 4, 0, 0), AutoScroll = true };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        for (int i = 0; i < 8; i++) t.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        t.Controls.Add(NhanNho("Ngõ vào"), 0, 0);
        t.Controls.Add(NhanNho("Ngõ ra"), 1, 0);
        for (int i = 0; i < 8; i++)
        {
            var (dia, ten, moTa) = Texts.NgoVao[i];
            _ledVao[i] = new Led { Nhan = $"{dia}   {ten}", Phu = moTa, Dock = DockStyle.Fill, Height = 36 };
            t.Controls.Add(_ledVao[i], 0, i + 1);
        }
        for (int i = 0; i < 6; i++)
        {
            var (dia, ten, moTa) = Texts.NgoRa[i];
            _ledRa[i] = new Led { Nhan = $"{dia}   {ten}", Phu = moTa, Dock = DockStyle.Fill, Height = 36, MauSang = Theme.Xanh };
            t.Controls.Add(_ledRa[i], 1, i + 1);
        }
        return t;
    }

    private Control TaoTabNhatKy()
    {
        var p = new Panel { BackColor = Theme.The, Padding = new Padding(0, 6, 0, 0) };
        _lv.Dock = DockStyle.Fill;
        _lv.View = View.Details;
        _lv.FullRowSelect = true;
        _lv.BorderStyle = BorderStyle.None;
        _lv.Font = Theme.F(9.5f);
        _lv.Columns.Add("Thời gian", 150);
        _lv.Columns.Add("Loại", 110);
        _lv.Columns.Add("Nội dung", 700);
        var lbl = new Label
        {
            Dock = DockStyle.Bottom, Height = 22, ForeColor = Theme.Xam, Font = Theme.F(8.5f),
            Text = $"Nhật ký cũng được ghi ra file CSV trong {_nhatKy.ThuMuc}",
        };
        p.Controls.Add(_lv);
        p.Controls.Add(lbl);
        _nhatKy.CoDong += (tg, loai, nd) =>
        {
            void Them()
            {
                var it = new ListViewItem(new[] { tg.ToString("HH:mm:ss dd/MM"), loai, nd });
                if (loai == "Lỗi") it.ForeColor = Theme.Do;
                else if (loai == "Kết nối") it.ForeColor = Theme.Xanh;
                _lv.Items.Insert(0, it);
                if (_lv.Items.Count > 500) _lv.Items.RemoveAt(500);
            }
            if (InvokeRequired) BeginInvoke(Them); else Them();
        };
        return p;
    }

    private Control TaoTabCaiDat()
    {
        var t = new TableLayoutPanel { ColumnCount = 3, BackColor = Theme.The, Padding = new Padding(0, 8, 0, 0), AutoScroll = true };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var rack = new NumericUpDown { Maximum = 7, Value = _cfg.Rack, Width = 150 };
        var slot = new NumericUpDown { Maximum = 31, Value = _cfg.Slot, Width = 150 };
        var dbPc = new NumericUpDown { Minimum = 1, Maximum = 59999, Value = _cfg.DbPc, Width = 150 };
        var dbTs = new NumericUpDown { Minimum = 1, Maximum = 59999, Value = _cfg.DbThongSo, Width = 150 };
        var chuKy = new NumericUpDown { Minimum = 50, Maximum = 2000, Increment = 50, Value = _cfg.ChuKyMs, Width = 150 };
        var tuKn = new CheckBox { Text = "Tự kết nối khi mở", Checked = _cfg.TuKetNoi, AutoSize = true };
        var dong = new (string Ten, Control O, string GhiChu)[]
        {
            ("Rack", rack, "S7-1200: 0"),
            ("Slot", slot, "S7-1200: 1"),
            ("Số khối DB_PC", dbPc, "Trong TIA đặt DB_PC = DB10"),
            ("Số khối DB_THONG_SO", dbTs, "Trong TIA đặt DB_THONG_SO = DB11"),
            ("Chu kỳ đọc (ms)", chuKy, "100 ms là đủ; PLC coi mất kết nối nếu quá 1 s không có tín hiệu sống"),
            ("", tuKn, ""),
        };
        int r = 0;
        foreach (var (ten, o, gc) in dong)
        {
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            t.Controls.Add(new Label { Text = ten, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, r);
            o.Margin = new Padding(0, 5, 0, 0);
            t.Controls.Add(o, 1, r);
            t.Controls.Add(new Label { Text = gc, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Theme.ChuPhu }, 2, r);
            r++;
        }
        var luu = new FlatBtn { Text = "Lưu cài đặt", Width = 150, Height = 36, Margin = new Padding(0, 10, 0, 0) };
        luu.Click += async (_, _) =>
        {
            _cfg.Ip = _txtIp.Text.Trim();
            _cfg.Rack = (short)rack.Value;
            _cfg.Slot = (short)slot.Value;
            _cfg.DbPc = (int)dbPc.Value;
            _cfg.DbThongSo = (int)dbTs.Value;
            _cfg.ChuKyMs = (int)chuKy.Value;
            _cfg.TuKetNoi = tuKn.Checked;
            _cfg.Luu();
            _nhatKy.Ghi("Cài đặt", $"Lưu cài đặt: {_cfg.Ip}, DB{_cfg.DbPc}, DB{_cfg.DbThongSo}");
            if (_plc.DangChay) { await NgatKetNoiAsync(); BatKetNoi(); }
        };
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        t.Controls.Add(luu, 1, r);
        return t;
    }

    private static Label NhanNho(string t) => new()
    {
        Text = t.ToUpperInvariant(), Dock = DockStyle.Fill, ForeColor = Theme.ChuPhu,
        Font = Theme.F(8.5f, FontStyle.Bold), TextAlign = ContentAlignment.BottomLeft,
    };

    // =====================================================================
    // Kết nối và lệnh
    // =====================================================================

    private void BatKetNoi()
    {
        var ip = _txtIp.Text.Trim();
        if (!System.Net.IPAddress.TryParse(ip, out _))
        {
            MessageBox.Show(this, "Địa chỉ IP không hợp lệ.", "Kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _cfg.Ip = ip;
        _cfg.Luu();
        _daNapThongSo = false;
        _nhatKy.Ghi("Kết nối", $"Đang kết nối {ip} (DB{_cfg.DbPc}, DB{_cfg.DbThongSo})...");
        _plc.BatDau(_cfg);
        CapNhatGiaoDien();
    }

    private async Task NgatKetNoiAsync()
    {
        foreach (var h in new[] { _hBang, _hXuong, _hLen, _hGat }) h.Dat(false);
        await _plc.DungAsync();
        _s = null;
        CapNhatGiaoDien();
    }

    private void DoiKetNoi(bool ok, string msg)
    {
        _nhatKy.Ghi("Kết nối", msg);
        if (!ok) { _s = null; _daNapThongSo = false; }
        CapNhatGiaoDien();
    }

    private void DatCheDo(bool tuDong)
    {
        _plc.GhiBitThongSo(PlcMap.BitCheDoTd, tuDong);
        _nhatKy.Ghi("Lệnh", tuDong ? "Chọn chế độ tự động" : "Chọn chế độ bằng tay");
    }

    private void DatHop(bool cao)
    {
        _plc.GhiBitThongSo(PlcMap.BitChonHopCao, cao);
        _nhatKy.Ghi("Lệnh", cao ? "Hộp đạt: hộp cao 65 mm" : "Hộp đạt: hộp thấp 35 mm");
    }

    private void NapThongSo()
    {
        if (_s == null) return;
        _dangNapThongSo = true;
        foreach (var (t, o) in _o)
        {
            if (_daSua.Contains(t)) continue;
            o.Value = Math.Clamp(_s.DocThongSo(t), o.Minimum, o.Maximum);
            o.BackColor = SystemColors.Window;
        }
        _dangNapThongSo = false;
        _daNapThongSo = true;
    }

    private void GhiThongSo()
    {
        if (_s == null || _daSua.Count == 0) return;
        var ds = _daSua.ToList();
        foreach (var t in ds)
        {
            _plc.GhiThongSo(t, _o[t].Value);
            _nhatKy.Ghi("Thông số", $"{t.Ten}: {_s.DocThongSo(t)} → {_o[t].Value} {t.DonVi}");
            _o[t].BackColor = SystemColors.Window;
        }
        _daSua.Clear();
    }

    // =====================================================================
    // Nhận dữ liệu và vẽ lại
    // =====================================================================

    private void NhanDuLieu(PlcSnapshot s)
    {
        if (!_plc.DangChay) return;
        _s = s;
        if (s.TrangThai != _trangThaiCu)
        {
            if (_trangThaiCu >= 0)
                _nhatKy.Ghi("Trạng thái", $"{Texts.TenTrangThai(_trangThaiCu)} → {Texts.TenTrangThai(s.TrangThai)}");
            _trangThaiCu = s.TrangThai;
        }
        if (s.MaLoi != _maLoiCu)
        {
            if (s.MaLoi != 0) _nhatKy.Ghi("Lỗi", $"Mã {s.MaLoi}: {Texts.MoTaLoi(s.MaLoi)}");
            _maLoiCu = s.MaLoi;
        }
        if (!_daNapThongSo) NapThongSo();
        CapNhatGiaoDien();
    }

    private void CapNhatGiaoDien()
    {
        var s = _s;
        bool kn = _plc.DaKetNoi && s != null;

        _btnKetNoi.Text = _plc.DangChay ? "Ngắt kết nối" : "Kết nối";
        _btnKetNoi.Mau = _plc.DangChay ? Theme.ChuPhu : Theme.Xanh;
        _btnKetNoi.Invalidate();
        _txtIp.Enabled = !_plc.DangChay;
        _ledKetNoi.Sang = kn;
        _ledKetNoi.MauSang = Theme.Luc;
        _ledKetNoi.Nhan = kn ? "Đã kết nối" : _plc.DangChay ? "Đang kết nối..." : "Chưa kết nối";
        _ledKetNoi.Invalidate();

        _process.CapNhat(s);
        _flow.CoKetNoi = kn;
        _flow.HienTai = s?.TrangThai ?? -1;
        _flow.Invalidate();

        foreach (var c in new Control[] { _btnStart, _btnStop, _btnTuDong, _btnBangTay, _btnHopCao, _btnHopThap, _btnXoaDem })
            c.Enabled = kn;

        if (s == null)
        {
            _lblTrangThai.Text = "—";
            _lblTrangThai.ForeColor = Theme.Xam;
            _lblTrangThaiPhu.Text = "Chưa có dữ liệu từ PLC";
            _pnlLoi.Visible = false;
            _ledPlcNhan.Sang = false;
            _tDat.GiaTri = _tLoai.GiaTri = _tTong.GiaTri = "—";
            _lblViTri.Text = "— mm";
            _thanhViTri.ViTri = null;
            _ledVeGoc.Sang = _ledSq1.Sang = false;
            foreach (var l in _ledVao) l.Sang = false;
            foreach (var l in _ledRa) l.Sang = false;
            DatBangTay(false, "Kết nối với PLC để dùng chế độ bằng tay.");
            _lblStatus.Text = _plc.DangChay ? $"Đang kết nối {_cfg.Ip}..." : "Chưa kết nối";
            return;
        }

        _lblTrangThai.Text = Texts.TenTrangThai(s.TrangThai);
        _lblTrangThai.ForeColor = s.TrangThai switch
        {
            90 => Theme.Do, 100 => Theme.Vang, 0 => Theme.ChuPhu, _ => Theme.Luc,
        };
        _lblTrangThaiPhu.Text = $"Mã trạng thái {s.TrangThai}  ·  bước {s.Buoc}  ·  {(s.CheDoTuDong ? "tự động" : "bằng tay")}";
        _pnlLoi.Visible = s.MaLoi != 0;
        _lblLoi.Text = $"Lỗi {s.MaLoi}: {Texts.MoTaLoi(s.MaLoi)}";
        _ledPlcNhan.Sang = s.KetNoiPc;

        _btnTuDong.Chon = s.CheDoTuDong;
        _btnBangTay.Chon = !s.CheDoTuDong;
        _btnHopCao.Chon = s.ChonHopCao;
        _btnHopThap.Chon = !s.ChonHopCao;

        _tDat.GiaTri = s.DemDat.ToString("N0");
        _tLoai.GiaTri = s.DemLoai.ToString("N0");
        _tTong.GiaTri = (s.DemDat + s.DemLoai).ToString("N0");

        _lblViTri.Text = $"{s.ViTriTruc:0.0} mm";
        _thanhViTri.ViTri = s.ViTriTruc;
        _thanhViTri.Max = (float)(_s!.DocThongSo(DanhSachThongSo.TatCa[2]));
        _ledVeGoc.Sang = s.DaVeGoc;
        _ledSq1.Sang = !s.Vao(6);   // SQ1 dùng NC: chạm = 0

        for (int i = 0; i < 8; i++) _ledVao[i].Sang = s.Vao(i);
        for (int i = 0; i < 6; i++) _ledRa[i].Sang = s.Ra(i);

        if (s.TrangThai == 100)
            DatBangTay(true, "Nhấn giữ để chạy, nhả ra là dừng. Trục dập tự dừng ở công tắc gốc SQ1 và ở giới hạn dưới. " +
                             "Nếu mất kết nối quá 1 giây, PLC tự hủy mọi lệnh bằng tay.");
        else if (!s.CheDoTuDong)
            DatBangTay(false, "Đã chọn bằng tay. Nhấn START (máy đang dừng) để cấp động lực và về gốc, sau đó máy vào trạng thái Bằng tay.");
        else
            DatBangTay(false, "Chọn chế độ \"Bằng tay\" ở khung Điều khiển. Máy chuyển sang Bằng tay khi đang chờ hộp hoặc sau khi về gốc.");

        _lblStatus.Text = $"PLC {_cfg.Ip}   ·   tín hiệu sống PLC: {s.PlcSong}   ·   vòng đọc ghi: {_plc.ThoiGianVongMs:0} ms" +
                          $"   ·   cập nhật lúc {s.ThoiGian:HH:mm:ss.f}";
    }

    private void DatBangTay(bool bat, string ghiChu)
    {
        foreach (var h in new[] { _hBang, _hXuong, _hLen, _hGat }) h.Enabled = bat;
        _lblTayGhiChu.Text = ghiChu;
    }

    protected override async void OnFormClosing(FormClosingEventArgs e)
    {
        if (_plc.DangChay)
        {
            e.Cancel = true;
            await NgatKetNoiAsync();
            Close();
            return;
        }
        base.OnFormClosing(e);
    }

    /// <summary>Thanh vị trí trục dập 0 ... giới hạn dưới.</summary>
    private sealed class ThanhViTri : Control
    {
        private float? _viTri;
        public float? ViTri { get => _viTri; set { if (_viTri != value) { _viTri = value; Invalidate(); } } }
        public float Max { get; set; } = 57.5f;

        public ThanhViTri() { DoubleBuffered = true; }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Theme.The);
            Ve.Muot(g);
            var r = new RectangleF(0, 4, Width - 1, 10);
            using (var b = new SolidBrush(Theme.XamNhat)) g.FillRectangle(b, r);
            if (ViTri is float v && Max > 0)
            {
                float w = Math.Clamp(v / Max, 0, 1) * r.Width;
                using var b = new SolidBrush(Theme.Xanh);
                g.FillRectangle(b, r.X, r.Y, w, r.Height);
            }
        }
    }

    /// <summary>Bọc Led để đặt trong header tối.</summary>
    private sealed class MauNenLed : Panel
    {
        public MauNenLed(Led led)
        {
            Size = new Size(led.Width, 34);
            BackColor = Theme.Header;
            led.Dock = DockStyle.Fill;
            Controls.Add(led);
            Margin = led.Margin;
        }
    }
}
