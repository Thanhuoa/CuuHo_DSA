# Nghiệm thu V2.2 – ứng viên bàn giao

- PASS `python Scripts/verify_static.py`: hợp đồng SHA-256 e8d9d33102f5f94d603061b8d1a6960b832b5bf014b1ed792581d8f661d45730; XML và tham chiếu; 4 project chính; từ khóa collection bị cấm không xuất hiện trong Core.
- PASS `python Scripts/check_fixture_oracle.py`: dữ liệu 6 điểm và tuyến tham chiếu.
- PASS `python Scripts/check_dense20.py`: dữ liệu 20 điểm, kết nối, cụm cô lập và tuyến tham chiếu.
- PASS `python Scripts/check_multistop_oracle.py`: dữ liệu demo mới và Floyd–Warshall đối chiếu thời gian tính tay; không thực thi C#.
- PASS so sánh tệp với V2.1: không mất file, dữ liệu cũ không đổi, Contracts.cs khớp file gốc; các thẻ HTML chính cân bằng.
- 13 phương thức MSTest mới đã viết, chưa thực thi. Chưa build, chưa chạy Blazor, chưa chạy benchmark vì môi trường không có .NET SDK. Không tuyên bố PASS MSTest hay kết quả đo C#.
- Cổng 5190 chỉ là lựa chọn mặc định, chưa xác nhận khả dụng trên máy người dùng.

Nghiệm thu trên Windows: chạy `Scripts/RunAll.ps1`, kiểm tra TRX và multistop.csv; chạy demo 4 nút ở cả ba chế độ, thử chặn/mở đường khi có người trên xuồng, thử xóa cờ trạm gốc (thay đổi loại nút), thử xác nhận thủ công và đổi số người sau khi đón. Kiểm tra bằng mắt các nhãn tải, thống kê và tiến độ trên bản đồ 20 điểm. Nếu có lỗi, ghi rõ stack trace, thao tác và phiên bản .NET.
