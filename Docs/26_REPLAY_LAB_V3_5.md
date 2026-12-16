# V3.5 – Phát lại và phòng cấu trúc dữ liệu

Menu 16: lịch sử ảnh chụp sau mỗi Refresh thành công, tối đa 300 khung, kể cả nhiều thao tác cùng giờ. Tạm dừng để xem. Xuất JSON trước khi nạp mẫu mới; nạp JSON chỉ để xem, không khôi phục điều phối. Tệp nhập tối đa 16 MiB, kiểm tra cấu trúc cơ bản; không phải checkpoint hay hồ sơ chứng cứ. Chỉ dữ liệu giả lập. Phiên sống không thay đổi khi xem. Khung lưu vị trí hiển thị của xuồng, tải, nhiên liệu, trạng thái, đường, nút, tổng người và tài nguyên trạm. Không lưu đầy đủ lịch sự kiện, đặt chỗ từng hồ sơ hay trạng thái nội bộ.

Menu 17: thao tác trên CircularQueue, MaxHeap, MinHeap, ChainedHashTable thực của Core với dữ liệu riêng, tối đa 32 phần tử mỗi cấu trúc. Snapshot sao chép mảng/bucket, không lấy phần tử khỏi cấu trúc. Dijkstra vẫn ở menu 09. AVL, Knapsack, BFS và Spatial Hash chưa có phòng tương tác riêng.

Chi phí ghi mỗi khung gồm O(V+E+B+S+R) tổng hợp và sao chép, cộng chi phí tính vị trí xuồng, tra cứu Core; bộ nhớ phụ thuộc 300 khung và kích thước bản đồ. Ghi lịch sử có thể tăng chi phí hiển thị; benchmark độc lập không sử dụng lịch sử Web. Chưa đo hiệu năng.

Kiểm thử: nạp demo đa điểm, chạy, dừng, menu 16 chọn khung trước/sau đón người; xuất JSON, nạp lại, kiểm tra không đổi số người của phiên sống. Menu 17 thêm 1,2,3 vào queue rồi lấy 1; thêm ưu tiên 2 và 9 vào heap rồi kiểm tra gốc; gán khóa 1,5 vào hash 4 bucket để xem va chạm. Chạy dotnet test CuuHo.sln trên máy có SDK. Chưa chạy build/MSTest trong môi trường đóng gói.
