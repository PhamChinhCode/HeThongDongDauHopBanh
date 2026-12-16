> **ĐỌC TRƯỚC: `cap_nhat_lan3.md` (16/12/2026) ưu tiên hơn file này: tiếp điểm NO, T_GAT, B3, T_TRE_DAP.**

# CẬP NHẬT LẦN 2 (09/12/2026), ưu tiên cao hơn mọi file khác trong `chung/`

Đọc file này trước `quy_tac_viet.md` và `so_lieu.md`. Chỗ nào mâu thuẫn thì theo file này.

## A. Các quy tắc cũ bị bãi bỏ
- **Bỏ quy tắc 1 và 7 trong `quy_tac_viet.md`.** Chương trình PLC và phần mềm giám sát đã làm xong và đã nạp, chạy trên PLC thật. Phải viết đầy đủ.
- **Mã nguồn.** Dùng gói `fvextra` (đã nạp trong `cau_hinh.tex`, có ngắt dòng dài):
  - Toàn bộ chương trình: `\VerbatimInput{chung/DongDauHopBanh.scl}`. Bản này là bản sao của `PLC/DongDauHopBanh.scl`.
  - Trích một đoạn: `\VerbatimInput[firstline=a,lastline=b]{chung/DongDauHopBanh.scl}`. Số dòng phải xem trong file.
  - Đoạn ngắn tự gõ: môi trường `Verbatim`.
  - Không dùng `listings`.
  - Đoạn trích có thể đặt trong figure với `\caption`, nhãn `lst:`.
- **Phần đầu và bìa** đã được sửa theo bản Word của trường, đã làm xong trong `cau_hinh.tex` và `bao_cao_*.tex`:
  - Hai trang bìa sinh ra bằng một lệnh `\bia{TÊN ĐỀ TÀI}{Họ tên}` (bìa chính và bìa phụ có logo, ô ảnh 3x4), theo mẫu bìa của file Word "Bao cao tu dien - Thiet ke tu dieu khien PLC S7-1200.docx".
  - Không có trang lời cam đoan (đã bỏ theo bản Word).
  - Lời cảm ơn.
  - Danh mục viết tắt, mục lục, danh mục bảng, danh mục hình.
  - PHẦN MỞ ĐẦU.
  - Các chương.
  - Kết luận, tài liệu tham khảo, phụ lục.
  - `\trangnhanxet` ở cuối quyển.

## B. Nội dung sinh viên đã thêm trong bản Word (phải đưa vào LaTeX)
File văn bản trích từ Word (đọc để biết câu chữ):
- `C:\Users\phamv\AppData\Local\Temp\claude\s\116618333928\scratchpad\Lã_Thị_Thuận.txt` (tủ điện)
- `C:\Users\phamv\AppData\Local\Temp\claude\s\116618333928\scratchpad\Ngô_Tiến_Anh.txt` (mô hình)

Bản Word chỉ có phần đầu, chương 1, 2 và tài liệu tham khảo. Đó là bản sinh viên đã sửa: câu chữ trong Word được ưu tiên hơn bản .tex cũ ở các mục tương ứng.

Ảnh mới, đã chép vào `hinh/`:

| File | Nội dung | Dùng cho |
|---|---|---|
| `thuc_te_jelly_belly.jpg` | Băng tải nhà máy kẹo Jelly Belly (nguồn: Wikimedia Commons, Grendelkhan, CC BY-SA 3.0) | tủ điện, Hình 1.2 |
| `thuc_te_can_kiem_tra.jpg` | Máy cân kiểm tra động có trạm loại bỏ (Wikimedia Commons, Svanduzen, CC BY-SA 3.0) | tủ điện, Hình 1.3 |
| `thuc_te_kho_bang_tai.jpg` | Băng tải chia thùng trong kho tự động (Wikimedia Commons, Gavin Blue, CC BY-SA 4.0) | mô hình, Hình 1.2 |
| `thuc_te_in_tampon.jpg` | Máy in tampon in nhãn hiệu (Wikimedia Commons, Swoolverton, CC BY 3.0) | mô hình, Hình 1.3 |
| `anh_plc.jpg` | ẢNH THẬT: CPU 1214C DC/DC/DC trong tủ, tem ghi 214-1AG40-0XB0 | tủ điện |
| `anh_aptomat.jpg` | ẢNH THẬT: aptomat CHINT NXB-63 C10 2 cực, nhãn 400 V~, 6000 A | tủ điện |
| `anh_relay.jpg` | ẢNH THẬT: relay OMRON MY2N có đèn báo, trên đế | tủ điện |
| `anh_cam_bien.jpg` | ẢNH THẬT: cảm biến M18 vỏ vàng trên pad ở mép băng | cả hai |
| `anh_dong_co_buoc.jpg` | ẢNH THẬT: động cơ bước M2 và bánh răng, thanh răng trên mô hình | mô hình |
| `anh_tb6600.jpg` | Ảnh tham khảo driver TB6600 (DFRobot) | cả hai |
| `anh_mg996r.jpg` | Ảnh tham khảo servo MG996R (Tower Pro) | cả hai |
| `anh_xl4015.jpg` | Ảnh tham khảo mô-đun XL4015 (Wikimedia Commons, Retired electrician, CC0) | tủ điện |
| `app_tong_quan.png`, `app_thong_so.png`, `app_io.png`, `app_nhat_ky.png`, `app_ket_noi.png` | Ảnh chụp thật phần mềm giám sát C#, **lúc chưa kết nối PLC** (các ô trống, ghi "Chưa có dữ liệu từ PLC"). Chú thích phải nói rõ điều này. Ảnh khi đang chạy: `\canbosung` | tủ điện |

Ảnh dạng "tham khảo" ghi nguồn trong chú thích, giống bản Word. Tài liệu tham khảo mới trong bản Word phải đưa vào `tai_lieu.tex`: DFRobot DRI0043, Tower Pro MG996R, Phipps E3F-DS30P1, MEAN WELL S-150, Bambu PLA TDS, ISO 13850:2015, và các mục khác có trong Word.

## C. G2 và E1 chuyển ra mô hình (không còn trong tủ điện)
- **G2** là mạch hạ áp XL4015 24 → 5 V cho servo, kèm tụ C1 1000 µF/16 V.
- **E1** là mạch chia áp tín hiệu servo: R4 3,9 kΩ, R5 1 kΩ, zener VZ1 5,1 V.
- Cả G2 và E1 lắp trên đế mô hình, cạnh servo M3 ở cụm tay gạt, trong một hộp nhỏ in 3D. Cách làm giống G3 nằm cạnh động cơ băng tải. Vị trí và cách cố định thực tế: `\canbosung`.
- **R1, R2, R3** (2,2 kΩ, nối tiếp PUL+, DIR+, ENA+) vẫn ở trong tủ. Chúng hàn hoặc kẹp trực tiếp tại cầu đấu tín hiệu của driver A2, không còn bo E1.
- **Dây thay đổi:**
  - Dây 131 (KA2-8): đi ra ngoài tủ tới G2 Vin+ trên mô hình. Trong tủ vẫn về KA1-9 và I0.7.
  - Dây 302 (Q0.2): đi ra ngoài tủ tới R4 của E1 trên mô hình.
  - Dây 312, 150, 151 (E1, G2 → servo): nằm hoàn toàn trên mô hình, ngắn.
- **Cầu đấu X1:**
  - Cọc 9 và 10 chuyển từ hàng trên (trong tủ) xuống hàng dưới (ra ngoài): X1:9 → G2 Vin−, X1:10 → E1 (R5, VZ1).
  - Hàng trên của cọc 9, 10 để trống, dự phòng.
- **Hệ quả cần sửa trong báo cáo:**
  - Bố trí tủ: bỏ G2 và E1 ở khoảng trống dưới G1; chỗ này để trống, dự phòng.
  - Tổn hao nhiệt trong tủ: bỏ phần tổn hao của G2, phải tính lại tổng.
  - Sụt áp: tuyến 5 V tới servo nay rất ngắn, hết là điểm yếu. Tuyến dài ra mô hình là 24 V/0,6 A tới G2.
  - Danh mục thiết bị trong tủ: G2, E1 sang nhóm "thiết bị lắp trên mô hình".
  - Báo cáo mô hình: hộp mạch cho G2 và E1 nằm ở cụm tay gạt.
- Bản vẽ `hinh/ban_ve.pdf` đang được vẽ lại theo mục này. Số tờ, số trang và nhãn giữ nguyên.

## D. Chương trình PLC (đã có, đã chạy thật)
- **File:** `PLC/DongDauHopBanh.scl` (bản sao `chung/DongDauHopBanh.scl`, 501 dòng). Viết bằng SCL, nhập vào TIA Portal V16 bằng External source.
- **Khối:**
  - `DB_PC` (DB10, trao đổi với máy tính, 20 byte).
  - `DB_THONG_SO` (DB11, thông số chỉnh và bộ đếm, giữ khi mất điện, 58 byte).
  - `FB_DongDau` (FB12, toàn bộ máy trạng thái).
  - `iDB_DongDau` (DB4, instance).
  - `Main` OB1 gọi FB và đưa ngõ ra PWM vào `QW1002`.
  - Đọc file để biết địa chỉ từng biến, đã chú thích trong code.
- **Technology object `Truc_Dap`** (TO_PositioningAxis, DB1). Cấu hình đã chạy thật:
  - PTO Pulse_1 kiểu "Pulse A and direction B", Q0.0 xung, Q0.1 chiều.
  - Đơn vị mm, 1600 xung/vòng, 75,4 mm/vòng. Chiều dương là đi xuống.
  - Giới hạn mềm −2 đến 57,5 mm; không dùng công tắc hành trình phần cứng.
  - Vận tốc lớn nhất 40 mm/s; tốc độ khởi động/dừng 2 mm/s.
  - Gia tốc và giảm tốc 200 mm/s²; dừng khẩn 1000 mm/s².
  - Pulse_2 kiểu PWM, chu kỳ 20 ms, độ rộng tính bằng phần vạn, ngõ ra Q0.2, giá trị ban đầu 750.
- **Lệnh Motion Control dùng trong FB:**
  - MC_Power, MC_Reset.
  - MC_MoveVelocity (về gốc chậm đi lên), MC_Halt.
  - MC_MoveRelative (lùi `KHOANG_LUI_GOC` = 1,5 mm sau khi rời SQ1).
  - MC_Home Mode 0 (đặt vị trí hiện tại = 0).
  - MC_MoveAbsolute (xuống, lên), MC_MoveJog (chạy tay).
- **Các trạng thái:** như `so_lieu.md` mục 8, thêm trạng thái 100 BANG_TAY (chế độ bằng tay từ máy tính).
- **Mã lỗi** (`DB_PC.MA_LOI`):
  - 1: mất điện động lực, KA2 không hút hoặc I0.7 không lên trong 1 s.
  - 2: về gốc quá `T_VE_GOC` = 20 s.
  - 3: hộp không tới đầu dập trong `T_DEN_DAP` = 10 s.
  - 4: trục dập báo lỗi.
  - 5: SQ1 không nhả.
  - 6: hộp không rời đầu dập.
  - 9: nhấn dừng khẩn.
- **Biến chẩn đoán** `loiTrucKhoi` và `loiTrucId` giữ lại khối MC báo lỗi đầu tiên và ErrorID của nó. Biến này được thêm khi chạy thử để tìm lỗi 4.
- **Giá trị thông số mặc định** trong DB11:
  - Hành trình thấp 57,0 mm, cao 27,0 mm, giới hạn chạy tay 57,5 mm.
  - V_DAP 20 mm/s, V_VE_GOC 5 mm/s.
  - T_GIU_DAP 500 ms, T_GAT 2 s [chưa chỉnh], T_GIU_GAT 500 ms.
  - Servo nghỉ 1500 µs, servo gạt 1820 µs [chưa chỉnh].
- **Mất kết nối với máy tính** (tín hiệu sống `PC_SONG` đứng yên quá 1 s):
  - PLC hủy lệnh chạy tay và lệnh START/STOP từ máy tính.
  - Chế độ tự động chạy tiếp theo chế độ và loại hộp đạt đã lưu trong DB11, vì DB11 giữ khi mất điện. Mặc định là tự động, dập hộp thấp.
  - Nút cứng trên tủ vẫn có tác dụng.
- **Tiếp điểm:** STOP, dừng khẩn và SQ1 dùng tiếp điểm NC đúng như bản vẽ. Chương trình đọc thẳng I0.1, I0.2, I0.6, không đảo.

## E. Phần mềm giám sát (chỉ đưa vào báo cáo TỦ ĐIỆN; báo cáo mô hình chỉ nhắc 1–2 câu)
- **Mã nguồn:** `PcApp/DieuKhienDongDau` (C#, .NET 8, WinForms).
- **Kết nối:** thư viện S7.Net qua Ethernet tới IP 192.168.0.1, đọc ghi DB10 và DB11. CPU phải bật "Permit access with PUT/GET".
- **Hướng dẫn và bảng địa chỉ:** `PcApp/HUONG_DAN.md` (đọc kỹ).
- **Các khu vực trên giao diện:**
  - Sơ đồ dây chuyền động.
  - Trình tự 11 trạng thái.
  - Trạng thái máy, mã lỗi kèm lời giải thích.
  - START, STOP; chọn tự động hoặc bằng tay; chọn hộp đạt cao hoặc thấp.
  - Sản lượng đạt và loại, xóa bộ đếm.
  - Vị trí trục dập.
  - Các tab: Bằng tay (nhấn giữ để chạy), Thông số (đọc và ghi DB11), Tín hiệu I/O, Nhật ký (CSV mỗi ngày), Cài đặt kết nối.
- **Tín hiệu sống hai chiều:** byte 2 là của máy tính, byte 4 là của PLC.
- **An toàn:** phần mềm không thay nút dừng khẩn.
- Nếu cần chi tiết thì đọc mã trong `PcApp/DieuKhienDongDau/Plc/*.cs` và `Ui/MainForm.cs`.

## F. Kết quả chạy thử THẬT ngày 07/12/2026 (được viết là kết quả thật)
1. **Nạp chương trình.** Chương trình được nhập vào TIA Portal V16 và nạp xuống CPU 1214C qua cáp mạng. Đặt số khối DB10, DB11 bằng tay. Đổi IP CPU sang 192.168.0.1. Phần mềm giám sát kết nối được, đèn "PLC nhận lệnh từ máy tính" sáng.
2. **Đấu dây khác bản vẽ.** Lần thử đầu, nút STOP, nút dừng khẩn và SQ1 bị đấu vào tiếp điểm NO thay vì NC như bản vẽ, nên máy luôn hiểu là đang nhấn STOP, dừng khẩn hoặc chạm gốc. Cách xử lý: đấu lại theo bản vẽ (NC). Bài học: kiểm tra nguội phải đo trạng thái ngõ vào khi chưa nhấn nút.
3. **Lỗi 4 khi về gốc.** Biến chẩn đoán cho thấy khối MC_MoveRelative báo ErrorID 16#8402, tức vận tốc không hợp lệ. Nguyên nhân: tốc độ khởi động/dừng của trục đặt 10 mm/s, lớn hơn V_VE_GOC = 5 mm/s. Cách sửa: giảm còn 2 mm/s. Thay đổi cấu hình trục chỉ có hiệu lực sau khi khởi động lại CPU (STOP → RUN).
4. **Trục chạy ngược chiều.** Trục dập đi xuống khi lệnh đi lên. Cách sửa: bỏ chọn "Invert direction signal" trong cấu hình trục. Thay đổi này phải nạp khi CPU ở STOP.
5. **Trục đi thiếu quãng đường.** Lệnh khoảng 100 mm nhưng trục chỉ đi khoảng 20 mm, chạy chậm đều. Nguyên nhân: công tắc vi bước trên TB6600 đặt khác 1600 xung/vòng, không khớp với cấu hình trục. Cách sửa: đặt lại công tắc về 1600 xung/vòng (S1 OFF, S2 ON, S3 OFF).
6. **Kết quả sau hiệu chỉnh.** Trục về gốc đúng trình tự: đi lên tới SQ1, dừng, lùi 1,5 mm, lấy điểm 0. **Cơ cấu dập chạy được.**
7. **Chưa đo, giữ `\canbosung`:** tỉ lệ phân loại đúng, thời gian chu kỳ, dòng điện, nhiệt độ tủ, tốc độ băng, góc servo đã chỉnh, chạy liên tục 60 phút.

## G. Số trang
- Mỗi báo cáo, tính cả bìa và phụ lục, phải từ **80 đến 100 trang PDF**. Hiện mỗi bản 81 trang trước khi thêm.
- Nếu vượt 100 trang:
  - Rút gọn câu chữ lặp.
  - Đặt toàn bộ mã nguồn ở phụ lục cỡ chữ `\scriptsize` (`\VerbatimInput[fontsize=\scriptsize]{...}`).
  - Không cắt các mục mà đề cương yêu cầu.
- Biên dịch để kiểm tra:
  - Lệnh: `bash "C:/Users/phamv/AppData/Local/Temp/claude/s/116618333928/scratchpad/build.sh" bao_cao_tu_dien` (hoặc `bao_cao_mo_hinh`).
  - Lệnh này chép thư mục BaoCao sang bản build riêng rồi chạy tectonic.
  - Xem số trang bằng pymupdf.
