# Bảng số liệu chung của dự án (nguồn duy nhất cho cả hai báo cáo)

Mọi con số, ký hiệu, địa chỉ trong báo cáo phải khớp file này. Ký hiệu độ tin cậy:
**[TK]** = giá trị thiết kế / mô hình 3D. **[ƯT]** = ước tính, chưa đo. **[CHƯA CÓ]** = không được tự đặt ra, dùng `\canbosung{...}`.

## 1. Trạng thái thật của dự án
- Đã có: mô hình 3D hoàn chỉnh (SolidCraft, bản v11), 27 file STL để in, bộ sơ đồ điện 9 tờ A3 (bản 5).
- Chương trình PLC: mới là thiết kế, chưa nạp và chưa chạy trên PLC thật.
- **[CHƯA CÓ]**: ảnh thi công thật, kết quả chạy thử, tỉ lệ phân loại đúng, thời gian chu kỳ đo được, tốc độ băng tải, lực dập, dòng điện đo được, chi phí.
- Không được viết như thể máy đã chạy thử. Kiểm tra va chạm mới chỉ làm trên mô hình 3D.

## 2. Tổng thể
- Đế gỗ ép 840 × 390 × 15 mm. Tủ điện 400 × 300 × 150 mm đặt ở một đầu đế. Băng tải dài 600, rộng 105, cao 80 mm; khung nhôm định hình 20×20; động cơ nằm phía dưới đầu băng, truyền qua đai. [TK]
- Thứ tự trên băng tải (theo chiều chạy): vị trí đặt hộp → cặp cảm biến B1 (thấp), B2 (cao) → tay gạt servo và máng loại (màu vàng) → cụm dập logo, cảm biến B3 → thanh dẫn hướng → máng hộp đạt (màu xanh).
- Hộp được người đặt lên đầu băng (chưa có cơ cấu cấp hộp tự động). Đề cương mô hình có nhắc "cấp hộp"; nêu rõ phạm vi này.

## 3. Hộp bánh
Vuông 70 × 70 mm, bo góc R10, gồm thân và nắp in 3D. [TK]

| Loại | Cao | B1 | B2 | Hành trình dập | Số xung |
|---|---|---|---|---|---|
| Thấp | 35 mm | 1 | 0 | 57 mm | 1210 |
| Cao | 65 mm | 1 | 1 | 27 mm | 573 |

## 4. Cảm biến
- 3 cảm biến tiệm cận hồng ngoại ren M18, nguồn 6–36 VDC, PNP thường mở: có vật ra 24 V, không có vật ra 0 V. Mã hàng cụ thể: [CHƯA CÓ].
- B1 cao 18 mm so với mặt băng; B2 ở 48 mm, chỉnh lên được tới 58 mm. Mặt cảm biến nằm ngoài mép khung nhôm 2 mm. Pad in 3D bắt vào rãnh nhôm bằng 2 vít M5, trượt dọc được. [TK]
- Nên chỉnh tầm phát hiện khoảng 6–8 cm.

## 5. Cụm dập logo
- Động cơ bước 42×42×38 (M2), 1,8°/bước; dòng khoảng 1,5 A/pha [ƯT]. Driver TB6600, 9–42 VDC, đặt 1600 xung/vòng (vi bước 1/8).
- Bánh răng – thanh răng mô-đun 1,5; bánh răng 16 răng, gắn trực tiếp lên trục Ø5. Đường kính chia 24 mm; mỗi vòng đi π·1,5·16 = 75,4 mm; 0,0471 mm/xung. Số xung = hành trình / 75,4 × 1600.
- Hành trình dập tối đa 57,5 mm. Hành trình trong bảng trên đã gồm khoảng 3 mm nén lò xo.
- Tỳ lưng thanh răng: 2 vòng bi 3 × 8 × 4 mm, trục là ốc M3 xuyên suốt. Ép dấu: 4 lò xo nén Ø6 × 10 mm bù sai lệch chiều cao.
- Lý do bỏ vít me T8: thể tích nhựa phần chuyển động giảm từ khoảng 162 cm³ xuống khoảng 44 cm³, bỏ được trục trượt, ổ LM8UU, khớp nối. Nhược điểm: không tự hãm, mất điện có thể trôi xuống.
- Hai cột in 3D có 10 lỗ chờ M5 cách 12 mm → 7 nấc cao, nâng thêm 0–72 mm. Nấc 1 cho hộp cao khoảng 34–85 mm, nấc 7 cho khoảng 106–157 mm.
- Công tắc gốc SQ1: loại DM1 thân 12,8 × 5,8 × 6,5 mm, cần gạt thẳng ngắn, dùng chân C và NC. Tác động khi cụm dập cao hơn vị trí gốc khoảng 0,3–1,8 mm; còn cách tấm gắn động cơ 2 mm.
- Con dấu in bằng TPU, chữ "LOGO" là mẫu.

## 6. Tay gạt, dẫn hướng, máng
- Servo MG996R (M3) quay tay gạt khoảng 29°, gạt hộp sai chiều cao sang máng loại. Một tay gạt dùng cho cả hai loại hộp.
- Từ lúc mép trước hộp chạm tia cảm biến đến vị trí gạt, băng chạy thêm khoảng 104 mm. Thời gian = 104 mm / tốc độ băng; tốc độ băng [CHƯA CÓ], phải đo.
- Thanh dẫn hướng cố định nghiêng 38° đẩy hộp đã dập ra máng đạt, không cần động cơ. Hai máng dốc 32°, mỗi máng chứa khoảng 2 hộp.

## 7. Điện (bộ sơ đồ bản 5, file hinh/so_do_dien.pdf)
Tờ 1 sơ đồ khối; 2 mạch nguồn và dừng khẩn; 3 mạch động lực; 4 ngõ vào PLC; 5 ngõ ra PLC; 6 bố trí tủ và cánh tủ; 7 bảng I/O và cầu đấu; 8 danh sách dây; 9 danh mục thiết bị và tính nguồn.

- A1: PLC Siemens S7-1200 CPU 1214C DC/DC/DC, 6ES7214-1AG40-0XB0, 14 DI, 10 DQ, 2 AI.
- QF1: aptomat 2P CHINT NXB-63; mô hình ban đầu ghi C25, thiết kế chọn C10 để bảo vệ dây 1,5 mm².
- G1: nguồn tổ ong 220 VAC/24 VDC, chọn 6,5 A (150 W), kích thước 150 × 90 × 40 mm.
- Không có cầu chì nhánh. Phía 24 VDC dựa vào phần hạn dòng của G1; ngắn mạch một nhánh làm cả tủ mất 24 V. Dây 24 V và 0 V trong tủ 1,0 mm².
- KA1, KA2: relay MY2N 24 VDC, đế PYF08A. KA1 đóng băng tải; KA2 cắt động lực. KA2 là relay thường, không phải relay an toàn có chứng nhận.
- G2: XL4015 hạ 24 → 5 V cho servo, tụ C1 1000 µF/16 V. G3: XL4015 hạ 24 → 12 V cho động cơ băng tải M1 (DC giảm tốc Ø37, 12 V), nằm trong hộp in 3D cạnh động cơ.
- Âm của M1 và M3 lấy từ Vout− của mạch hạ áp, không nối thẳng 0 V, để giữ phần hạn dòng.
- R1–R3 2,2 kΩ 1/2 W nối tiếp PUL+, DIR+, ENA+: (24 − 1,2)/(2200 + 220) ≈ 9,4 mA, giả định driver có sẵn khoảng 220 Ω [ƯT].
- Mạch PWM servo: R4 3,9 kΩ, R5 1 kΩ, zener VZ1 5,1 V: 24 × 1/(3,9 + 1) ≈ 4,9 V.
- Diode V1, V2 1N4007 song song cuộn KA1, KA2; V3 1N5408 song song M1.
- Một cầu đấu X1 12 cọc bắt vít, đúng mô hình 3D: cọc 1–4 nối cầu +24 V (dây 100), cọc 5–10 nối cầu 0 V, cọc 11–12 dự phòng. Dây tín hiệu, động cơ và 220 V đấu thẳng vào thiết bị. PE gom ở vít nối đất trên vỏ tủ. Đánh số dây: 35 số dây; tra ở tờ 8.
- Nối đất: PE nối nguồn G1, PLC, vỏ tủ, cánh tủ; cầu XB1 nối 0 V với PE tại một điểm.

### Tính nguồn 24 VDC [ƯT]
PLC 0,5 A; cuộn relay và ngõ vào 0,1 A; TB6600 2,0 A; M1 1,0 A (1,8 A × 12 V / 0,9 / 24 V); servo 0,6 A (2,5 A × 5 V / 0,85 / 24 V); cảm biến 0,1 A. Tổng 4,3 A; nhân 1,25 ≈ 5,4 A → chọn 6,5 A. Phía 220 V: 150/(0,85 × 220) ≈ 0,8 A.

### Địa chỉ I/O
| Địa chỉ | Tag | Thiết bị | Mức |
|---|---|---|---|
| I0.0 | START | S1 xanh, NO | nhấn = 1 |
| I0.1 | STOP | S2 đỏ, NC | nhấn = 0 |
| I0.2 | EMG_OK | S3 nút nấm, NC | bình thường = 1, nhấn = 0 |
| I0.3 | CB_THAP | B1 | có hộp = 1 |
| I0.4 | CB_CAO | B2 | hộp cao = 1 |
| I0.5 | CB_DAP | B3 | có hộp dưới đầu dập = 1 |
| I0.6 | GOC_DAP | SQ1, NC | chạm gốc = 0 |
| I0.7 | DL_OK | dây 131 sau KA2 | động lực có điện = 1 |
| Q0.0 | DAP_PUL | TB6600 PUL+ | PTO1 xung |
| Q0.1 | DAP_DIR | TB6600 DIR+ | chiều |
| Q0.2 | SERVO_PWM | servo M3 | PWM 20 ms, 0,5–2,5 ms |
| Q0.3 | DAP_ENA | TB6600 ENA+ | 1 = nhả động cơ, 0 = giữ |
| Q0.4 | BANG_TAI | KA1 | 1 = chạy |
| Q0.5 | DONG_LUC | KA2 | 1 = cấp điện động lực |

### Dừng khẩn
Nút S3 cấp nguồn 3L+ của toàn bộ ngõ ra PLC. Nhấn S3 → 3L+ mất điện → mọi ngõ ra bằng 0 → KA2 nhả → TB6600, G2, G3 mất điện, không phụ thuộc chương trình. L+ vẫn có điện nên PLC và cảm biến vẫn chạy. Nhả S3 không được tự chạy lại: chương trình xóa Q0.5 khi I0.2 = 0 và chỉ bật lại khi nhấn START.

## 8. Thuật toán điều khiển (hai báo cáo và chương trình SCL dùng chung tên này)
Biến đặt từ HMI: `CHE_DO_TD` (1 = tự động, 0 = bằng tay), `CHON_HOP_CAO` (1 = hộp đạt là hộp cao, 0 = hộp đạt là hộp thấp). Giả thiết: mỗi lúc chỉ có một hộp trên băng.

| Trạng thái | Việc làm | Điều kiện chuyển |
|---|---|---|
| 0 DUNG | mọi ngõ ra tắt | START, I0.1 = 1, I0.2 = 1 → 10 |
| 10 CAP_DONG_LUC | Q0.5 = 1 | I0.7 = 1 → 20; quá 1 s → 90 |
| 20 VE_GOC | trục dập chạy lên chậm đến khi I0.6 = 0, lùi xuống 1–2 mm, lấy làm điểm 0; servo về vị trí nghỉ | xong → 30; quá thời gian → 90 |
| 30 CHO_HOP | Q0.4 = 1, chờ hộp; ghi nhận B2 trong suốt thời gian B1 = 1 | hộp rời B1 → 40 |
| 40 PHAN_LOAI | so B2 đã chốt với `CHON_HOP_CAO` | đúng → 50; sai → 70 |
| 50 DUA_DEN_DAP | băng chạy | B3 = 1 → dừng băng → 60; quá thời gian → 90 |
| 60 DAP_LOGO | đi xuống 1210 xung (thấp) hoặc 573 xung (cao), giữ 0,5 s, về 0, đếm hộp đạt, chạy băng đưa hộp ra | B3 = 0 → 30 |
| 70 DUA_DEN_GAT | băng chạy cho đủ T_GAT (104 mm, tính từ sườn lên của B1) rồi dừng | hết T_GAT → 80 |
| 80 GAT_HOP | servo quay 29°, giữ, về nghỉ, đếm hộp loại | xong → 30 |
| 90 LOI | tắt băng và động lực, báo lỗi lên HMI | xử lý xong, nhấn START → 10 |

Từ mọi trạng thái: I0.2 = 0 → xóa Q0.5, Q0.4, dừng trục, về 0. Nhấn STOP (I0.1 = 0) → dừng băng và trục, về 0.
T_GAT, góc/độ rộng xung servo, tốc độ trục: thông số chỉnh khi chạy thử, đặt làm biến, giá trị [CHƯA CÓ].

## 9. Hình có sẵn (trong BaoCao/hinh, dùng `\includegraphics[width=...]{ten}`)
tong_the, nhin_tren (bản v3, chỉ dùng để minh họa bố cục), cum_dap_truoc, cum_dap_sau, cong_tac_goc, mat_cat_vong_bi, tay_gat (bản v3: cụm dập trong hình là kiểu vít me cũ, cột nhôm cũ), thanh_dan_huong (bản v3), hop_ha_ap, trong_tu_3d (tủ bản đầu: chưa có G2, E1). Nêu rõ trong chú thích nếu hình là phiên bản cũ. Sơ đồ điện chèn bằng `\bangve{số tờ}{chú thích}{fig:nhan}`.
