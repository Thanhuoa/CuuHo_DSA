# V2.3 — Độ sâu theo tải và kiểm tra đường về trước khi đón người

## Phạm vi
- Contracts.cs không đổi. Các thuật toán Dijkstra/BFS và API cũ vẫn dùng Xuong.MucNuocToiThieuCm như ngưỡng truyền vào. MultiStopFleet tạo bản sao cấu hình xuồng cho từng tải, không sửa dữ liệu gốc.
- V2.3 mặc định H(load) = H0 + 2*load (cm). Hệ số 2 cm/người chỉ là giả định học tập, không mô tả vật lý xuồng thực tế. Tham số constructor MultiStopFleet(dispatcher, depthPerPassenger: 0) cho phép đối chiếu với quy tắc cố định. UI dùng 2 cố định trong phiên.
- Độ sâu hồ sơ tại nơi mắc kẹt vẫn là dữ liệu tính ưu tiên, không đồng nhất với độ sâu trên cạnh. Chỉ cho qua cạnh mở có nước >= H(load). Thời gian cạnh chưa đổi theo tải.

## Luồng xử lý
1. Chọn hồ sơ bằng Max-Heap. Với từng xuồng rảnh đủ sức chứa, Dijkstra tính đường đi ở tải 0. Chỉ xét xuồng có tuyến từ điểm đón về một trạm ở tải bằng số người dự kiến đón. Trong các xuồng khả thi, chọn ETA đi ngắn nhất; hòa chọn ID nhỏ hơn.
2. Khi xem xét cứu thêm, kiểm tra sức chứa, không có người bị thương đang chở, đường đến ở tải hiện tại, đường về ở tải dự kiến, thời hạn chở người. Dùng thứ tự ưu tiên hồ sơ; không bảo đảm tối ưu toàn cục. Nếu không khả thi, hồ sơ vẫn chờ.
3. Tại các nút và ngay trước khi đón, kiểm tra lại đường về với tải dự kiến. Không đón khi không có đường về. Thay đổi bản đồ có thể làm điểm đón đã giữ không còn khả thi; trả hồ sơ về hàng chờ và không làm mất người đã chở.
4. Khi chở người, tất cả các cạnh đang đi/được chọn đều xét tải hiện tại. Khi nước rút xuống dưới ngưỡng giữa cạnh, giữ vị trí và tải; chỉ tiếp tục khi cạnh mở và đủ sâu. Tại nút, thử lại Dijkstra; ưu tiên trạm gốc, nếu không tới được chọn trạm khác gần nhất. Nếu không có đường về, chờ tại chỗ và cảnh báo.
5. Chỉ khi về trạm và trả khách mới đánh dấu DaCuu, tải về 0. Không chia nhóm vượt sức chứa. Giới hạn thời gian của V2.2 giữ nguyên, chỉ dùng xét cứu thêm; không thể bảo đảm nếu bản đồ bị thay đổi.

## Công cụ thử độc lập trên Web
Trang Điều phối xuồng > Thử đường đi và đường về theo tải: chọn xuồng, xuất phát, điểm đón, số người đang chở và số người đón thêm. Nhấn Kiểm tra hai chiều. Kết quả gồm ngưỡng và tuyến đi/về tại thời điểm kiểm tra; không phân công hoặc sửa dữ liệu. BFS vẫn nhận ngưỡng cm giả định, có thể nhập H(load) để kiểm tra loại tải đang xét. Bảng xuồng hiển thị ngưỡng rỗng / hiện tại / đầy.

## Kịch bản Data/LoadDepth
Chọn Demo độ sâu theo tải – 4 nút > Nạp / khôi phục mẫu > Xác nhận. Xuồng X1 8 chỗ, H0=30. C có 4 người, D có 2 người. A-B 4p/30cm, B-C 6p/30cm, A-C 15p/50cm, C-D 3p/32cm.
- Chọn X1, A, C, tải 0, đón 4: đi A-B-C 10 phút; về C-A 15 phút. Chạy điều phối với dữ liệu gốc: đến C phút 10, đón xong phút 20, về A phút 35; 4 người an toàn. D chờ. Nếu điều phối lại D, xuồng rỗng có thể tới nhưng không có đường về với tải 2 (34 cm).
- Khôi phục demo, chỉnh đường C-D từ 32 thành 40 cm trước khi chạy. Tại C có 4 người trên xuồng, còn 4 ghế. Đến D được vì 40 >= 38, nhưng đón 2 thì cần 42 cm, không thể rời D. Không nhận thêm, đưa 4 người về A. Sau đó một chuyến rỗng có thể cứu riêng D.
- Khôi phục demo, sửa C-D thành 42 cm trước khi chạy; giữ cứu thêm và giới hạn 25 phút, tự trả người. Dự kiến phút 20 tải 4, phút 33 tải 6, phút 51 về A và trả cả 6 người. Mỗi nhóm đón 10 phút; trạm trả tức thời.
- Khôi phục demo gốc, chạy 21 phút rồi tạm dừng. Xuồng đang trên C-A với 4 người. Sửa đường A-C từ 50 xuống 37 cm, tiến 1 phút: xuồng dừng, vẫn chở 4 người. Sửa lên 38 cm, tiếp tục: xuồng về trạm khi đủ 14 phút di chuyển còn lại. Không tính người đã cứu khi còn trên xuồng.

## Phân tích độ phức tạp
Tính ngưỡng O(1) thời gian/bộ nhớ. Dijkstra vẫn O((V+E) log(V+E)), bộ nhớ O(V+E). Với S trạm, kiểm tra đường về tối đa S lần Dijkstra (ưu tiên trạm gốc; chỉ thử trạm còn lại khi cần). Một lần xét B xuồng cho hồ sơ cần O(B(S+1)(V+E)log(V+E)) trong trường hợp xấu nhất. Xét thêm K hồ sơ có chi phí tương tự O(K(S+1)(V+E)log(V+E)), ngoài chi phí lấy thứ tự từ Heap. Chưa dùng cache; khi bản đồ lớn có thể dùng Dijkstra đa nguồn theo ngưỡng tải để giảm phép tính.

## Kiểm thử
LoadDepthTests.cs có 9 test: ngưỡng, biên sức chứa, không sửa xuồng gốc, đường đi/về khác nhau, từ chối khi không có đường về, cứu thêm không khả thi dù còn ghế, đúng biên 42 cm, giảm nước khi đang chở, giảm nước lúc đón và khôi phục, hệ số 0, mở lại đường. Một số test kiểm nhiều điều kiện.
Scripts/check_load_depth_oracle.py đối chiếu CSV bằng Floyd–Warshall. Đã chạy oracle mới và oracle mẫu 6/20/đa điểm cùng verify_static.py. Chưa chạy .NET 8 / MSTest / Blazor. Benchmark multistop hiện dùng cùng hệ số 2 cho cả hai chính sách, không so trực tiếp số đo phiên bản cũ. Benchmark FIFO lịch sử vẫn dùng quy tắc cũ.

## Hướng phát triển tiếp theo (chưa triển khai)
- V2.4: sự kiện lũ biến động theo đồng hồ (mực nước tăng/rút, đường chặn/mở), hàng đợi sự kiện theo thời gian với Min-Heap. Đưa tin cầu cứu xuất hiện theo từng phút thay vì nạp đồng thời; seed cố định cho tái lập. Cảnh báo xuồng mắc kẹt, không dịch chuyển tức thời; mô hình hóa lùi cạnh nếu muốn sau khi thống nhất quy tắc.
- V2.5: chia nhóm lớn thành nhiều lượt và quản lý số người còn lại, đang chở, an toàn theo từng hồ sơ; tránh cứu trùng bằng khóa hồ sơ + lượt. Cập nhật bảng băm/Max-Heap, đánh giá bảo toàn số người. Cần quyết định cách lưu hồ sơ con và mức ưu tiên khi có người bị thương.
- V2.6: tốc độ theo tải và dòng chảy, cạnh có hướng nếu mô phỏng xuôi/ngược dòng (cần thống nhất thay đổi hợp đồng đường hai chiều). Thời gian cạnh phụ thuộc trạng thái; không dùng Dijkstra tĩnh để khẳng định tối ưu theo thời gian nếu không thỏa tính FIFO của mạng thời gian. Có thể dùng dự báo ngắn theo snapshot trước.
- V2.7: tối ưu điều phối cả đội xuồng, so Greedy hiện tại với chính sách chi phí tăng thêm/ghép điểm; đối chiếu vét cạn trên bản đồ nhỏ, benchmark cùng seed 500 tin/10 xuồng. Chỉ tiêu: số cứu an toàn, thời gian chờ và về an toàn, thời gian trên xuồng, số chuyến, tỷ lệ hồ sơ chưa xử lý, thời gian tính thuật toán.
- V2.8: trạm có giới hạn tiếp nhận và tài nguyên, lưu/khôi phục phiên, sinh bản đồ đa quy mô và trình phát lại lịch sử. Phạm vi đồ án nên ưu tiên V2.4 và V2.5 trước các cải tiến giao diện.
