# V2.9 — Trạm cứu hộ và tài nguyên

## Bất biến
Tại mỗi trạm: 0 <= số đang ở + số đặt chỗ <= sức chứa. Chỗ trống = sức chứa − số đang ở − số đặt chỗ. Chỗ đặt theo xuồng là tải hiện tại cộng số dự kiến đón. Khi kiểm tra tuyến cho xuồng đó, trừ các đặt chỗ của xuồng khác; chuyển đặt chỗ chỉ sau khi xác minh trạm đích đủ chỗ. Khi trả người, chuyển đặt chỗ thành số người ở trạm. Khi người rời trạm, giảm số đang ở nhưng không giảm số đã cứu lũy kế. Hủy điểm đón giải phóng phần đặt trước tương ứng, không mất người đang chở. Nếu đường bị chặn, giữ chỗ và tải cho đến khi có tuyến khả thi.

## Thuật toán
ReturnPath xét trạm gốc trước, nếu không đủ chỗ/không có đường thì chọn trạm khác có ETA nhỏ nhất. FeasibleCount tìm nhị phân số người tối đa khả thi (tính đơn điệu vẫn đúng vì cả độ sâu và sức chứa). DP bitmask lập phương án theo trạng thái hiện tại, kiểm tra lại số người và sức chứa khi chốt từng cặp. Không tuyên bố tối ưu toàn cục khi trạm hữu hạn. Số trạm S, số xuồng B: một lần kiểm tra chỗ tại trạm O(B+S) theo danh sách; ReturnPath tối đa S lần Dijkstra và kiểm tra chỗ. Tìm nhị phân thêm hệ số O(log C), C là tải tối đa. Bộ nhớ sổ trạm O(S+B). Không dùng collection bị cấm trong Core.

## Kịch bản
Mẫu Cooperative 18 người, 3 xuồng 8/6/4 chỗ, trạm 0 giới hạn 10. Cả hai chế độ tham lam và DP dự kiến đặt 8+2 chỗ, đón ở phút 20 và trả ở phút 30. Sau đó 8 người còn tại điểm, không thể phân công vì trạm đầy. Xác nhận 8 người rời trạm, phân công 8 người còn lại, dự kiến về phút 60 nếu xuất phát ngay phút 30. Dữ liệu cũ không thay đổi. Trạm chưa cấu hình được xem là không giới hạn, tồn kho bằng 0. Không có dữ liệu cá nhân hoặc tình huống thật.

## Kiểm thử và giới hạn
ShelterTests.cs có 8 ca: giới hạn đặt chỗ, chuyển đặt chỗ nguyên tử, trả/rời trạm, cấp phát nguyên tử, Greedy, DP, hủy và đổi trạm. Chưa chạy .NET/MSTest trong môi trường đóng gói. Tồn kho chỉ là số lượng giả lập cấp thủ công, chưa tự phân bổ theo người hay tích hợp Knapsack, chưa nhiên liệu, chưa lưu lâu dài. Không có công suất tiếp nhận theo thời gian hoặc danh tính từng người. Các trạm đầy có thể khiến hệ thống dừng; giải phóng hoặc tăng sức chứa rồi chạy tiếp. Chỉ bảo vệ đổi loại trạm trên Web; Core callers phải duy trì quy ước không bỏ trạm có người/đặt chỗ.
