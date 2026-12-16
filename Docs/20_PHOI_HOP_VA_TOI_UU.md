# V2.7–V2.8 — Cứu hộ phối hợp và ghép cặp tối ưu

## Phạm vi
Giữ nguyên Contracts.cs, đồ thị hai chiều, các thuật toán cũ và dữ liệu V2.6. Hai tùy chọn mới: phối hợp nhiều xuồng trên một hồ sơ và tối ưu cả đội. Mặc định tắt ở các mẫu cũ. Phối hợp cần bật cứu từng phần để phân chia nhóm.

## Bảo toàn người và giữ chỗ
Tổng N = tại điểm + trên xuồng + an toàn. Đặt chỗ là tập con của số tại điểm, không cộng thêm vào N. Chưa đặt = tại điểm − đặt chỗ. Mỗi Mission giữ số người cho một xuồng. Bảng băm (TinId, BoatId) quản lý tải đã đón; bảng băm theo TinId tổng hợp tải và số an toàn. Chỉ trả đúng số của xuồng đó tại trạm. Khi hủy hoặc thay đổi đường, chỉ thu hồi/đổi phần đặt chỗ của nhiệm vụ tương ứng. Không thay đổi tổng hoặc điểm đón khi đã đặt chỗ trong chế độ phối hợp hoặc đã bắt đầu cứu từng phần. Giữ thông tin thương tích theo nhóm, chưa định danh từng hành khách. Khi đang có nhiệm vụ/hành khách không đổi chế độ phối hợp. Không chuyển khách giữa xuồng gặp sự cố.

## DP bitmask
Ma trận R hồ sơ × B xuồng rảnh; cạnh ứng viên hợp lệ khi có đường đi và đường về theo tải, có đủ ghế khả thi. Dùng Dijkstra + kiểm tra tải V2.5; nếu cứu từng phần bật, tìm kiếm nhị phân số người. Trạng thái mask biểu diễn các xuồng đã dùng. Duyệt hồ sơ theo hàng ưu tiên. Bỏ qua hoặc ghép một xuồng chưa dùng. Mục tiêu so sánh từ điển: bitmask tập hồ sơ (hồ sơ ưu tiên cao hơn có bit lớn hơn), tổng số người đặt chỗ, sau đó tổng ETA đến điểm đón nhỏ nhất. Thứ tự ưu tiên chặt có thể hy sinh số hồ sơ/ETA; đây là quyết định mô hình. Truy ngược bằng liên kết trạng thái. Sau một vòng, nếu còn người chưa đặt và còn xuồng rảnh, có thể ghép tiếp. Không tối ưu toàn bộ lộ trình đa điểm hoặc thời gian về an toàn; chỉ tối ưu trong từng vòng ghép với ma trận hiện tại. Nếu quá 10 xuồng rảnh hoặc 20 hồ sơ chờ thì chuyển tham lam, hiển thị lý do. Điều phối một tin vẫn dùng tham lam.

Độ phức tạp DP O(R B 2^B) thời gian; mảng DP hai lớp O(2^B), liên kết truy vết giữ tối đa O(R 2^B) trạng thái sống. Chưa tính chi phí dựng ma trận: tối đa R×B lần kiểm tra tuyến đi và kiểm tra đường về nhiều lần theo số trạm và log sức chứa nếu cứu từng phần. Giữ chỗ hiện tính bằng duyệt danh sách Mission O(M), tra bảng băm trung bình O(1).

## Demo
- Phối hợp: 18 người tại C, ba xuồng 8/6/4 chỗ, đường đi 10 phút, đón 10 phút, về 10 phút. Lúc 0 đặt 18; phút 20 tải tổng 18; phút 30 an toàn 18, 1 hồ sơ hoàn thành. Cứu đơn xuồng tuần tự tắt phối hợp mất tối thiểu hai lượt, có thể dùng nhiều xuồng luân phiên nhưng không đồng thời trên hồ sơ. Nếu giảm đường B–C xuống 40cm trước đón: chỉ đặt 5+5+4=14, còn 4 chưa đặt, không mất người.
- Tối ưu: hai trạm, hai nhóm một người, ETA [[3,5],[4,12]] (hàng xuồng). Tham lam phân X1→C và X2→D, tổng 15. Tối ưu X2→C và X1→D, tổng 9. Giữ nguyên dữ liệu, khôi phục trước mỗi lượt. Cứu thêm tắt. Tổng ETA không phải tổng thời gian về trạm.

## Kiểm tra
11 phương thức MSTest mới (chưa chạy), script Python đối chiếu Floyd–Warshall và vét cạn 300 ma trận. Tất cả script cũ được chạy lại. Không có .NET SDK trong môi trường đóng gói, chưa xác nhận build hoặc UI. Không có số liệu benchmark C#; kết quả demo là oracle tính tay/Python. Bản web localhost 5194.
