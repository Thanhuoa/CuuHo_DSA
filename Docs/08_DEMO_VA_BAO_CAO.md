# GĐ6–GĐ7: Kịch bản demo, báo cáo và đánh giá

## Kịch bản demo 8–10 phút
1. Khởi động app. Nạp mẫu: 4 sự kiện, 3 hồ sơ, 7 người. Giải thích queue và băm phát hiện trùng SĐT.
2. Chọn Tiếp nhận/ưu tiên. Chỉ hồ sơ ID1,2,4. Tiến 15 phút (từ 08:03 đến 08:18 địa phương) hoặc thêm bước 5 phút nữa; điểm tăng theo tuổi tin. Nhập tin ID mới với SĐT 0000000001, giữ khu C, 4 người, bị thương; quan sát ID1 không đổi. Nếu sửa khác dữ liệu, nạp lại mẫu trước bước 3.
3. Tab Điều phối: chọn Điều phối tất cả khả thi. Kỳ vọng C→xuồng 1 (10p), D→xuồng 3 (13p), F giữ chờ với lý do. Tab bản đồ cho thấy hai tuyến.
4. Chặn đường R2 (ID 2) hoặc đổi nước dưới ngưỡng, thấy nhiệm vụ cần rà soát. Chọn rà soát hoặc hủy; nạp lại mẫu nếu muốn trở lại tình huống chuẩn. Đừng xác nhận nhiệm vụ đang cần rà soát.
5. Chọn BFS 30 cm: D,F; 15 cm: F. Tìm gần X=200 Y=0 R=150: C,D nếu chưa hoàn thành. Phân biệt khoảng cách Euclid và đường đi được.
6. Tải 5kg: 2 món, 16 điểm. Truy vết DP.
7. Xác nhận hai nhiệm vụ hoàn thành khi hợp lệ; 6 người cứu, 1 còn chờ. Tra nhật ký theo thời gian UTC. Xem AI và phân biệt mức quy tắc với nhãn AI.
8. Mở CSV benchmark và TRX thực sau khi chạy RunAll.ps1. Không sử dụng số liệu mô phỏng tính tay làm số đo hiệu năng.

## Dàn ý báo cáo BTL
1. Mở đầu: vấn đề, mục tiêu, phạm vi giả lập và giả định. 2. Đặc tả đầu vào/đầu ra, quy tắc chống trùng, mức ưu tiên. 3. Kiến trúc 4 project, Contracts gốc và phân công. 4. Cài đặt Queue, Hash, Heap. 5. Đồ thị, Dijkstra, BFS, Spatial Hash. 6. AVL, DP, Naive Bayes. 7. Tích hợp, giao diện, kịch bản demo. 8. Kiểm thử, so với oracle, benchmark và AI. 9. Hạn chế, kết luận, hướng phát triển. Phụ lục: code, CSV, log TRX, cấu hình máy, lệnh chạy, phân công và minh chứng đóng góp.

## Phương pháp benchmark
- Chạy Release, cùng máy, ghi dotnet --info, phiên bản Windows, CPU/RAM, tắt tải nền nếu có thể. Warmup mô phỏng nhỏ trước. Thử 100, 500, 1000 tin với 10 xuồng, 3 seed 42–44. Mỗi seed tạo bản đồ lưới 25 nút, hai trạm, đường đều đủ nước, tin 1–6 người, thời điểm xuất hiện theo nhóm 5/phút. Mỗi chính sách tạo dữ liệu lại từ cùng seed. Cả hai đều xét tin khả thi tiếp theo, chính sách FIFO không chặn đầu hàng; AI không train trong benchmark để cố định tác động AI. Hoàn thành sau ETA+10 phút; không quay trạm. Dùng Stopwatch cho thời gian vòng mô phỏng (không bao gồm tạo input). Thứ tự chạy luân phiên theo seed, báo cáo mỗi lần và median/mean, không kết luận từ một lần đo.
- Chỉ tiêu: completed/ waiting, mean_wait (phút mô phỏng từ tiếp nhận đến phân công, trên tin được phân công/hoàn thành); mean_high_at_arrival_wait (nhóm có mức Cao cố định lúc tiếp nhận để so sánh đúng cohort); mean_injured_wait; makespan; runtime_ms (thời gian CPU/đồng hồ thực). Nếu nhóm rỗng quy ước 0, cần ghi rõ không có mẫu. Benchmark không mô phỏng mạng hay tài nguyên thực; kết quả chỉ có giá trị trong kịch bản.
- Benchmark cấu trúc: 1k,10k,100k phần tử, 3 lần; Queue thêm/lấy, Hash thêm/tra, Max/Min heap thêm/lấy; input thứ tự xác định, thời gian đơn vị ms. Lần đầu có thể gồm JIT, ghi rõ khi phân tích. Đây là phép đo workload, không phải từng thao tác đơn lẻ. Không so tuyệt đối giữa workload khác nhau.

## AI
Data gốc 6 câu train/3 câu test dùng demo; Data/AI_Expanded 36 câu train/18 câu test (12/6 mỗi nhãn), các câu tự tạo, tách ID và nội dung. Cả hai bộ đều quá nhỏ/đơn giản để kết luận ứng dụng thực tế. CLI ai và ai-expanded thực sự gọi HuanLuyen/DuDoan, sinh ma trận và P/R/F1 theo nhãn + Macro. Không đưa test vào train; không điều chỉnh model dựa trên test nếu dùng như holdout. Không so AI với quyết định cứu hộ thực tế.

## Bảng kết quả (điền từ Results, chưa đo trong môi trường tạo mã)
| Cỡ dữ liệu | Seed | Policy | Completed | Mean wait | Mean injured wait | Runtime ms |
|---|---|---|---|---|---|---|
| 500 | 42 | FIFO | — | — | — | — |
| 500 | 42 | Max-Heap | — | — | — | — |

Ma trận AI (hàng thực, cột dự đoán):
| | Thap | TrungBinh | Cao |
|---|---|---|---|
| Thap | — | — | — |
| TrungBinh | — | — | — |
| Cao | — | — | — |

## Câu hỏi bảo vệ 10 thành viên
| TV | Câu hỏi 1 / gợi ý | Câu hỏi 2 / gợi ý |
|---|---|---|
| 1 | Tin trùng giữ gì? ID, giờ đầu, trạng thái; snapshot thay. | Tin ưu tiên cao không có xuồng? deferred, tiếp tục, khôi phục. |
| 2 | Queue vòng khác mảng dịch? head modulo, không dịch O(n). | Rehash khi nào? tải >0,75, băm lại mọi khóa. |
| 3 | Tại sao MaxHeap? lấy max O(log n), không sort toàn bộ mỗi lần. | Sửa ưu tiên? chỉ mục ID, thay và sift lên/xuống. |
| 4 | Vì sao danh sách kề? lưu O(V+E) thích hợp đồ thị thưa. | Hai chiều cập nhật thế nào? hai danh sách cùng tham chiếu một cạnh. |
| 5 | Dijkstra cần trọng số gì? hữu hạn, không âm. | Entry heap cũ? kiểm dist khi pop, bỏ bản cũ. |
| 6 | BFS đa nguồn? đẩy mọi trạm cùng lúc. | Lưới tọa độ âm? floor, không ép int trực tiếp; lọc Euclid. |
| 7 | Vì sao 0/1? mỗi món chỉ dùng một lần; hàng i dựa hàng i-1. | Truy vết? dp đổi thì chọn, giảm w, lùi i. |
| 8 | Vì sao AVL? cân bằng chiều cao, O(log k) tìm/chèn. | Trùng thời gian và ID? lưu List sự kiện tại một khóa. |
| 9 | So sánh công bằng? seed, dữ liệu, số xuồng, quy tắc giống nhau. | CSV số 0 đầu? giữ string; ngày chuyển UTC. |
| 10 | Laplace giải quyết gì? xác suất từ chưa xuất hiện trong lớp. | Vì sao log? tránh tích nhiều số nhỏ; AI không hạ mức bị thương. |

## Tiêu chí nghiệm thu cuối
Build Release thành công; mọi MSTest chạy pass; demo mẫu xác nhận đúng; thay nước/chặn đường không làm mất tin; benchmark và AI có log thật; kiểm tra Designer/UI trên Windows; 10 thành viên hiểu code của mình. Chỉ gọi bản chính thức đã nghiệm thu sau khi các bước này được xác nhận.
