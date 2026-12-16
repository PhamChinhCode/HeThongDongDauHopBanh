"""Chương trình LAD cho PLC_2, dịch từ PLC/DongDauHopBanh.scl (FB_DongDau).
Chạy: python chuong_trinh.py  -> sinh các file XML trong thư mục xml/
Mỗi mục của bản SCL thành một FC (riêng mục 7 là FB vì các khối MC và CTRL_PWM cần instance).
Thứ tự gọi trong OB1 giữ đúng thứ tự thực hiện của bản SCL.
"""
import os
from ladgen import *

BC = "DB_BienChay"          # biến chạy (thay cho Static/Temp của FB_DongDau)
TD = "iDB_TrucDap"          # instance của FB_TrucDap (các khối MC)
TS = "DB_THONG_SO"
PC = "DB_PC"


def b(x): return "%s.%s" % (BC, x)
def ts(x): return "%s.%s" % (TS, x)
def pc(x): return "%s.%s" % (PC, x)
def td(x): return "%s.%s" % (TD, x)


TT, BUOC, TTH, BH = b("trangThai"), b("buoc"), b("ttHienTai"), b("buocHienTai")
ET = b("tBuoc.ET")


def tt_is(v): return EQ(TTH, v)          # trạng thái chốt đầu máy trạng thái (như CASE)
def bh_is(v): return EQ(BH, v)          # bước chốt đầu máy trạng thái


def sang(*pairs):
    """Chuỗi MOVE nối qua ENO: sang((giá trị, đích), ...)."""
    acts = [MOVE(v, d) for v, d in pairs]
    for i in range(len(acts) - 1):
        acts[i].then(acts[i + 1])
    return acts[0]


def loi(ma):
    """Ghi mã lỗi rồi chuyển sang trạng thái 90."""
    return sang((ma, pc("MA_LOI")), (90, TT))


# ============================================================== DB_BienChay
BIEN = [
    ("trangThai", "Int", "0 DUNG,10 CAP_DL,20 VE_GOC,30 CHO_HOP,40 PHAN_LOAI,50 DEN_DAP,60 DAP,70 DEN_GAT,80 GAT,90 LOI,100 TAY", None),
    ("buoc", "Int", "Bước con trong trạng thái 20, 50, 60, 80", None),
    ("ttHienTai", "Int", "trangThai chốt ở đầu máy trạng thái (thay cho CASE)", None),
    ("buocHienTai", "Int", "buoc chốt ở đầu máy trạng thái", None),
    ("maBuoc", "Int", "trangThai*100 + buoc", None),
    ("maBuocCu", "Int", "maBuoc của chu kỳ trước", "-1"),
    ("pcSongCu", "Int", "PC_SONG của chu kỳ trước", None),
    ("ketNoiPc", "Bool", "Đang nhận được tín hiệu sống của máy tính", None),
    ("startNhan", "Bool", "Có lệnh START (nút S1 hoặc máy tính)", None),
    ("stopNhan", "Bool", "Có lệnh STOP (nút S2 hoặc máy tính)", None),
    ("startCu", "Bool", "Bit nhớ sườn lên của START", None),
    ("tayBangTai", "Bool", "Lệnh bằng tay: chạy băng tải", None),
    ("tayXuong", "Bool", "Lệnh bằng tay: trục đi xuống", None),
    ("tayLen", "Bool", "Lệnh bằng tay: trục đi lên", None),
    ("tayGat", "Bool", "Lệnh bằng tay: tay gạt quay ra", None),
    ("cbThapCu", "Bool", "Bit nhớ sườn xuống của B1", None),
    ("suonXuongB1", "Bool", "Hộp vừa rời B1 (1 chu kỳ)", None),
    ("demGat", "Bool", "Đang có hộp đi qua B1", None),
    ("hopCao", "Bool", "B2 đã chốt khi hộp đi qua B1", None),
    ("loiTruc", "Bool", "Một khối MC đang báo lỗi", None),
    ("loiTrucKhoi", "Int", "Khối MC báo lỗi đầu tiên: 1 Power,2 VeLen,3 Halt,4 Lui,5 Home,6 Xuong,7 Len,8 Jog", None),
    ("loiTrucId", "Word", "ErrorID của khối đó", None),
    ("dongLuc", "Bool", "Lệnh đóng KA2", None),
    ("pwmBat", "Bool", "Cho phép PWM và trục", None),
    ("servoGat", "Bool", "Tay gạt ở vị trí gạt", None),
    ("rongUs", "Int", "Độ rộng xung servo, us", None),
    ("SERVO_RONG", "Int", "Độ rộng xung servo, phần vạn của 20 ms", None),
    ("viTriDap", "Real", "Vị trí đi xuống khi dập, mm", None),
    ("songTran", "Bool", "PLC_SONG đã tới 30000", None),
]
TIMERS = [("tMatPc", "Thời gian PC_SONG đứng yên"), ("tBuoc", "Thời gian ở bước hiện tại")]


def db_bien():
    ms = [member(n, t, c, s) for n, t, c, s in BIEN]
    ms += [member(n, "TON_TIME", c, version="1.0") for n, c in TIMERS]
    return global_db(BC, 20, "Biến chạy của chương trình đóng dấu (thay Static/Temp của FB_DongDau)", ms)


# ============================================================== FC1 KetNoiPC (mục 1)
def fc_ketnoi():
    nets = [
        ("PC_SONG đứng yên quá 1 s -> mất kết nối",
         EQ(pc("PC_SONG"), b("pcSongCu")), [TON(b("tMatPc"), TC("T#1S"))]),
        ("Lưu PC_SONG của chu kỳ này", None, [MOVE(pc("PC_SONG"), b("pcSongCu"))]),
        ("ketNoiPc = NOT tMatPc.Q", NC(b("tMatPc.Q")), [COIL(b("ketNoiPc"))]),
        ("Mất kết nối: bỏ mọi lệnh của máy tính", NC(b("ketNoiPc")),
         [RCOIL(pc(x)) for x in ("CMD_START", "CMD_STOP", "TAY_BANG_TAI", "TAY_DAP_XUONG", "TAY_DAP_LEN", "TAY_GAT")]),
    ]
    for src, dst in (("TAY_BANG_TAI", "tayBangTai"), ("TAY_DAP_XUONG", "tayXuong"),
                     ("TAY_DAP_LEN", "tayLen"), ("TAY_GAT", "tayGat")):
        nets.append(("Chép lệnh bằng tay " + src, NO(pc(src)), [COIL(b(dst))]))
    return code_block("FC", "KetNoiPC", 1, "1. Kết nối với máy tính", nets, FC_SECTIONS)


# ============================================================== FC2 NutNhan (mục 2)
def fc_nutnhan():
    nets = [
        ("START: sườn lên nút S1 hoặc lệnh máy tính",
         PAR(P("START", b("startCu")), NO(pc("CMD_START"))), [COIL(b("startNhan"))]),
        ("STOP: nút S2 (NO) bị nhấn hoặc lệnh máy tính",
         PAR(NO("STOP"), NO(pc("CMD_STOP"))), [COIL(b("stopNhan"))]),
        ("Xóa lệnh CMD_START sau khi đã đọc", NO(pc("CMD_START")), [RCOIL(pc("CMD_START"))]),
        ("Xóa lệnh CMD_STOP sau khi đã đọc", NO(pc("CMD_STOP")), [RCOIL(pc("CMD_STOP"))]),
        ("Máy tính ghi XOA_DEM = 1: xóa bộ đếm rồi xóa XOA_DEM",
         NO(pc("XOA_DEM")), [MOVE(Lit(0, "DInt"), ts("DEM_DAT"), ts("DEM_LOAI")).then(RCOIL(pc("XOA_DEM")))]),
    ]
    return code_block("FC", "NutNhan", 2, "2. Nút nhấn (nút cứng hoặc lệnh từ máy tính)", nets, FC_SECTIONS)


# ============================================================== FC3 ThoiGian (mục 3)
MC = [("mcPower", 1), ("mcVeLen", 2), ("mcHalt", 3), ("mcLui", 4), ("mcHome", 5), ("mcXuong", 6), ("mcLen", 7), ("mcJog", 8)]


def fc_thoigian():
    nets = [
        ("Sườn xuống B1: hộp vừa rời cảm biến thấp", N("CB_THAP", b("cbThapCu")), [COIL(b("suonXuongB1"))]),
        ("maBuoc = trangThai*100 + buoc", None,
         [MUL("Int", TT, 100, b("maBuoc")).then(ADD("Int", b("maBuoc"), BUOC, b("maBuoc")))]),
        ("tBuoc đặt lại về 0 mỗi khi đổi trạng thái hoặc bước", EQ(b("maBuoc"), b("maBuocCu")),
         [TON(b("tBuoc"), TC("T#1D"))]),
        ("Lưu maBuoc của chu kỳ này", None, [MOVE(b("maBuoc"), b("maBuocCu"))]),
        ("loiTruc: một trong các khối MC báo lỗi", PAR(*[NO(td(n + ".Error")) for n, _ in MC]), [COIL(b("loiTruc"))]),
    ]
    for n, k in MC:
        nets.append(("Giữ lỗi trục đầu tiên: %s" % n,
                     SER(NO(b("loiTruc")), EQ(b("loiTrucKhoi"), 0), NO(td(n + ".Error"))),
                     [sang((k, b("loiTrucKhoi")), (td(n + ".ErrorID"), b("loiTrucId")))]))
    return code_block("FC", "ThoiGian", 3, "3. Bộ đếm thời gian và lỗi trục", nets, FC_SECTIONS)


# ============================================================== FC4 BaoVe (mục 4)
def fc_baove():
    nets = [
        ("Dừng khẩn khi đang chạy: mã lỗi 9", SER(NO("EMG_OK"), NE(TT, 0)), [MOVE(9, pc("MA_LOI"))]),
        ("Dừng khẩn hoặc STOP: về DUNG", PAR(NO("EMG_OK"), NO(b("stopNhan"))), [MOVE(0, TT)]),
        ("Đang chạy mà mất động lực: lỗi 1", SER(GE(TT, 20), NE(TT, 90), NC("DL_OK")), [loi(1)]),
        ("Đang chạy mà trục báo lỗi: lỗi 4", SER(GE(TT, 20), NE(TT, 90), NO("DL_OK"), NO(b("loiTruc"))), [loi(4)]),
    ]
    return code_block("FC", "BaoVe", 4, "4. Dừng khẩn, dừng và lỗi khi đang chạy", nets, FC_SECTIONS)


# ============================================================== FC5 TT_Chung: 0, 10, 90, 100, ELSE
def fc_tt_chung():
    chay_lai = SER(NO(b("startNhan")), NC("STOP"), NC("EMG_OK"))   # S2, S3 thường hở: nhấn = 1
    nets = [
        ("Chốt trạng thái và bước (thay cho CASE)", None, [sang((TT, TTH), (BUOC, BH))]),
        ("0 DUNG: buoc = 0, demGat = 0", tt_is(0), [MOVE(0, BUOC), RCOIL(b("demGat"))]),
        ("0 DUNG: START -> 10", SER(tt_is(0), chay_lai),
         [MOVE(0, pc("MA_LOI"), b("loiTrucKhoi")).then(MOVE(10, TT))]),
        ("10 CAP_DONG_LUC: buoc = 0", tt_is(10), [MOVE(0, BUOC)]),
        ("10: có I0.7 và trục hết lỗi -> 20", SER(tt_is(10), NO("DL_OK"), NC(b("loiTruc"))), [MOVE(20, TT)]),
        ("10: quá 1 s -> lỗi 1",
         SER(tt_is(10), PAR(NC("DL_OK"), NO(b("loiTruc"))), GT(ET, TC("T#1S"), "Time")), [loi(1)]),
        ("90 LOI: buoc = 0, demGat = 0", tt_is(90), [MOVE(0, BUOC), RCOIL(b("demGat"))]),
        ("90 LOI: START -> 10", SER(tt_is(90), chay_lai),
         [MOVE(0, pc("MA_LOI"), b("loiTrucKhoi")).then(MOVE(10, TT))]),
        ("100 BANG_TAY: buoc = 0", tt_is(100), [MOVE(0, BUOC)]),
        ("100: chuyển sang tự động -> về gốc lại", SER(tt_is(100), NO(ts("CHE_DO_TD"))), [MOVE(20, TT)]),
        ("Trạng thái không hợp lệ -> 0",
         SER(*[NE(TTH, v) for v in (0, 10, 20, 30, 40, 50, 60, 70, 80, 90, 100)]), [MOVE(0, TT)]),
    ]
    return code_block("FC", "TT_Chung", 5, "5. Máy trạng thái: 0 DUNG, 10 CAP_DL, 90 LOI, 100 BANG_TAY", nets, FC_SECTIONS)


# ============================================================== FC6 TT_VeGoc: 20
def fc_tt_vegoc():
    s = lambda k: SER(tt_is(20), bh_is(k))
    nets = [
        ("20.0 trục đã bật, chưa chạm SQ1 -> chạy lên", SER(s(0), NO(td("mcPower.Status")), NC("GOC_DAP")), [MOVE(1, BUOC)]),
        ("20.0 trục đã bật, đang chạm SQ1 -> lùi xuống", SER(s(0), NO(td("mcPower.Status")), NO("GOC_DAP")), [MOVE(3, BUOC)]),
        ("20.1 SQ1 tác động -> dừng trục", SER(s(1), NO("GOC_DAP")), [MOVE(2, BUOC)]),
        ("20.2 đã dừng -> lùi xuống", SER(s(2), NO(td("mcHalt.Done"))), [MOVE(3, BUOC)]),
        ("20.3 lùi xong, SQ1 đã nhả -> lấy điểm 0", SER(s(3), NO(td("mcLui.Done")), NC("GOC_DAP")), [MOVE(4, BUOC)]),
        ("20.3 lùi xong mà SQ1 không nhả: lỗi 5", SER(s(3), NO(td("mcLui.Done")), NO("GOC_DAP")), [loi(5)]),
        ("20.4 đã lấy điểm 0 -> chờ servo", SER(s(4), NO(td("mcHome.Done"))), [MOVE(5, BUOC)]),
        ("20.5 servo về nghỉ, tự động -> 30",
         SER(s(5), GE(ET, ts("T_GIU_GAT"), "Time"), NO(ts("CHE_DO_TD"))), [sang((0, BUOC), (30, TT))]),
        ("20.5 servo về nghỉ, bằng tay -> 100",
         SER(s(5), GE(ET, ts("T_GIU_GAT"), "Time"), NC(ts("CHE_DO_TD"))), [sang((0, BUOC), (100, TT))]),
        ("20: quá T_VE_GOC -> lỗi 2",
         SER(tt_is(20), EQ(TT, 20), GT(ET, ts("T_VE_GOC"), "Time")), [loi(2)]),
    ]
    return code_block("FC", "TT_VeGoc", 6, "6. Trạng thái 20 VE_GOC", nets, FC_SECTIONS)


# ============================================================== FC7 TT_PhanLoai: 30, 40, 50
def fc_tt_phanloai():
    dung_loai = PAR(SER(NO(b("hopCao")), NO(ts("CHON_HOP_CAO"))), SER(NC(b("hopCao")), NC(ts("CHON_HOP_CAO"))))
    s50 = lambda k: SER(tt_is(50), bh_is(k))
    sai_loai = PAR(SER(NO(b("hopCao")), NC(ts("CHON_HOP_CAO"))), SER(NC(b("hopCao")), NO(ts("CHON_HOP_CAO"))))
    nets = [
        ("30 CHO_HOP: buoc = 0", tt_is(30), [MOVE(0, BUOC)]),
        ("30: mép trước hộp tới B1 -> bắt đầu đo hộp",
         SER(tt_is(30), NO("CB_THAP"), NC(b("demGat"))), [SCOIL(b("demGat")), RCOIL(b("hopCao"))]),
        ("30: B1 và B2 cùng có -> hộp cao", SER(tt_is(30), NO("CB_THAP"), NO("CB_CAO")), [SCOIL(b("hopCao"))]),
        ("30: hộp rời B1 -> 40", SER(tt_is(30), NO(b("suonXuongB1")), NO(b("demGat"))), [MOVE(40, TT)]),
        ("30: chuyển sang bằng tay khi không có hộp -> 100",
         SER(tt_is(30), NC(ts("CHE_DO_TD")), NC(b("demGat"))), [MOVE(100, TT)]),
        ("40 PHAN_LOAI: đúng loại hộp đạt -> 50", SER(tt_is(40), dung_loai), [RCOIL(b("demGat")), MOVE(50, TT)]),
        ("40: sai loại -> 70", SER(tt_is(40), sai_loai), [MOVE(70, TT)]),
        ("50.0 B3 thấy hộp", SER(s50(0), NO("CB_DAP")), [MOVE(1, BUOC)]),
        ("50.0 quá T_DEN_DAP mà hộp chưa tới B3: lỗi 3",
         SER(s50(0), NC("CB_DAP"), GT(ET, ts("T_DEN_DAP"), "Time")), [loi(3)]),
        ("50.1 hộp rời B3 -> đếm T_TRE_DAP", SER(s50(1), NC("CB_DAP")), [MOVE(2, BUOC)]),
        ("50.1 hộp không rời B3: lỗi 6",
         SER(s50(1), NO("CB_DAP"), GT(ET, ts("T_DEN_DAP"), "Time")), [loi(6)]),
        ("50.2 đủ T_TRE_DAP -> dừng băng, dập (60)",
         SER(s50(2), GE(ET, ts("T_TRE_DAP"), "Time")), [sang((0, BUOC), (60, TT))]),
    ]
    return code_block("FC", "TT_PhanLoai", 7, "7. Trạng thái 30 CHO_HOP, 40 PHAN_LOAI, 50 DUA_DEN_DAP", nets, FC_SECTIONS)


# ============================================================== FC8 TT_DapLogo: 60
def fc_tt_dap():
    s = lambda k: SER(tt_is(60), bh_is(k))
    nets = [
        ("60.0 đi xuống xong -> giữ dấu", SER(s(0), NO(td("mcXuong.Done"))), [MOVE(1, BUOC)]),
        ("60.1 giữ đủ T_GIU_DAP -> đi lên", SER(s(1), GE(ET, ts("T_GIU_DAP"), "Time")), [MOVE(2, BUOC)]),
        ("60.2 về 0 xong: đếm hộp đã dập -> đưa hộp ra", SER(s(2), NO(td("mcLen.Done"))),
         [ADD("DInt", ts("DEM_DAT"), Lit(1, "DInt"), ts("DEM_DAT")).then(MOVE(3, BUOC))]),
        ("60.3 hộp rời B3 -> 30", SER(s(3), NC("CB_DAP")), [sang((0, BUOC), (30, TT))]),
        ("60.3 hộp không rời B3: lỗi 6", SER(s(3), NO("CB_DAP"), GT(ET, ts("T_DEN_DAP"), "Time")), [loi(6)]),
        ("60: trục không tới vị trí trong 10 s: lỗi 4",
         SER(tt_is(60), EQ(TT, 60), NE(BUOC, 3), GT(ET, TC("T#10S"), "Time")), [loi(4)]),
    ]
    return code_block("FC", "TT_DapLogo", 8, "8. Trạng thái 60 DAP_LOGO", nets, FC_SECTIONS)


# ============================================================== FC9 TT_GatHop: 70, 80
def fc_tt_gat():
    s = lambda k: SER(tt_is(80), bh_is(k))
    nets = [
        ("70 DUA_DEN_GAT: hộp rời B1 được T_GAT -> 80", SER(tt_is(70), GE(ET, ts("T_GAT"), "Time")), [sang((0, BUOC), (80, TT))]),
        ("80.0 servo quay ra, giữ T_GIU_GAT", SER(s(0), GE(ET, ts("T_GIU_GAT"), "Time")), [MOVE(1, BUOC)]),
        ("80.1 servo về, đếm hộp loại -> 30", SER(s(1), GE(ET, ts("T_GIU_GAT"), "Time")),
         [ADD("DInt", ts("DEM_LOAI"), Lit(1, "DInt"), ts("DEM_LOAI")).then(sang((0, BUOC), (30, TT))),
          RCOIL(b("demGat"))]),
    ]
    return code_block("FC", "TT_GatHop", 9, "9. Trạng thái 70 DUA_DEN_GAT, 80 GAT_HOP", nets, FC_SECTIONS)


# ============================================================== FC10 NgoRa (mục 6)
def fc_ngora():
    nets = [
        ("dongLuc: trạng thái 10..100 trừ 90", SER(GE(TT, 10), NE(TT, 90)), [COIL(b("dongLuc"))]),
        ("pwmBat: tắt PWM cùng chu kỳ với lệnh cắt KA2", SER(NO(b("dongLuc")), NO("DL_OK")), [COIL(b("pwmBat"))]),
        ("KA2 động lực (Q0.5)", NO(b("dongLuc")), [COIL("DONG_LUC")]),
        ("ENA driver (Q0.3): 1 = nhả động cơ", NC(b("dongLuc")), [COIL("DAP_ENA")]),
        ("KA1 băng tải (Q0.4)",
         PAR(EQ(TT, 30), EQ(TT, 50), EQ(TT, 70), SER(EQ(TT, 60), EQ(BUOC, 3)), SER(EQ(TT, 100), NO(b("tayBangTai")))),
         [COIL("BANG_TAI")]),
        ("Tay gạt ở vị trí gạt", PAR(SER(EQ(TT, 80), EQ(BUOC, 0)), SER(EQ(TT, 100), NO(b("tayGat")))),
         [COIL(b("servoGat"))]),
        ("Độ rộng xung khi gạt", NO(b("servoGat")), [MOVE(ts("SERVO_GAT_US"), b("rongUs"))]),
        ("Độ rộng xung khi nghỉ", NC(b("servoGat")), [MOVE(ts("SERVO_NGHI_US"), b("rongUs"))]),
        ("Đổi us sang phần vạn của 20 ms, ghi ra PWM (QW1002)", None,
         [DIV("Int", b("rongUs"), 2, b("SERVO_RONG")).then(MOVE(b("SERVO_RONG"), "SERVO_PWM"))]),
    ]
    return code_block("FC", "NgoRa", 10, "10. Ngõ ra", nets, FC_SECTIONS)


# ============================================================== FB_TrucDap (mục 7 + CTRL_PWM)
def fb_trucdap():
    ex = [("exReset", SER(EQ(TT, 10))), ("exVeLen", SER(EQ(TT, 20), EQ(BUOC, 1))),
          ("exHalt", SER(EQ(TT, 20), EQ(BUOC, 2))), ("exLui", SER(EQ(TT, 20), EQ(BUOC, 3))),
          ("exHome", SER(EQ(TT, 20), EQ(BUOC, 4))), ("exXuong", SER(EQ(TT, 60), EQ(BUOC, 0))),
          ("exLen", SER(EQ(TT, 60), EQ(BUOC, 2))),
          ("jogXuong", SER(EQ(TT, 100), NO(b("tayXuong")), NC(b("tayLen")),
                           LT("Truc_Dap.Position", ts("HANH_TRINH_MAX"), "Real"))),
          ("jogLen", SER(EQ(TT, 100), NO(b("tayLen")), NC(b("tayXuong")), NC("GOC_DAP")))]
    nets = [("Lệnh " + n, c, [COIL("#" + n)]) for n, c in ex]
    nets += [
        ("Vị trí dập: hộp cao", NO(b("hopCao")), [MOVE(ts("HANH_TRINH_CAO"), b("viTriDap"))]),
        ("Vị trí dập: hộp thấp", NC(b("hopCao")), [MOVE(ts("HANH_TRINH_THAP"), b("viTriDap"))]),
        ("PWM servo (Pulse_2)", None,
         [BOX("CTRL_PWM", "1.0", "#ctrlPwm", [("PWM", GC("Local~Pulse_2")), ("ENABLE", b("pwmBat"))])]),
        ("Bật trục", None, [BOX("MC_Power", "7.0", "#mcPower",
                                [("Axis", "Truc_Dap"), ("Enable", b("pwmBat")), ("StartMode", 1), ("StopMode", 0)])]),
        ("Xóa lỗi trục (trạng thái 10)", None, [BOX("MC_Reset", "7.0", "#mcReset", [("Axis", "Truc_Dap"), ("Execute", "#exReset")])]),
        ("Về gốc: chạy lên (chiều âm)", None, [BOX("MC_MoveVelocity", "7.0", "#mcVeLen",
                                                   [("Axis", "Truc_Dap"), ("Execute", "#exVeLen"),
                                                    ("Velocity", ts("V_VE_GOC")), ("Direction", 2)])]),
        ("Về gốc: dừng khi chạm SQ1", None, [BOX("MC_Halt", "7.0", "#mcHalt", [("Axis", "Truc_Dap"), ("Execute", "#exHalt")])]),
        ("Về gốc: lùi xuống KHOANG_LUI_GOC", None, [BOX("MC_MoveRelative", "7.0", "#mcLui",
                                                        [("Axis", "Truc_Dap"), ("Execute", "#exLui"),
                                                         ("Distance", ts("KHOANG_LUI_GOC")), ("Velocity", ts("V_VE_GOC"))])]),
        ("Về gốc: lấy vị trí hiện tại làm 0", None, [BOX("MC_Home", "7.0", "#mcHome",
                                                         [("Axis", "Truc_Dap"), ("Execute", "#exHome"),
                                                          ("Position", 0.0), ("Mode", 0)])]),
        ("Dập: đi xuống", None, [BOX("MC_MoveAbsolute", "7.0", "#mcXuong",
                                     [("Axis", "Truc_Dap"), ("Execute", "#exXuong"),
                                      ("Position", b("viTriDap")), ("Velocity", ts("V_DAP"))])]),
        ("Dập: về 0", None, [BOX("MC_MoveAbsolute", "7.0", "#mcLen",
                                 [("Axis", "Truc_Dap"), ("Execute", "#exLen"),
                                  ("Position", 0.0), ("Velocity", ts("V_DAP"))])]),
        ("Chạy tay trục dập", None, [BOX("MC_MoveJog", "7.0", "#mcJog",
                                         [("Axis", "Truc_Dap"), ("JogForward", "#jogXuong"),
                                          ("JogBackward", "#jogLen"), ("Velocity", ts("V_VE_GOC"))])]),
    ]
    static = [member(n, "Bool", "Lệnh cho khối MC") for n, _ in ex]
    static += [member("ctrlPwm", "CTRL_PWM", version="1.0"),
               member("mcPower", "MC_Power", version="7.0"), member("mcReset", "MC_Reset", version="7.0"),
               member("mcVeLen", "MC_MoveVelocity", version="7.0"), member("mcHalt", "MC_Halt", version="7.0"),
               member("mcLui", "MC_MoveRelative", version="7.0"), member("mcHome", "MC_Home", version="7.0"),
               member("mcXuong", "MC_MoveAbsolute", version="7.0"), member("mcLen", "MC_MoveAbsolute", version="7.0"),
               member("mcJog", "MC_MoveJog", version="7.0")]
    sections = [("Input", []), ("Output", []), ("InOut", []), ("Static", static), ("Temp", []), ("Constant", [])]
    return code_block("FB", "FB_TrucDap", 2, "11. Lệnh cho trục dập (chiều dương = đi xuống) và PWM servo", nets, sections)


# ============================================================== FC11 GuiMayTinh (mục 8)
def fc_guimaytinh():
    nets = [
        ("PLC_SONG đã tới 30000", GE(pc("PLC_SONG"), 30000), [COIL(b("songTran"))]),
        ("PLC_SONG về 0", NO(b("songTran")), [MOVE(0, pc("PLC_SONG"))]),
        ("PLC_SONG tăng 1 mỗi chu kỳ", NC(b("songTran")), [ADD("Int", pc("PLC_SONG"), 1, pc("PLC_SONG"))]),
        ("Trạng thái và bước", None, [sang((TT, pc("TRANG_THAI")), (BUOC, pc("BUOC")))]),
        ("Vị trí trục", None, [MOVE("Truc_Dap.Position", pc("VI_TRI_TRUC"))]),
        ("Kết nối máy tính", NO(b("ketNoiPc")), [COIL(pc("KET_NOI_PC"))]),
        ("Trục đã về gốc", NO("Truc_Dap.StatusBits.HomingDone"), [COIL(pc("DA_VE_GOC"))]),
        ("Kết quả đo hộp gần nhất", NO(b("hopCao")), [COIL(pc("HOP_CAO"))]),
        ("Ảnh ngõ vào, ngõ ra", None, [sang(("NGO_VAO", pc("NGO_VAO")), ("NGO_RA", pc("NGO_RA")))]),
    ]
    return code_block("FC", "GuiMayTinh", 11, "12. Trạng thái gửi lên máy tính", nets, FC_SECTIONS)


# ============================================================== OB1
def ob_main():
    calls = [("KetNoiPC", "1. Kết nối máy tính"), ("NutNhan", "2. Nút nhấn"), ("ThoiGian", "3. Bộ thời gian, lỗi trục"),
             ("BaoVe", "4. Dừng khẩn, dừng, lỗi"), ("TT_Chung", "5. Trạng thái 0, 10, 90, 100"),
             ("TT_VeGoc", "6. Trạng thái 20"), ("TT_PhanLoai", "7. Trạng thái 30, 40, 50"),
             ("TT_DapLogo", "8. Trạng thái 60"), ("TT_GatHop", "9. Trạng thái 70, 80"), ("NgoRa", "10. Ngõ ra")]
    nets = [(t, None, [CALL(n)]) for n, t in calls]
    nets.append(("11. Trục dập và servo", None, [CALL("FB_TrucDap", "FB", TD)]))
    nets.append(("12. Gửi trạng thái lên máy tính", None, [CALL("GuiMayTinh")]))
    sections = [("Input", ['<Member Name="Initial_Call" Datatype="Bool" Accessibility="Public" Informative="true" />', '<Member Name="Remanence" Datatype="Bool" Accessibility="Public" Informative="true" />']),
                ("Temp", []), ("Constant", [])]
    return code_block("OB", "Main", 1, "Main Program Sweep (Cycle)", nets, sections)


BLOCKS = [
    ("01_DB_BienChay", db_bien), ("02_FC_KetNoiPC", fc_ketnoi), ("03_FC_NutNhan", fc_nutnhan),
    ("04_FC_ThoiGian", fc_thoigian), ("05_FC_BaoVe", fc_baove), ("06_FC_TT_Chung", fc_tt_chung),
    ("07_FC_TT_VeGoc", fc_tt_vegoc), ("08_FC_TT_PhanLoai", fc_tt_phanloai), ("09_FC_TT_DapLogo", fc_tt_dap),
    ("10_FC_TT_GatHop", fc_tt_gat), ("11_FC_NgoRa", fc_ngora), ("12_FB_TrucDap", fb_trucdap), ("12b_DB_iDB_TrucDap", lambda: instance_db(TD, 21, "FB_TrucDap", fb_trucdap())),
    ("13_FC_GuiMayTinh", fc_guimaytinh), ("14_OB_Main", ob_main),
]

if __name__ == "__main__":
    out = os.path.join(os.path.dirname(os.path.abspath(__file__)), "xml")
    os.makedirs(out, exist_ok=True)
    for fname, fn in BLOCKS:
        with open(os.path.join(out, fname + ".xml"), "w", encoding="utf-8") as f:
            f.write(fn())
        print("Đã sinh", fname)
