# V2.6 – Trung tâm chỉ huy và phòng thuật toán

## Phạm vi
V2.6 tập trung thiết kế và công cụ thực nghiệm, không thay đổi nghiệp vụ điều phối V2.5. Giữ nguyên Contracts.cs, toàn bộ Data, MultiStopFleet, RescueDispatcher, FloodTimeline. Dijkstra được refactor dùng chung Run cho chế độ thường và trace. Không thêm thư viện hoặc collection bị cấm. Cổng 5193.

## Thuật toán
- Dijkstra dùng heap tự cài đặt, bỏ bản ghi lỗi thời, loại cạnh bị chặn hoặc thiếu độ sâu. Trace ghi snapshot dist/prev sau mỗi lần pop hợp lệ, danh sách lần cải thiện và số cạnh bị loại (cạnh kề đích không được duyệt do dừng sớm). Không phải heap snapshot. Kết quả không thay đổi thuật toán. Với V nút, E cạnh, chế độ thường O((V+E) log(E+1)), bộ nhớ O(V+E) do heap lazy. Chế độ trace thêm O(V²+E) bộ nhớ/thời gian sao chép tối đa, giới hạn giao diện trace 200 nút, quy mô sinh tối đa 100 điểm.
- Bộ sinh: đồ thị lưới lệch tọa độ, đường ngang/dọc và đường chéo ngẫu nhiên; ba trạm. Random(seed), cùng cấu hình và .NET 8 tái lập đầu vào. Cạnh có xác suất chặn độc lập. Nhóm 1–13 người, nhận cùng thời điểm; dùng AI và hàng cứu trợ từ mẫu gốc. Sinh cấu trúc O(V+E+B+R), tiếp nhận từng hồ sơ có thêm chi phí làm mới heap của dispatcher; không phải O(R) cho toàn pipeline.
- Tọa độ hiển thị và tổng hợp số người theo nút tính một lượt O(V+R) mỗi lần Refresh thay cho quét lại tọa độ/hồ sơ mỗi lần vẽ. Mid kiểm tra nút nằm trên đường O(V) mỗi cạnh, chưa tối ưu hoàn toàn. Không có benchmark FPS. Các lớp hiển thị không đổi logic đường đi.

## Nghiệm thu thủ công
1. Mở 20 điểm, kiểm tra 37 đường, 6 xuồng, 12 hồ sơ, 41 người. Bật/tắt địa hình, nhãn, vùng cảnh báo, lộ trình, xuồng; zoom 300%; bấm một khu hoặc dùng danh sách chọn.
2. Chọn Demo độ sâu theo tải. Phòng thuật toán: X1, tải 0, A->C, dự kiến 10 phút. Chạy lại tải 4, A->C dự kiến 15 phút. Kiểm tra nút đầu, đích, bảng dist/prev, đường bị loại. Chạy A->A dự kiến 0; chặn mọi đường đến C rồi chạy lại để thấy không có tuyến.
3. Sinh 50 điểm, 10 xuồng, 100 tin, xác suất chặn 20%, seed 42. Xác nhận đúng số lượng, 3 trạm, ghi lại bản đồ. Sinh lại cùng cấu hình, kiểm tra trùng dữ liệu; đổi seed để thấy khác. Bật tự điều phối, chạy thử rồi kiểm tra bất biến tổng người. Không yêu cầu cứu hết nếu đường bị chặn hoặc không đủ độ sâu.
4. Hồi quy 6 kịch bản V2.5, kiểm tra cứu đa điểm, cứu từng phần, thay đổi nước, lịch biến động, xuất CSV, AI.

## Giới hạn
Bản đồ là SVG 2D tượng trưng, không GIS/3D; vùng màu không phải dự báo độ nguy hiểm thực. Phòng thuật toán chỉ Dijkstra, chưa hiển thị cây heap/AVL hay truy vết BFS. Sinh kịch bản chưa lưu trạng thái, chưa sinh lịch biến động tự động, chưa benchmark. Chưa triển khai dòng chảy, phối hợp nhiều xuồng cùng hồ sơ, điều phối tối ưu toàn đội, sức chứa trạm. Chưa build/test .NET 8 tại môi trường tạo mã.

## Đề xuất tiếp
P0 nghiệm thu build và kiểm thử hồi quy; P1 điều phối nhiều xuồng với số ghế đặt trước và bất biến tổng người; P1 tối ưu ghép cặp xuồng-nhiệm vụ (so sánh cùng seed và độ ưu tiên); P2 sức chứa trạm có đặt chỗ; P2 dòng chảy theo hướng và tải, cần một mô hình trọng số mới nhất quán với di chuyển, kiểm tra khả thi, BFS và dự báo thời gian; P2 dashboard benchmark, BFS/heap/AVL trace; P3 lưu/phát lại và mô phỏng địa hình nâng cao. Không ghi số liệu giả làm thực nghiệm.
