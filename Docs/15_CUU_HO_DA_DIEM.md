# V2.2 – Đặc tả chuyến cứu hộ đa điểm

## Trạng thái và bất biến
- Tin: ChoXuLy -> DaDieuPhoi (đã giữ chỗ hoặc đang trên xuồng) -> DaCuu chỉ khi trả người tại trạm. `IsOnboard(id)` phân biệt trạng thái trung gian. `Contracts.cs` giữ nguyên; không thêm enum vào hợp đồng chung.
- Một xuồng chỉ có một chuyến, tối đa một mục tiêu chưa đón và nhiều hồ sơ trên xuồng. Tải = tổng số người của các nhóm đã đón, luôn <= sức chứa. Hồ sơ đã đón không nằm trong MaxHeap hoặc chỉ mục người đang chờ. Không xóa hồ sơ khi đường bị chặn.
- Hồ sơ trùng khi đang chờ/đang tới điểm đón vẫn cập nhật theo quy tắc cũ. Khi đã đón, giữ số người/vị trí ban đầu, chỉ cập nhật tình trạng (cờ dễ tổn thương không hạ), nội dung, mức nước. Yêu cầu thay đổi số người hoặc điểm đón bị từ chối rõ ràng; không sinh hồ sơ mới. Nhóm quá sức chứa giữ chờ (không chia nhóm).
- Xuồng trống tại nút có thể hủy điểm đón và quay trạm. Không hủy chuyến chở khách, không xác nhận hoàn thành giữa đường. Tự trả người hoặc xác nhận thủ công tại trạm.

## Thuật toán
1. Max-Heap xét hồ sơ theo mức và điểm ưu tiên. Bộ điều phối lọc xuồng rảnh, đủ chỗ, có đường đến và từ điểm đón có đường về một trạm. Chọn ETA đến nhanh nhất, hòa chọn mã nhỏ.
2. Dijkstra tính đường từ nút hiện tại. Mỗi cạnh chỉ đi khi mở và đủ sâu. Khi tới điểm, đón 10 phút, tăng tải, lưu deadline của nhóm đó.
3. Nếu cho phép đi vòng, lấy các hồ sơ chờ theo thứ tự heap, tìm ứng viên đầu tiên đủ chỗ, không trùng phân công, không chở người bị thương, có đường đến và về. Tính thời gian từ hiện tại đến ứng viên + thời gian đón + đường về. Phải <= thời gian còn lại của mọi deadline hành khách đang chở. Deadline = giờ đón + min(đường về thẳng + giới hạn chậm thêm, giới hạn trên xuồng). Nhóm mới được deadline riêng, không đặt lại deadline nhóm cũ.
4. Nếu không có ứng viên hoặc đầy/đang chở người bị thương, quay trạm. Nếu bật đón trên đường về, tại mỗi nút trung gian kiểm tra các hồ sơ chờ đúng nút, vẫn tuân thủ tải và deadline. Không đi vòng trong chế độ này.
5. Về trạm gốc nếu còn đường; nếu không, xét tất cả trạm và chọn gần nhất có thể tiếp cận. Tại trạm, tự trả hoặc chờ xác nhận. Sau đó xuồng rảnh tại trạm thực tế, không dịch chuyển về trạm gốc. Nếu đường đang đi bị chặn, đứng tại chỗ; khi mở lại, đi tiếp phần còn lại. Tính lại tuyến ở nút, không dịch chuyển tức thời.

Đây là heuristic tham lam kết hợp Max-Heap và Dijkstra, không bảo đảm tối ưu toàn cục. Dijkstra cũ dùng Min-Heap và bỏ bản ghi lỗi thời; O((V+E)log(V+E)). Mỗi truy vấn đường về tối đa S lần Dijkstra (S = số trạm, ưu tiên thử trạm gốc). Chọn điểm cứu thêm quét tối đa P hồ sơ chờ; `Waiting()` xây và trích heap O(P log P), mỗi ứng viên tối đa O((S+1)(V+E)log(V+E)). Bộ nhớ chuyến O(P+B*V) ngoài đồ thị, với B xuồng. Đồng hồ Advance chia bước theo mốc đến nút hoặc đón xong; nhiều xuồng tiến cùng thời gian. Khi nhiều xuồng tranh một tin cùng thời điểm, xử lý theo thứ tự chuyến được tạo. Không dùng collection bị cấm trong Core. SpatialHash giữ chức năng tìm người ở gần độc lập; chọn cứu thêm quét heap (chưa dùng lọc SpatialHash để tránh bỏ sót ưu tiên).

## Ví dụ chạy tay (Data/MultiStop)
A-B 5, B-C 5, C-D 2; nước 60, xuồng 8 chỗ/30cm. C có 4 người, D 2, B 2. C có điểm cao nhất ngay cả khi AI thấp. D cao hơn B. Không người bị thương.

| Phút | Sự kiện | Tải | Đã về trạm |
|---:|---|---:|---:|
| 0 | Đi từ A đến C | 0 | 0 |
| 10 | Tới C | 0 | 0 |
| 20 | Đón C, đi D | 4 | 0 |
| 22 | Tới D | 4 | 0 |
| 32 | Đón D, đi B | 6 | 0 |
| 39 | Tới B | 6 | 0 |
| 49 | Đón B | 8 | 0 |
| 54 | Về A, trả người | 0 | 8 |

Đường đi C-D-B-A chậm thêm 24 phút so với về thẳng C-A, hợp lệ nếu giới hạn 25 phút. Nếu giới hạn 15 phút, đón C+D rồi về A phút 44, B vẫn chờ. Chế độ chỉ đón trên đường về: C+B, về A phút 40, D chờ. Chế độ từng điểm: 84 phút cho cả 3 nhóm, nếu điều phối tức thời. Đa điểm: 54 phút cho 3 nhóm, ít hơn 30 phút tổng nhưng nhóm C tới an toàn muộn 24 phút; vì vậy không khẳng định đa điểm tốt hơn trên mọi tiêu chí.

## Nghiệm thu
`MultiStopTests.cs`: 13 test mới về tải, về trạm, đón trên đường, giới hạn cộng dồn, người bị thương, đóng cạnh giữa đường, trạm thay thế, không còn trạm, cập nhật trên xuồng, xác nhận thủ công, quá tải, benchmark bảo toàn nhóm, chặn API hoàn thành kiểu cũ. Chưa chạy .NET.
`MultiStopBenchmark`: 500 tin / 10 xuồng / seed 42,43,44; hai chế độ cùng dữ liệu và điều phối mỗi phút, cả hai đều có hành trình về trạm. Kết quả gồm số nhóm/người hoàn thành, chờ, trên xuồng, chuyến, thời gian trung bình đến đón/về an toàn/trên xuồng (theo nhóm hoàn thành), tổng thời gian các xuồng di chuyển, makespan và runtime thật. Nếu hit_limit=true, báo kết quả chưa hoàn tất. Không có số đo giả định trong Results.
