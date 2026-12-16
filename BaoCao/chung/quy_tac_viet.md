> **ĐỌC TRƯỚC: chung/cap_nhat_lan3.md (16/12/2026), rồi chung/cap_nhat_lan2.md (09/12/2026); cả hai ưu tiên hơn file này.**

# Quy tắc viết chung cho mọi agent
- Đọc trước: `chung/so_lieu.md` (nguồn số liệu duy nhất), `chung/cau_hinh.tex` (gói và lệnh có sẵn), đề cương của báo cáo mình viết. Xem hình trước khi mô tả hình.
- Chỉ sửa file được giao. Không sửa `chung/`, `hinh/`, file của agent khác. Không git, không cài phần mềm, không tải file.
- Không bịa: kết quả thử nghiệm, số đo, ảnh thi công, giá tiền, tên mã hàng, trích dẫn. Chỗ thiếu dùng `\canbosung{mô tả rõ cần gì}`. Số ước tính phải ghi rõ là ước tính.
- Tài liệu tham khảo: chỉ ghi tài liệu đã tìm thấy thật (WebSearch) hoặc có trong dự án, kèm URL. Không chép nguyên văn nguồn; tự diễn đạt.
- Văn phong: tiếng Việt báo cáo kỹ thuật, câu ngắn, rõ, xưng "nhóm" hoặc "em" không dùng; dùng câu không chủ ngữ hoặc "đồ án". Số thập phân dùng dấu phẩy (trong math: 75{,}4). Giải thích lý do chọn, không viết lan man cho dài.
- LaTeX: XeLaTeX, lớp scrreprt, mã UTF-8. Không thêm gói mới. Thoát ký tự `_ % & #` trong văn bản (dùng `\texttt{CB\_THAP}`). Ký hiệu như → ≈ × Ω µ − ≥ đưa vào math hoặc lệnh, không gõ ký tự Unicode trực tiếp. Bảng rộng dùng tabularx với cột Y; bảng dài dùng longtable. Mỗi hình, bảng có \caption, \label và được nhắc bằng \ref trong bài.
- Nhãn: `fig:`, `tab:`, `eq:`, `sec:`, `lst:`. Nhãn phải có thật khi \ref.
- Hai báo cáo của hai sinh viên khác nhau: không chép câu chữ của nhau.

# THAY ĐỔI THEO YÊU CẦU MỚI CỦA NGƯỜI DÙNG (ưu tiên hơn mọi phần ở trên)
1. **Lập trình để trống.** Chưa có code PLC và HMI. Không viết chương trình, SCL, ladder, màn hình HMI. Chỗ theo đề cương cần có thì giữ tiêu đề mục và đúng một dòng `\canbosung{...}`. Không có phụ lục chương trình. Không \input chuong3_plc, phu_luc_plc. Quy trình làm việc của mô hình và lưu đồ công nghệ vẫn được mô tả (đó là yêu cầu thiết kế, không phải code); bảng địa chỉ I/O vẫn giữ.
2. **Bản vẽ điện trong báo cáo là bản vẽ kỹ thuật CAD 2D**, khổ A3, khung tên, nét đen trắng (file `hinh/ban_ve.pdf`, đang được vẽ riêng). Gọi bằng `\bangve{số tờ}{chú thích}{fig:nhan}`. Số tờ: 1 sơ đồ khối; 2 mạch nguồn và dừng khẩn; 3 mạch động lực; 4 ngõ vào PLC; 5 ngõ ra PLC; 6 bố trí thiết bị trong tủ và mặt cánh tủ; 7 cầu đấu X1 và dây ra ngoài. Nội dung điện giống hệt `so_do_dien.pdf`. Không chèn tờ 7, 8, 9 của so_do_dien.pdf; bảng I/O, danh sách dây, danh mục thiết bị, tính nguồn viết thành bảng LaTeX.
3. **Định dạng theo báo cáo mẫu của trường**: tiêu đề chương "CHƯƠNG 1. TÊN IN HOA" căn giữa (lệnh \chapter tự thêm chữ CHƯƠNG, bạn gõ tên chương bằng CHỮ IN HOA); mục 1.1 đậm, 1.1.1 đậm nghiêng, không dùng \subsubsection có số. Chú thích bảng đặt TRÊN bảng, chú thích hình đặt DƯỚI hình. Phần đầu gồm: nhận xét của giáo viên hướng dẫn (lệnh \trangnhanxet có sẵn), LỜI CẢM ƠN (không có lời cam đoan); sau mục lục và danh mục là LỜI MỞ ĐẦU. Mỗi chương kết thúc bằng mục "Kết luận chương N". Cuối cùng KẾT LUẬN VÀ KIẾN NGHỊ, TÀI LIỆU THAM KHẢO, PHỤ LỤC. Lời cảm ơn xưng "em"; phần nội dung không chủ ngữ hoặc "đồ án".
4. Tách file: `mo_dau.tex` chỉ chứa \trangnhanxet và lời cảm ơn (dùng `\phandau{LỜI CẢM ƠN}`); file mới `loi_mo_dau.tex` chứa `\chuongkhongso{LỜI MỞ ĐẦU}`; file mới `viet_tat.tex` chứa `\phandau{DANH MỤC TỪ VIẾT TẮT}` và bảng. Kết luận và tài liệu tham khảo: `\chuongkhongso{KẾT LUẬN VÀ KIẾN NGHỊ}`; tài liệu dùng môi trường thebibliography.
5. `chung/cau_hinh.tex` đã đổi, đọc lại. Bảng: kẻ đủ ô (`|c|Y|`, `\hline`), dòng tiêu đề dùng `\dongdau` rồi chữ đậm; không dùng \toprule. Mục liệt kê dùng itemize (gạch đầu dòng). Ký tên dưới lời cảm ơn dùng `\kyten{Họ tên}`.
6. `phu_luc.tex`: `\chuongkhongso{PHỤ LỤC}` rồi `\addsec{Phụ lục 1. ...}`, không dùng \appendix. Bảng trong phụ lục đánh số PL.1, PL.2 bằng cách đặt ở đầu file: `\renewcommand{\thetable}{PL.\arabic{table}}\setcounter{table}{0}`.
7. Không dùng listings (đã bỏ gói).
