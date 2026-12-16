# V1.3 – Cập nhật bản đồ trong phiên

Mở Solution, chọn CuuHo.App, F5. Menu **08 Cập nhật bản đồ** có bản đồ, bảng khu vực và bảng đường. Thêm khu vực hoặc đường bằng các nút tương ứng. Chọn dòng rồi Sửa hoặc nhấp đúp để thay đổi. ID khu vực tăng liên tục từ 0, ID đường tăng tự động. Hai đầu mút đường đã tồn tại không đổi; thêm đường không cho phép nối một nút với chính nó hoặc trùng cặp đầu mút. Không xóa khu vực/đường vật lý để tránh phá ID, hồ sơ, nhiệm vụ; đánh dấu đường bị chặn để vô hiệu hóa.

## Demo cứu khu F
1. Khôi phục mẫu. Điều phối tất cả và mô phỏng đến khi cứu xong 6 người (23 phút mô phỏng với tự xác nhận). Khu F còn 1 người, X2 vẫn ở trạm E.
2. Mở mục 08, nhấn + Thêm đường. Từ khu vực 4 – Trạm E, đến 5 – Khu F; 5 phút; 60 cm; bỏ chọn bị chặn. Lưu thay đổi.
3. Quan sát E–F trên bản đồ và xem lại cô lập tại ngưỡng 30cm: F không còn cô lập, D vẫn không tiếp cận được bằng loại xuồng 30cm từ trạm. Ở ngưỡng 15cm, cả hai đều tiếp cận được.
4. Điều phối tất cả: dự kiến X2 đến F trong 5 phút, cứu tại chỗ 10 phút. Chạy mô phỏng để thấy 7/7 đã cứu. Đây là kịch bản tính tay, chưa chạy C#.

## Đồng bộ và lưu dữ liệu
Bản đồ dùng cùng đối tượng RescueGraph trong Dispatcher. Thay đổi được ghi nhật ký AVL, xóa lý do chờ cũ để tính lại khi điều phối, làm mới BFS, bản đồ, danh sách vị trí và chỉ mục ô lưới. Khi dời tọa độ khu vực, hồ sơ chưa cứu ở đó dịch chuyển cùng độ lệch (giữ offset), hồ sơ đã cứu giữ tọa độ lịch sử. Mọi sửa bản đồ tạm dừng mô phỏng và đánh dấu tất cả nhiệm vụ đang cứu cần rà soát. Rà soát từ nút xuất phát theo quy ước V1.2; không mô phỏng đổi hướng giữa đường. Không tự phân công hoặc xác nhận cứu xong khi sửa bản đồ.

Xuất bản đồ CSV ghi hai file nodes.csv, roads.csv; không lưu hồ sơ, xuồng, nhật ký hoặc phiên cứu hộ. Nên xuất vào thư mục mới. Để nạp lại, ghép với năm file dữ liệu còn lại tương thích; nếu đã dời tọa độ nút thì cần tự đồng bộ tọa độ trong requests.csv của kịch bản. Khôi phục mẫu/tắt ứng dụng sẽ mất chỉnh sửa chưa xuất. Không dùng dữ liệu thật.

## Kiểm thử
MapEditorTests.cs có 4 ca: kết nối khu cô lập và điều phối, thêm/dời nút và chỉ mục ô lưới, thay trọng số và rà soát nhiệm vụ, xuất/đọc lại CSV. Chạy `dotnet test CuuHo.Tests/CuuHo.Tests.csproj` hoặc Scripts/RunAll.ps1 trên Windows. Kiểm tra thêm giao diện trên Windows: hai cửa sổ đồng bộ, thêm nút, đổi loại trạm, chặn đường, từ chối trùng/không hợp lệ, hủy dialog và xuất CSV. Chưa build/chạy MSTest trong môi trường tạo gói vì thiếu .NET SDK.
