# V2.1 — Bản đồ dày 20 điểm

## Cách chạy
Mở CuuHo.sln, chọn CuuHo.Web làm Startup Project, F5. Hoặc `dotnet run --project CuuHo.Web/CuuHo.Web.csproj --launch-profile CuuHo.Web`.
Web mặc định nạp Data/Dense20 (20 điểm). Trên thanh công cụ chọn bản đồ cơ bản 6 điểm hoặc bản đồ dày 20 điểm, nhấn Nạp / khôi phục mẫu và xác nhận. Thao tác thay toàn bộ phiên. Các kiểm thử và console cũ vẫn dùng Data gốc.

## Dữ liệu
- 20 nút ID 0–19 (3 trạm: 0,4,15; 17 khu dân cư). 37 đường hai chiều, 5 đường bị chặn, 2 đường nước nông dưới 30 cm (9–14: 20 cm, 13–14: 18 cm). Tọa độ theo lưới 100 m, giả lập.
- 6 xuồng, sức chứa 2–8 người, ngưỡng 15–50 cm. 13 sự kiện, 12 hồ sơ sau hợp nhất, 41 người. Tin ID 11 có 9 người vượt sức chứa mọi xuồng; chưa chia nhỏ nhóm.
- Khu 18 và 19 bị cô lập theo ngưỡng 15 cm. Ngưỡng 30 cm thêm khu 14. Cụm 18–19 có đường nội bộ, nhưng đường nối ra ngoài bị chặn.

## Kịch bản kiểm thử
1. Điều phối tất cả, chạy mô phỏng. Khi một lượt hoàn thành, nhấn Điều phối tất cả lần nữa để xử lý tiếp hồ sơ còn chờ. Không tự động điều phối lượt tiếp theo. Hồ sơ quá sức chứa và cô lập phải được giữ lại.
2. Cô lập & tìm gần: kiểm tra BFS với ngưỡng 15 cm (18,19) và 30 cm (14,18,19).
3. Cập nhật bản đồ: sửa đường #26 (Khu 13 ↔ Khu 18), giữ 10 phút/50 cm, bỏ Chặn đường, lưu. BFS 15 cm không còn khu cô lập, 30 cm chỉ còn 14. Các nhiệm vụ đang thực hiện phải rà soát trước khi tiếp tục. Điều phối tiếp sau khi có xuồng rảnh.
4. Kiểm tra nước nông: xuồng ngưỡng 15 cm đi từ trạm 4 đến 14 trong 21 phút; ngưỡng 30 cm không tìm được đường trước khi mở đường #27.
5. Chặn đường #32 (0↔6) để kiểm tra tuyến thay thế. Dijkstra ban đầu cho đường 0→6 4 phút (ngưỡng 30 cm). Rà soát tuyến nếu có nhiệm vụ.
6. Gửi lại SĐT 0000000001 khi chưa cứu xong; kiểm tra giữ nguyên mã hồ sơ và cập nhật số người.

## Giao diện
Bản đồ 20 điểm mặc định rộng toàn hàng. Có nút Bố cục song song, zoom 100/150/200%, cuộn bản đồ nếu cần. Bật nhãn phút/độ sâu khi cần; rê chuột lên đường để xem chi tiết. Viền đỏ đứt chỉ khu cô lập theo BFS đang chọn, đường đỏ đứt là bị chặn, cam là nước nông hoặc tuyến cần rà soát. Số liệu thống kê lấy từ Core. Bản đồ là sơ đồ đồ thị 2D, không phải bản đồ địa lý hoặc địa hình 3D.

## Kiểm tra
`python Scripts/verify_static.py`, `python Scripts/check_fixture_oracle.py`, `python Scripts/check_dense20.py` kiểm tra dữ liệu và tham chiếu độc lập. `dotnet test CuuHo.Tests/CuuHo.Tests.csproj` chạy cả bộ cũ và Dense20Tests (4 phương thức kiểm thử mới, trong đó đối chiếu 1600 cặp Dijkstra/độ sâu). Chưa chạy .NET hoặc giao diện trong môi trường tạo mã. Contracts và Core giữ nguyên từng byte từ V2.0.
