"""Cắt các network LAD từ bản in TIA (Print -> Microsoft Print to PDF, kiểu Compact)
rồi xếp sát nhau thành trang vừa khổ chữ của báo cáo (16 x 25 cm), giữ dạng vector.

Toàn bộ chương trình (phụ lục), theo thứ tự OB1, FC1..FC11, FB, DB:
    python tach_network.py chuong_trinh_LAD.pdf ../../BaoCao/hinh/chuong_trinh_lad.pdf
Trích một số network của một khối thành một hình:
    python tach_network.py chuong_trinh_LAD.pdf ../../BaoCao/hinh/lad_baove.pdf BaoVe 1 2 3 4

Bỏ: khung trang và logo của TIA, bảng thuộc tính khối, bảng giao diện rỗng của FC/OB,
iDB_TrucDap (trùng giao diện FB_TrucDap) và các khối hệ thống MC_* ở cuối bản in.
"""
import re
import sys
import pymupdf

TOP, BOT, LEFT, RIGHT = 69, 796, 59, 567      # vùng nội dung bên trong khung trang TIA
W, H = 16 / 2.54 * 72, 25 / 2.54 * 72         # trang đích
S = W / (RIGHT - LEFT)                        # hệ số thu nhỏ
GAP = 5
THU_TU = ["Main", "KetNoiPC", "NutNhan", "ThoiGian", "BaoVe", "TT_Chung", "TT_VeGoc",
          "TT_PhanLoai", "TT_DapLogo", "TT_GatHop", "NgoRa", "GuiMayTinh",
          "FB_TrucDap", "DB_PC", "DB_THONG_SO", "DB_BienChay"]


def block_name(page):
    """Tên khối (cỡ chữ 13) nếu trang này là trang đầu của một khối."""
    for b in page.get_text("dict")["blocks"]:
        for l in b.get("lines", []):
            for s in l["spans"]:
                if round(s["size"]) == 13 and TOP < s["bbox"][1] < 140:
                    return s["text"].strip(), pymupdf.Rect(s["bbox"])
    return None, None


def segments(src):
    """Danh sách (khối, số network, trang, vùng cắt, là dòng tên khối)."""
    out, block, net = [], None, 0
    for pno, page in enumerate(src):
        name, nrect = block_name(page)
        if name:
            block, net = name.split(" [")[0], 0
        if block is None or block.startswith(("MC_", "iDB_")):
            continue
        words = page.get_text("words")
        items = [x["rect"] for x in page.get_drawings()]
        items = [r for r in items if r.y0 > TOP and r.y1 < BOT] + \
                [pymupdf.Rect(w[:4]) for w in words if TOP < w[1] < BOT]
        titles = {}
        start = TOP
        for i, w in enumerate(words):
            if w[4] == "Network" and TOP < w[1] < BOT:
                if w[1] < TOP + 10:
                    start = w[3] + 2    # dòng "Network n" TIA lặp ở đầu mỗi trang: bỏ
                    continue
                titles[w[1]] = int(re.match(r"\d+", words[i + 1][4]).group())
        if name:
            out.append((block, 0, pno, pymupdf.Rect(LEFT, nrect.y0 - 2, RIGHT, nrect.y1 + 2), True))
            first = min(titles, default=BOT)
            iface = [w for w in words if w[4] == "Name" and nrect.y1 + 60 < w[1] < first]
            # DB và FB: giữ bảng biến; FC, OB: bỏ thuộc tính và giao diện rỗng
            start = iface[0][1] - 3 if block.startswith(("DB_", "FB_")) and iface else first
        cuts = [start] + sorted(t for t in titles if t > start) + [BOT]
        for a, b in zip(cuts, cuts[1:]):
            net = titles.get(a, net)
            lo = a - 3 if a in titles else a
            inside = [r for r in items if r.y0 >= lo and r.y1 <= b + 1]
            if inside:
                y0 = min(r.y0 for r in inside) - 2
                y1 = max(r.y1 for r in inside) + 2
                out.append((block, net, pno, pymupdf.Rect(LEFT, y0, RIGHT, y1), False))
    return out


def ghep(src, segs, dst, page_h=None):
    """Xếp các đoạn cắt từ trên xuống; page_h=None: một trang vừa đúng chiều cao."""
    hs = [c.height * S for _, _, _, c, _ in segs]
    if page_h is None:
        page_h = sum(hs) + GAP * (len(hs) - 1)
    page, y = None, page_h
    for i, (_, _, pno, clip, head) in enumerate(segs):
        if head and y > 0:
            y += 3 * GAP
        di_cung = head or hs[i] < 20            # tên khối hoặc tiêu đề network không có sơ đồ: giữ với đoạn sau
        need = hs[i] + (GAP + hs[i + 1] if di_cung and i + 1 < len(segs) else 0)
        if y + need > page_h + 0.1:
            page, y = dst.new_page(width=W, height=page_h), 0
        page.show_pdf_page(pymupdf.Rect(0, y, W, y + hs[i]), src, pno, clip=clip)
        y += hs[i] + GAP


def main(src_path, dst_path, block=None, *nets):
    src = pymupdf.open(src_path)
    segs = segments(src)
    dst = pymupdf.open()
    if block:
        chon = [s for s in segs if s[0] == block and not s[4] and s[1] in map(int, nets)]
        ghep(src, chon, dst)
    else:
        segs.sort(key=lambda s: THU_TU.index(s[0]))      # sort ổn định: giữ thứ tự trong khối
        ghep(src, segs, dst, H)
    dst.save(dst_path, garbage=4, deflate=True)
    print(dst.page_count, "trang ->", dst_path)


if __name__ == "__main__":
    main(*sys.argv[1:])
