# V3.3 — Phòng thực nghiệm
Menu 15 chạy năm chiến lược trên các bản sao độc lập của bộ sinh SimulationDataGenerator (25 nút, lịch đến 5 tin/phút, seed cố định). Tất cả bật cứu từng phần, độ sâu theo tải, không giới hạn trạm và không giới hạn nhiên liệu. FIFO và Greedy chỉ cứu một điểm/chuyến; MultiStop thêm cứu đa điểm; Cooperative thêm phối hợp; Optimal thêm Bitmask (có fallback). Đây là so sánh tích lũy, không phải ablation tách riêng mọi yếu tố. Không lấy bản đồ đang mở làm đầu vào. Không có sự kiện môi trường động trong benchmark này.

CSV: tổng người gồm cả tin chưa đến tại horizon; cột not_yet_safe_at_site_or_future gồm người còn tại điểm và chưa xuất hiện. Trung bình chờ đón và về trạm tính theo người đã về an toàn, không phải trung bình hồ sơ. Nhóm bị thương là tất cả người trong hồ sơ có cờ bị thương (không biết số người bị thương thật). Ô rỗng nghĩa là không có mẫu. Elapsed là thời gian mô phỏng tới Complete, NoProgress hoặc Horizon, không gọi là makespan hoàn tất nếu chưa cứu hết. Travel là tổng phút di chuyển của các xuồng. Runtime là thời gian Stopwatch của vòng mô phỏng, không gồm sinh dữ liệu. Không có đo bộ nhớ, nhiên liệu hoặc hiệu suất ghế. Số vòng DP là số lần gọi điều phối tối ưu không báo fallback, không phải số phép toán DP.

Console (3 seed 42–44, xoay thứ tự chính sách, warm-up ngoài phép đo):
`dotnet run --project Tools/CuuHo.Demo -c Release -- experiment 500 10 3000 > ketqua.csv`
Web chạy một seed / lần, 5 chính sách. Nên dùng Console Release cho phép đo chính thức. So sánh tỷ lệ cứu trước thời gian chờ vì thời gian chờ chỉ tính người đã về. Kiểm tra tỷ lệ fallback khi số hồ sơ chờ >20 hoặc xuồng rảnh >10.

Chi phí: mỗi phút có thể điều phối nhiều xuồng và nhiều lần Dijkstra; DP giới hạn O(R B 2^B), không bao gồm dựng ma trận. Tổng thời gian phụ thuộc horizon, đồ thị, số yêu cầu và số phương tiện. Không suy ra số đo từ Big-O.

Nghiệm thu: dotnet build CuuHo.sln; dotnet test CuuHo.sln; chạy Console; kiểm tra CSV và UI. Chưa chạy .NET trong môi trường đóng gói. Sửa lỗi bộ sinh cũ thiếu DangRanh=true (constructor từ chối xuồng không rảnh). Không có kết quả benchmark dựng sẵn.
