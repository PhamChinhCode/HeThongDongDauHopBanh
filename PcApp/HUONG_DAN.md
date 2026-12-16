# Hướng dẫn nạp PLC và chạy phần mềm điều khiển trên máy tính

Hệ thống gồm hai phần:
- **Chương trình PLC:** viết bằng SCL, nằm ở `PLC/DongDauHopBanh.scl`.
- **Phần mềm WinForms viết bằng C#:** nằm ở `PcApp/DieuKhienDongDau`. Phần mềm này thay cho màn hình HMI, kết nối với PLC qua Ethernet bằng thư viện S7.Net.

## 1. Cấu hình trong TIA Portal V16

1. **Đặt địa chỉ IP cho PLC:** Device configuration → PROFINET interface → IP `192.168.0.1`, mask `255.255.255.0`.
2. **Cho phép phần mềm ngoài đọc ghi dữ liệu:** Properties → Protection & Security → Connection mechanisms → tick "Permit access with PUT/GET communication from remote partner".
3. **Bộ phát xung Pulse_1 và trục dập:** tạo Technology object `Truc_Dap` kiểu TO_PositioningAxis, khai báo như sau:
   - PTO "Pulse A and direction B", xung ra Q0.0, chiều ra Q0.1.
   - Đơn vị mm; 1600 xung/vòng; 75,4 mm/vòng.
   - Chiều dương là trục dập đi xuống.
   - Giới hạn mềm từ -2 mm đến 57,5 mm.
   - Dynamics: tốc độ khởi động/dừng 2 mm/s (phải nhỏ hơn V_VE_GOC, nếu không trục báo lỗi khi về gốc); gia tốc và giảm tốc 200 mm/s²; Emergency stop 1000 mm/s².
4. **Bộ phát xung Pulse_2:** bật chế độ PWM, chu kỳ 20 ms, định dạng độ rộng xung là phần vạn, ngõ ra Q0.2, độ rộng ban đầu 750. Xem địa chỉ ngõ ra mà TIA cấp cho Pulse_2; nếu khác `QW1002` thì sửa dòng cuối của OB1 trong file .scl.
5. **Nạp chương trình:** vào External source files → Add new external file → chọn `DongDauHopBanh.scl`. Sau đó nhấp phải vào file → Generate blocks from source. Khối Main (OB1) có sẵn sẽ bị ghi đè.
6. **Đặt số khối:** nhấp phải vào khối → Properties → General → Number, chọn Manual. Đặt `DB_PC` = **10**, `DB_THONG_SO` = **11**. Nếu dùng số khác thì sửa lại ở tab "Cài đặt kết nối" của phần mềm.
7. Compile, rồi nạp (Download) xuống PLC.

## 2. Nối mạng

Nối cáp mạng từ máy tính tới cổng PROFINET của PLC, nối thẳng hoặc qua switch. Đặt IP tĩnh cho card mạng của máy tính, ví dụ `192.168.0.10`, mask `255.255.255.0`. Kiểm tra bằng lệnh:

```powershell
ping 192.168.0.1
```

## 3. Chạy phần mềm

Cần .NET 8. Chạy thẳng từ mã nguồn:

```powershell
dotnet run -c Release --project "D:\DoAnHocTap\Do An Va Bao Cao\2026\HeThongDongDauHopBanh\PcApp\DieuKhienDongDau"
```

Hoặc build ra file .exe để chép sang máy khác:

```powershell
dotnet publish "D:\DoAnHocTap\Do An Va Bao Cao\2026\HeThongDongDauHopBanh\PcApp\DieuKhienDongDau" -c Release -r win-x64 --self-contained -o "D:\DoAnHocTap\Do An Va Bao Cao\2026\HeThongDongDauHopBanh\PcApp\XuatBan"
```

Nhập IP của PLC rồi nhấn **Kết nối**. Thông số kết nối được lưu trong file `appsettings.json` cạnh file chạy. Nhật ký được ghi trong thư mục `NhatKy` cạnh file chạy, mỗi ngày một file CSV.

## 4. Các khu vực trên giao diện

| Khu vực | Nội dung |
|---|---|
| Sơ đồ dây chuyền | Hình băng tải: đèn cảm biến B1, B2, B3 và công tắc gốc SQ1; vị trí đầu dập; tay gạt; băng tải chạy hay dừng. Vị trí hộp chỉ là ước đoán theo trạng thái máy. |
| Trình tự hoạt động | 11 trạng thái của chương trình; ô đang tô màu là trạng thái hiện tại. |
| Trạng thái máy | Tên trạng thái, bước, mã lỗi kèm lời giải thích. |
| Điều khiển | START, STOP; chọn chế độ tự động hay bằng tay; chọn hộp cao hay hộp thấp là hộp đạt. |
| Sản lượng | Số hộp đạt, số hộp loại; PLC vẫn giữ các số này khi mất điện. |
| Trục dập | Vị trí trục (mm), đèn báo đã có điểm gốc, đèn báo đang chạm SQ1. |
| Tab Bằng tay | Nhấn giữ để chạy, nhả là dừng. Chỉ bấm được khi máy ở trạng thái 100. |
| Tab Thông số | Đọc và ghi các thông số chỉnh khi chạy thử. Ô màu vàng là giá trị đã sửa nhưng chưa ghi. |
| Tab Tín hiệu I/O | Đèn báo 8 ngõ vào và 6 ngõ ra. |
| Tab Nhật ký | Kết nối, lệnh, đổi trạng thái, lỗi. |

## 5. An toàn khi điều khiển từ máy tính

- **Dừng khẩn và STOP trên tủ vẫn có tác dụng như cũ.** Nút dừng khẩn là tiếp điểm thường mở báo về I0.2; PLC cắt KA2 khi nhấn. Dừng khẩn vì vậy phụ thuộc PLC, không phụ thuộc phần mềm máy tính.
- **Mất kết nối:** máy tính và PLC mỗi bên gửi một "tín hiệu sống" để bên kia biết kết nối còn hay đã mất. Nếu PLC không nhận được tín hiệu sống của máy tính quá 1 giây:
  - PLC tự hủy mọi lệnh chạy tay.
  - Chế độ tự động vẫn **chạy bình thường**.
- **Muốn dừng khi mất kết nối:** dùng nút STOP hoặc nút dừng khẩn trên tủ.
- **Lần đầu chạy thử:** để tay gần nút dừng khẩn. Thử chế độ bằng tay trước, kiểm tra chiều trục dập và góc servo, rồi mới chạy tự động.

## 6. Bảng địa chỉ trao đổi (phải khớp giữa `DongDauHopBanh.scl` và `Plc/PlcMap.cs`)

**DB_PC (DB10, 20 byte):**
- 0.0 START, 0.1 STOP, 0.2 chạy tay băng tải, 0.3 trục xuống, 0.4 trục lên, 0.5 tay gạt, 0.6 xóa bộ đếm
- Byte 2: tín hiệu sống của máy tính; byte 4: tín hiệu sống của PLC
- Byte 6: trạng thái; byte 8: bước; byte 10: mã lỗi
- Byte 12: vị trí trục (Real)
- Byte 16: ảnh IB0; byte 17: ảnh QB0
- 18.0 PLC đang nhận được lệnh từ máy tính, 18.1 đã có điểm gốc, 18.2 hộp gần nhất là hộp cao

**DB_THONG_SO (DB11, 62 byte, giữ khi mất điện):**
- 0.0 chế độ tự động, 0.1 hộp đạt là hộp cao
- Byte 2–24: các thông số Real (hành trình, tốc độ)
- Byte 26–42: các thông số thời gian (Time, tính bằng ms)
- Byte 46 và 48: độ rộng xung servo ở vị trí nghỉ và vị trí gạt (µs)
- Byte 50: số hộp đạt; byte 54: số hộp loại
- Byte 58: `T_TRE_DAP`, trễ từ lúc hộp rời B3 đến lúc dừng băng và dập (Time, ms)

Nếu thêm hoặc bớt biến trong DB, phải sửa cả hai file cho khớp.
