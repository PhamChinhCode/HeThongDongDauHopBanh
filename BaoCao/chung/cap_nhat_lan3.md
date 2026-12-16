# CẬP NHẬT LẦN 3 (16/12/2026), ưu tiên cao hơn `cap_nhat_lan2.md` và `so_lieu.md`

Các thay đổi sau đã nạp xuống PLC và đã chạy thử toàn hệ thống. Chỗ nào mâu thuẫn với file cũ thì theo file này.

## 1. Tiếp điểm STOP, dừng khẩn, SQ1 là thường mở (NO)
- Thiết bị thực tế: S2 (STOP), S3 (dừng khẩn, nút nấm tự giữ) và SQ1 (công tắc gốc) đều dùng tiếp điểm **NO**. Nhấn hoặc chạm thì ngõ vào bằng 1.
  - I0.1 `STOP`: nhấn = 1. I0.2 `EMG_OK`: nhấn dừng khẩn = 1 (tên tag giữ nguyên). I0.6 `GOC_DAP`: chạm gốc = 1.
- Chương trình đã đảo tiếp điểm theo NO: FC2 NutNhan, FC4 BaoVe, FC5 TT_Chung (điều kiện START), FC6 TT_VeGoc, FB2 FB_TrucDap (chạy tay đi lên).
- Mạch điện (bản vẽ đã sửa, `hinh/ban_ve.pdf` tờ 2, 4, 5, 7):
  - Bỏ dây 111. S3 (13–14) nối từ dây 100 về I0.2 bằng **dây 202**.
  - 3L+ lấy thẳng từ dây 100 (X1:2 nay ghi "A1 – L+, 3L+").
  - S2 dùng chân 13–14 (dây 201), SQ1 dùng chân C–NO (dây 206).
- **Hệ quả an toàn (phải viết trung thực):** dừng khẩn không còn cắt 3L+ bằng phần cứng. Nhấn S3 → PLC đưa trạng thái về 0 → Q0.5 = 0 → KA2 nhả → TB6600, G2, G3 mất điện. Dừng khẩn phụ thuộc PLC và chương trình; đứt dây STOP, S3 hoặc SQ1 không được phát hiện (đứt SQ1 → về gốc chạy tới hết `T_VE_GOC` rồi báo lỗi 2). Kiến nghị: dùng lại tiếp điểm NC cho S3 cắt 3L+/KA2, hoặc relay an toàn.
- **Câu chuyện chạy thử thay đổi:** mục F.2 của lần 2 ("đấu lại theo bản vẽ NC") không còn đúng. Viết lại: lần thử đầu máy không khởi động (luôn như đang nhấn STOP, dừng khẩn) và về gốc báo lỗi 5, vì chương trình viết cho tiếp điểm NC trong khi nút và công tắc thực tế là NO. Cách xử lý: sửa chương trình đọc theo NO và sửa bản vẽ cho khớp thiết bị.

## 2. Tay gạt: trễ tính từ lúc hộp rời B1
- `T_GAT` nay là **thời gian từ lúc hộp rời B1 (sườn xuống B1) đến lúc dừng băng và gạt**. Trạng thái 70 dùng `tBuoc` (tự về 0 khi vào trạng thái 70). Bỏ bộ định thời `tGat` trong DB_BienChay và FC3.
- Mặc định 100 ms; giá trị sau chạy thử **100 ms**. Không còn dùng công thức 104/v cho `T_GAT`.

## 3. B3 đặt trước đầu dập; trễ dừng băng `T_TRE_DAP`
- B3 được dời lên **trước đầu dập** (theo chiều băng): pad thấp nằm trong khe giữa chân cột servo và chân cột sau cụm dập. Mô hình 3D v14 (`Models/HeThong3D/HeThong_BangTai_TuDien_v14.sc`) dời cả cụm dập về cuối băng 40 mm để có khe này; ảnh 3D trong `hinh/` đã chụp lại, thêm `vi_tri_b3.png`.
- Trạng thái 50 chia 3 bước, băng chạy suốt:
  - 50.0 chờ B3 thấy hộp; quá `T_DEN_DAP` → lỗi 3.
  - 50.1 chờ hộp rời B3; quá `T_DEN_DAP` → lỗi 6 (hộp không rời B3).
  - 50.2 chạy thêm `T_TRE_DAP` rồi sang 60 (dừng băng, dập).
- Trạng thái 60 bước 3: B3 đã tắt nên về 30 ngay, băng chạy tiếp ở trạng thái 30 đưa hộp ra.
- Thông số mới `T_TRE_DAP` (Time) ở **byte 58** của DB11; DB11 nay **62 byte**. Mặc định 100 ms; giá trị sau chạy thử **10 ms**.
- Phần mềm giám sát: thêm dòng "Trễ dập sau khi hộp rời B3"; `T_GAT` đổi tên "Trễ gạt sau khi hộp rời B1".

## 4. Giá trị thông số sau chạy thử (ảnh `Docs/Screenshot 2026-12-16 105201.png`, `105235.png`)
| Thông số | Giá trị |
|---|---|
| HANH_TRINH_THAP / CAO / MAX | 57,0 / 27,0 / 57,5 mm |
| KHOANG_LUI_GOC | 1,5 mm |
| V_DAP | **30 mm/s** (mặc định 20) |
| V_VE_GOC | 5 mm/s |
| T_GIU_DAP | 500 ms |
| T_GAT | **100 ms** |
| T_GIU_GAT | 500 ms |
| T_DEN_DAP / T_VE_GOC | 10 000 / 20 000 ms |
| SERVO_NGHI_US | 1500 µs |
| SERVO_GAT_US | **2000 µs** (ghi ra QW1002 = 1000) |
| T_TRE_DAP | **10 ms** |

- Kết quả: đã chạy thử toàn hệ thống, phân loại, gạt và dập đúng trình tự. Chưa có số đo định lượng (tỉ lệ đúng, thời gian chu kỳ, góc servo thực tế): giữ `\canbosung`.

## 5. Hình LAD
- In lại toàn bộ chương trình từ TIA (`PLC/LAD_Openness/chuong_trinh_LAD.pdf`), cắt lại `hinh/lad_*.pdf` và `hinh/chuong_trinh_lad.pdf` (nay **30 trang**).
