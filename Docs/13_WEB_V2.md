# Bản web V2.0 — biên bản chuyển đổi và nghiệm thu

## Thay đổi
Thay CuuHo.App trong Solution bằng CuuHo.Web (ASP.NET Core Blazor Interactive Server). Giữ nguyên tất cả byte trong Contracts, Core, Tests, Data và Tools của V1.3. Không dùng JavaScript viết lại thuật toán; Home.razor.cs gọi trực tiếp RescueDispatcher, MultiSourceBfs, SpatialHashGrid, KnapsackSolver, AiEvaluation và MapCsvWriter. LINQ dùng cho hiển thị ở Web. Timer 200 ms chạy trong phiên Blazor, mọi cập nhật qua InvokeAsync. Track dùng tuyến Core và tiến độ riêng, không tạo kịch bản cứng; khi cần rà soát track dừng, khi Route đổi tạo lại track. 2D SVG sử dụng chung Graph, Missions, Records, Boats.

## Checklist nghiệm thu thực tế (chưa chạy)
- Build cả Solution; MSTest chạy thực; ghi log.
- Khởi động localhost, 3 hồ sơ / 7 người; thử các trang, kích thước màn hình nhỏ.
- Điều phối tất cả: X1→C 10 phút; X3→D 13 phút; #4 chờ. Chạy và tạm dừng, bước 1 phút, thay tốc độ, bật/tắt tự hoàn thành. Tại phút 20/23 có 4/6 người đã cứu; không tự hoàn thành nếu cần rà soát.
- Thêm E–F 5 phút/60 cm, điều phối và hoàn thành X2. Kết quả dự kiến 7/7.
- Chặn B–C sau khi phân công, kiểm tra tạm dừng; rà soát từ nút xuất phát. Hủy và phân công lại. Tin cập nhật trùng không tạo hồ sơ mới; cập nhật nước tin và thứ tự Heap.
- BFS ngưỡng 15/30 cm, tìm gần theo tọa độ, hàng cứu trợ 5kg; tra nhật ký, đánh giá AI.
- Upload 7 CSV hợp lệ và sai schema; lỗi không thay phiên đã có nếu Scenario.Load thất bại. Xuất ZIP bản đồ, kiểm tra header.
- Tải lại trang mất phiên (giới hạn đã công bố). Mở tab mới không dùng chung phiên.

## Bằng chứng và giới hạn
Kiểm tra tĩnh và đối chiếu dữ liệu mẫu bằng Python không thay thế build hoặc thực nghiệm UI. Không có .NET SDK trong môi trường tạo mã; chưa xác nhận compiler Razor, SignalR, trình duyệt hoặc MSTest. Không công bố số đo chưa chạy. Không đưa web này ra Internet như dịch vụ thật.
