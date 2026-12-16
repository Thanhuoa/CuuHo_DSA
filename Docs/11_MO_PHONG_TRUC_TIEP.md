# V1.2 — Mô phỏng trực tiếp song song với ứng dụng

## Mục đích
Cửa sổ Windows Forms thứ hai (modeless) cho phép xem xuồng chạy đồng thời theo các tuyến Dijkstra đã phân công. Không dùng dữ liệu riêng hoặc một bộ điều phối thứ hai: cả hai cửa sổ cùng đọc và thao tác trên đối tượng RescueDispatcher đang hoạt động. Không sửa Contracts.cs, Core, Tests hoặc bộ CSV.

## Cách chạy
1. Mở CuuHo.sln trên Visual Studio 2022 / .NET 8, chọn CuuHo.App, F5.
2. Ở Tổng quan hoặc menu trái nhấn **Mô phỏng trực tiếp**. Cửa sổ thứ hai có thể di chuyển độc lập. Nút Xếp 2 cửa sổ đặt hai cửa sổ cạnh nhau nếu diện tích làm việc đủ cho kích thước tối thiểu (1120 + 650 pixel, cao ít nhất 740 pixel); nếu không, chuyển cửa sổ bằng Alt+Tab.
3. Nhấn Điều phối tất cả trên một trong hai cửa sổ. Chọn tốc độ 1/3/6 phút mô phỏng mỗi giây, nhấn Chạy mô phỏng. Xuồng chạy đồng thời; +1 phút tiến đúng một phút khi tạm dừng. Đồng hồ UTC của Core được tiến theo timer UI (100 ms mỗi tick danh nghĩa, tốc độ thực có thể chậm hơn tùy tải).
4. Xuồng đến nơi, dừng tại đó cứu người thêm 10 phút mô phỏng. Mặc định Tự xác nhận cứu xong bật: gọi HoanThanh thật của Core, cập nhật bảng, trạng thái, số người và nhật ký trên app chính. Tắt tùy chọn để chờ xác nhận thủ công từ màn hình Điều phối. Nút xác nhận thủ công cũ vẫn cho phép xác nhận trước ETA nếu người dùng chủ động chọn (chỉ mô phỏng).
5. Thay đổi đường hoặc cập nhật tin đang cứu trên app chính: Core đánh dấu NeedsReview, hình ảnh xuồng dừng, tuyến màu cam; không tự xác nhận. Rà soát tuyến hoặc hủy phân công ở app chính, rồi nhấn Chạy mô phỏng nếu cần. Tuyến rà soát mới bắt đầu lại tại vị trí xuất phát của Core, không tiếp tục từ vị trí giữa đường (đó chỉ là tọa độ hiển thị).
6. Đóng cửa sổ mô phỏng sẽ tạm dừng và ẩn; mở lại giữ tiến độ. Khôi phục mẫu/nạp CSV mới thay bộ điều phối và xóa hoạt cảnh cũ. Đóng app chính giải phóng cửa sổ mô phỏng.

## Mốc kiểm tra chấp nhận trên Windows (chưa chạy)
- Mở mô phỏng trước khi phân công; chạy kịch bản mặc định. Khu C: X1, 10 phút di chuyển + 10 phút cứu. Khu D: X3, 13 + 10 phút. Khu F: hồ sơ 4 vẫn chờ, không mất tin. X2 vẫn rảnh.
- Tại +4 phút, X1/X3 đến B; +10 phút X1 tới C; +13 phút X3 tới D. Với tự xác nhận, +20 phút cứu 4/7 người; +23 phút cứu 6/7. Cả hai cửa sổ phải đồng bộ. Đây là mốc dự kiến tính từ dữ liệu mẫu, không phải kết quả chạy UI.
- Tạm dừng: đồng hồ không tự tăng. Bước +1 phút chỉ tiến một lần. Thử cả 3 tốc độ; tắt tự xác nhận và kiểm tra chờ xác nhận.
- Chặn đường B-C giữa nhiệm vụ: kiểm tra tuyến cam, giữ vị trí hoạt cảnh, không hoàn thành tự động. Rà soát lại: X1 có tuyến A-C 15 phút, X3 A-C-D 18 phút nếu còn đủ sức chứa; chạy lại từ A. Hủy nhiệm vụ: xuồng rảnh ở nút xuất phát, tin trở về hàng chờ.
- Nhập lại số điện thoại trong nhiệm vụ: một hồ sơ, cần rà soát; không tự hoàn thành. Nạp lại CSV: không còn xuồng/tuyến từ phiên trước.
- Thử đường trọng số 0, xuất phát trùng đích, không có đường, nhiều xuồng cùng nút; không chia cho 0, không tự tạo tuyến mới.

## Thiết kế và giới hạn
- RescueSimulationForm.cs: Track chứa tham chiếu Mission, Route, mốc bắt đầu, thời lượng từng cạnh và tiến độ; mỗi tick nội suy tuyến tính trên đoạn đường (hai nửa nếu cần bẻ cạnh để tránh nút giữa). Cạnh song song chọn cạnh hợp lệ có thời gian nhỏ nhất; TuyenDuong chỉ lưu chuỗi nút, không lưu ID cạnh.
- Khi lần đầu mở mô phỏng sau khi đã phân công, hoạt cảnh bắt đầu tại thời điểm mở, không suy diễn chuyển động trước đó. Sau khi mở, +5 phút ở app chính cũng tiến đồng hồ và cập nhật vị trí; tự hoàn thành chỉ thực hiện khi tick hoặc bước +1 phút.
- Timer chạy cùng luồng UI, không đa luồng; không dùng GPS, địa hình thật, vật lý lũ, chuyến về trạm hoặc mô phỏng đón từng người. Mỗi nhóm được tính cứu xong khi Core xác nhận. Không tự phân công đợt mới sau khi xuồng rảnh; người điều phối nhấn Điều phối tất cả tiếp.
- Vị trí Xuong.NutHienTai trong Core vẫn là nút xuất phát cho đến khi hoàn thành. Vị trí chuyển động chỉ là trình bày; khi hủy hoặc rà soát, mô hình quay về nút xuất phát. Cửa sổ app chính hiển thị trạng thái nghiệp vụ, không phải bản đồ động.
- Thay đổi chỉ ở tầng App và tài liệu. Đã kiểm tra tĩnh, đối chiếu dữ liệu mẫu; chưa build/test WinForms do môi trường không có .NET SDK/Windows.
