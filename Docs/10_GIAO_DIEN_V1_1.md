# Giao diện dễ tiếp cận – v1.1-ui-rc2

## Thiết kế
- Menu trái gồm 7 trang có số thứ tự: Tổng quan, Tin cầu cứu, Điều phối xuồng, Bản đồ & đường, Cô lập & tìm gần, Hàng cứu trợ, Nhật ký & AI.
- Tổng quan: 4 chỉ số trực tiếp từ Dispatcher, bản đồ, 10 hồ sơ chờ đầu tiên theo thứ tự ưu tiên, hướng dẫn việc tiếp theo và nút tắt.
- Nhãn tiếng Việt, dùng tên khu vực thay mã đỉnh khi hiển thị; trạng thái ưu tiên/điều phối/đường có chữ và màu (không phụ thuộc chỉ vào màu).
- Nhập tin theo nhóm trường. Chọn hàng để hoàn thành, rà soát, hủy; xác nhận trước khi hủy, hoàn thành và thay dữ liệu. Giữ lựa chọn nhiệm vụ/đường theo ID sau khi làm mới nếu ID vẫn tồn tại. Khi chọn đường, tự điền mức nước và trạng thái; chọn hồ sơ theo danh sách để thay mức nước.
- Bản đồ có lưới, tên khu vực, số người chưa cứu và tuyến nhiệm vụ. Cảnh báo cô lập phụ thuộc ngưỡng BFS. Không có chuyển động xuồng thời gian thực. Tuyến song song chỉ được minh họa theo cặp nút vì TuyenDuong không chứa ID cạnh.
- Hiển thị toàn bộ hàng hóa với kết quả chọn/bỏ và tổng khối lượng/giá trị; nhật ký và đánh giá AI giữ nguyên phương pháp Core.
- Chỉ sửa MainForm.cs và MainForm.Designer.cs, cùng README/tài liệu. Core, Contracts, dữ liệu, Tests, Tools, Scripts không thay đổi từng byte so với RC1. Vỏ form dùng Designer, các control nghiệp vụ dựng động bằng mã C#; không phải mọi control kéo thả được trong Designer.

## Kiểm tra thủ công trên Windows
1. Mở CuuHo.sln, chọn CuuHo.App, F5. Tổng quan phải hiển thị 3 hồ sơ chờ, 0 nhiệm vụ, 0/7 người đã cứu, 3/3 xuồng rảnh.
2. Mở Tin cầu cứu; kiểm tra hồ sơ trùng đã hợp nhất, thử nhập SĐT giả trùng 0000000001, xem hồ sơ cập nhật không nhân đôi. Khôi phục mẫu trước bước 3.
3. Điều phối tất cả: 2 nhiệm vụ, X1 tới C 10 phút, X3 tới D 13 phút; F vẫn chờ, lý do không có đường phù hợp. Hoàn thành từng nhiệm vụ và kiểm tra 6/7 người đã cứu, 1 hồ sơ chờ.
4. Khôi phục mẫu; điều phối 1 tin, chọn đường B–C, chặn đường, kiểm tra nhiệm vụ cần rà soát; rà soát lại tuyến A–C 15 phút hoặc hủy và điều phối lại. Xác nhận mở lại đường.
5. Cô lập: mẫu nguyên bản, ngưỡng 30 cm có D/F; ngưỡng 15 cm chỉ F. Tìm gần x=200,y=0,r=150m. Kiểm tra tìm kiếm sau khi hoàn thành cứu.
6. Hàng cứu trợ 5kg: nước uống và lương khô, tổng 16 điểm. Nhật ký tra cứu và chạy đánh giá AI; không coi số liệu AI nhỏ là thực nghiệm thực tế.
7. Thử đổi trang liên tục, nạp CSV không hợp lệ (phải báo lỗi), hủy nạp lại, nhập tin sai số điện thoại, hoàn thành khi chưa chọn nhiệm vụ, thu nhỏ/cỡ DPI 100% và 125%, kiểm tra tab bàn phím, cuộn bảng và menu.

## Nghiệm thu
Đã chạy kiểm tra tĩnh và oracle CSV bằng Python, so byte source gốc và kiểm tra dấu ngoặc C# bằng lexer; chưa có .NET SDK/Windows để chạy build, MSTest, WinForms, hoặc kiểm tra hiển thị. Không có file EXE hay ảnh chụp chạy thực tế. Các số liệu bước 1–6 là kỳ vọng từ kịch bản, không phải log chạy giao diện. Cần thực hiện Scripts/RunAll.ps1 và các bước trên để nghiệm thu. Giữ nguyên các giới hạn nghiệp vụ của RC1. Khuyến nghị 1440×900 trở lên ở 100% scaling; tối ưu DPI chưa được xác minh.
