# V3.1 — Nhiên liệu và tình trạng xuồng

Menu 13: chọn xuồng, cấu hình dung tích, nhiên liệu hiện có, dự phòng, bảo dưỡng; lưu khi tất cả chuyến đã kết thúc và xuồng tại trạm. Bật giới hạn và nhấn Áp dụng chế độ. Mặc định tắt để tương thích các kịch bản cũ. Bảo dưỡng chỉ có hiệu lực khi bật chế độ.

Chi phí giả lập C = thời gian di chuyển × (1 + 0,05 × số người trên xuồng). Không tiêu hao lúc đứng chờ/đón/trả. Dijkstra tối thiểu hóa thời gian; với tải cố định đây cũng là đường ít tiêu hao nhất. Kiểm tra chi phí đường đi với tải cũ + đường về với tải mới + dự phòng <= nhiên liệu hiện có. Áp dụng vào tìm số người khả thi, tham lam, Bitmask, cứu thêm và kiểm tra trước khi đón. Khi quay về khẩn cấp, cho dùng dự phòng; nếu không có đường đủ nhiên liệu, giữ người trên xuồng và báo Blocked. Chưa hỗ trợ tiếp nhiên liệu giữa đường hoặc cứu xuồng mắc kẹt. Cấu hình chỉ được sửa khi không có chuyến hoạt động. Bảng băm móc xích quản lý bình nhiên liệu; tra cứu trung bình O(1), xấu nhất O(B). Tìm kiếm nhị phân số người vẫn đơn điệu do chi phí tăng theo tải. Không thay đổi Contracts.cs.

## Demo
Chọn Demo phối hợp 18 người, bật cứu từng phần và phối hợp. Tắt cứu thêm điểm/đón trên đường về. Vào menu nhiên liệu, bật giới hạn. Với X1 cấu hình 37 đơn vị, dự phòng 15, X2/X3 bảo dưỡng: đường đi 10 phút, đường về 10 phút. Số người tối đa là 4 vì 10+12+15=37. Sau 30 phút 4 người về trạm, X1 còn 15. Dừng mô phỏng, tiếp nhiên liệu tại trạm, bỏ bảo dưỡng để tiếp tục. Với 3 xuồng đầy nhiên liệu, 18 người được cứu, tổng tiêu hao 69 đơn vị (24+23+22). Số liệu tính tay, chưa chạy C#.
