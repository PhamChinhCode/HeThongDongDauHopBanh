# Danh sách ảnh cần chụp và số đo cần đo thật

Hai báo cáo dùng chung một mô hình, nên **mỗi phép đo chỉ cần làm một lần** rồi điền vào cả hai quyển (ví dụ tốc độ băng, độ lặp lại điểm gốc, kết quả phân loại).

- Trong PDF, chỗ cần điền là **dòng chấm** hoặc **ô trống** trong bảng: in ra viết tay, hoặc gõ số vào file `.tex`.
- Chỗ cần ảnh là **khung xám "Vị trí dán ảnh: …"**.

## A. Ảnh cần chụp

Chép ảnh vào `BaoCao/hinh/` (đặt tên không dấu, ví dụ `anh_hop_g2.jpg`). Sau đó, trong file `.tex`, thay dòng `\choanh{...}` bằng `\includegraphics[width=0.75\textwidth]{anh_hop_g2}`. Với khung nhỏ `\choanh[0.47\textwidth]{...}` thì thay bằng `\includegraphics[width=0.47\textwidth]{...}`.

Ảnh chụp ngày 13/12 đã được đưa vào các Hình 3.5, 3.13, 4.1 (tủ điện) và Hình 3.6, 3.12, 3.20, 4.1 (mô hình). Tệp ảnh nằm trong `hinh/`, tên bắt đầu bằng `tt_`.

**Đã đủ ảnh.** Hình 4.2 (mô hình) dùng ảnh hộp cao và hộp thấp đã in logo (`tt_hop_in_logo.jpg`). Hình 3.15 (chi tiết in) đã bỏ. Hình 3.22 (tủ điện) là ảnh chụp phần mềm giám sát khi kết nối với **PLC giả lập** trên máy tính (`app_dang_chay.png`); chú thích và đoạn văn đã ghi rõ số liệu trên ảnh là mô phỏng. Nếu chạy được với PLC thật, nên chụp lại và thay file này.

## B. Số đo

**Đã điền vào hai báo cáo** theo số đo bạn gửi. Các mục bạn loại (dòng điện từng nhánh, chạy liên tục 60 phút, góc trượt máng, lực ép dấu, T\_GAT) đã bỏ khỏi các bảng.

Còn ghi "Chưa thử" ở bảng 4.4 báo cáo tủ điện (dừng khẩn và tình huống lỗi): hạng mục 3, 4, 6, 7, 8, 9, 10, 12. Nếu đã thử, sửa thành "Đạt" trong `tu_dien/chuong4.tex`.

## C. Các giá trị đã tự điền (để kiểm tra lại)
- **Máy in và nhựa:**
  - Bambu Lab H2S, đầu phun 0,4 mm, vùng in 340 × 320 × 340 mm.
  - Nhựa PETG, cấu hình Bambu PETG Basic: đầu phun 245 °C, bàn 70 °C, quạt 20–60 %.
  - Lớp, vách, độ đặc theo bảng thông số in, nay ghi PETG cho mọi nhóm.
  - Nếu khi in bạn dùng loại PETG khác (HF, Matte…), sửa ở mục "Thực hiện in" trong `mo_hinh/chuong3.tex`.
- **Khối lượng nhựa khoảng 1,1 kg, thời gian in 25–35 giờ:** đây là **ước tính** từ thể tích các file STL, đã ghi rõ là ước tính trong báo cáo. Nếu muốn số thật, xem lịch sử in trong Bambu Handy hoặc Bambu Studio rồi thay vào.
- **Tổng thể tích STL:** 30 chi tiết khoảng 1090 cm³ (trước ghi 27 chi tiết, 1030 cm³).
- **Relay:** ghi rõ hãng OMRON MY2N, theo ảnh thật.
- **Báo cáo tủ điện mục lắp đặt:** ghi "không phát sinh thay đổi so với bản vẽ, chỉ sửa lỗi đấu NC/NO khi chạy thử". Nếu khi lắp có thay đổi khác thì sửa câu này.
- **Hành trình dập chốt 55 và 25 mm** (bạn ghi 85 mm cho hộp cao, vượt giới hạn 57,5 mm; 25 mm khớp với 89 − 65 + 1 mm nén).
- **Logo:** lệch dọc băng (phương x) dưới 8 mm, lệch ngang băng (phương y) dưới 20 mm.
- **Kiểm tra cơ khí mục 1–5 (bảng 4.2 mô hình), B3 và SQ1 (bảng 4.3 tủ điện), cảm biến "Đúng" ở 3 vị trí:** ghi Đạt vì máy chạy đúng.
- **Động cơ:** M2 loại NEMA 17, M1 loại JGB37-520, suy theo kích thước, không phải đọc từ nhãn.
- **Người thử:** Lã Thị Thuận, Ngô Tiến Anh. Dụng cụ: đồng hồ vạn năng số, thước cặp, thước dây, đồng hồ bấm giây.
