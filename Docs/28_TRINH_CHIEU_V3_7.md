# V3.7 — Hoàn thiện giao diện & demo bảo vệ

## Thay đổi
- `Home.razor`: điều hướng 4 nhóm, trạng thái mẫu, nút sáng/tối, thu gọn menu và trình chiếu, xác nhận demo, điều khiển mô phỏng trước bản đồ, chọn nút bằng Tab + Enter/Space.
- `Home.Presentation.cs`: trạng thái giao diện độc lập; `StartDefenseDemo` dùng `LoadSample`, `ConfigureFleet`, `fleet.Dispatch`, `fleet.Advance` và đồng hồ thật của ứng dụng. Không sửa Core.
- `Home.razor.cs`: mở nhóm điều hướng khi chuyển trang; xóa cờ demo khi thay phiên.
- `app.css`: bố cục responsive, màu tối có phạm vi, chế độ trình chiếu trong trang (không dùng Fullscreen API).
- Cổng 5202; 17 ID trang giữ nguyên. Không thay đổi Contracts.cs và dữ liệu CSV.

## Kịch bản bảo vệ
1. Mở ứng dụng. Chọn Demo bảo vệ, đọc cảnh báo thay phiên, xác nhận.
2. Mô phỏng bắt đầu với mẫu lũ động. Nút tạm dừng, +1 phút, tốc độ vẫn dùng được trong chế độ trình chiếu.
3. Phút 12: tin mới; phút 21: đường #3 sâu 37cm; phút 28: phục hồi 50cm; phút 38: đường #4 sâu 50cm; phút 50: đường #1 sâu 40cm. Các mốc dựa trên lịch mẫu, không phải dự báo kết quả.
4. Thoát trình chiếu để mở trang 08 (lịch), 14 (cảnh báo), 09 (Dijkstra), 17 (phòng cấu trúc). Thoát trình chiếu không tạm dừng hay xóa phiên.
5. Tạm dừng, xuất replay ở mục 16. Đây vẫn là lịch sử chỉ đọc, không phải checkpoint.

## Checklist nghiệm thu thủ công (chưa chạy)
- 17 menu mở đúng trang; nhóm đóng/mở, menu thu gọn, thao tác ở 360/768/1440px.
- Sáng/tối: form, bảng, cảnh báo, lab, replay, bản đồ vẫn đọc được.
- Trình chiếu: có thể chạy/dừng/bước phút, nhìn thông báo và thoát mà không thay trạng thái.
- Demo: Hủy không thay phiên; Xác nhận tạo mẫu lũ động, chạy và có đủ 5 sự kiện; thay mẫu thường xóa banner demo.
- Bàn phím: Tab tới nút bản đồ, Enter chọn khu; thao tác focus rõ ràng.
- Build Release và `dotnet test CuuHo.sln -c Release` trước bảo vệ.

## Giới hạn
Thiết lập giao diện chỉ tồn tại trong phiên. Chưa có fullscreen trình duyệt, checkpoint hoặc demo riêng bao quát mọi thuật toán. SVG vẫn là 2D. Demo lũ động không đảm bảo toàn bộ hồ sơ được cứu nếu các ràng buộc khiến đường không khả thi. Không có .NET SDK trong môi trường tạo ZIP, chưa xác nhận biên dịch và chạy giao diện. Đây là sản phẩm học tập, không dùng cứu hộ thực tế.
