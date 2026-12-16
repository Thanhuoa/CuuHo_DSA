# V2.4–V2.5 — Lịch sự kiện và cứu hộ từng phần

Chỉ mô phỏng học tập. Không đổi Contracts.cs. Bản đồ 20 điểm và các kịch bản cũ vẫn giữ nguyên. Cổng 5192.

## 1. Lũ biến động (V2.4)
`FloodTimeline.cs` quản lý lịch bằng Min-Heap tự cài đặt. Khóa chính là thời điểm tương đối so với đầu phiên; cùng giờ theo ID đăng ký tăng dần. `BinaryHeap.TryPeek` xem đầu O(1), thêm/lấy O(log E), E số sự kiện đang chờ. Danh sách Entry giữ lịch sử O(E_total). Ba loại: đổi độ sâu/chặn mở đường, đổi mức nước hồ sơ, tin cầu cứu xuất hiện. Tin mới lấy giờ phát sinh, không xuất hiện trước mốc. Sự kiện không áp dụng được (ví dụ hồ sơ đã cứu) có kết quả lỗi và ghi AVL; sự kiện khác vẫn xử lý. Không dự báo thời tiết hay kết nối dữ liệu thật.

`Advance` chia bước thời gian tại mốc sự kiện và nhịp tự điều phối 1 phút; nếu trùng mốc đến/đón/trả thì hoàn tất chuyển động đến mốc trước, áp dụng sự kiện theo ID, rà soát, rồi xét điều phối. Không làm mất tải khi nước rút/chặn đường. Nếu đang ở giữa cạnh, giữ tiến độ đến khi cạnh đi được; khi ở nút có thể tính tuyến khác. Một sự kiện không có nghĩa là phải tự đổi hướng khi ở giữa cạnh. Tự điều phối chỉ chạy khi bật, thử ở nhịp 1 phút và sau sự kiện. Bước tiến thời gian không vượt 10080 phút. Không có persistence, tự sinh lũ ngẫu nhiên hay hủy sự kiện đã hẹn trong UI.

Demo lũ động dùng LoadDepth: A-C 15 phút / 50cm, đi rỗng A-B-C 10 phút. 4 người cần 38cm. Lịch: phút 12 tin mới tại B; 21 A-C xuống 37cm; 28 A-C lên 50cm; 38 C-D lên 50cm; 50 A-B lên 40cm. Cứu C: phút 20 đón, 21 đã đi 1 phút trên A-C, 21–28 dừng, 28 đi tiếp 14 phút, 42 về trạm. Hai sự kiện nâng nước sau đó để các nhóm khác có thể được xét. Mốc này tính tay, chưa chạy Blazor.

## 2. Cứu từng phần (V2.5)
Hồ sơ vẫn lưu số người tổng gốc `Tin.SoNguoi`. Bảng băm tự cài đặt lưu số đã về và số đang chở theo ID; `AtSiteCount=SoNguoi-DeliveredCount-CarriedCount`. Đặt chỗ bằng `Mission.PickupCount`, còn trên xuồng bằng `Passenger.Count`. Chỉ một xuồng giữ hồ sơ trong một thời điểm (kể cả chờ về). Phần chưa cứu không được giao xuồng khác cho tới lúc lượt hiện tại trả người; vẫn hiển thị còn tại điểm và có thể tìm gần. Khi trả, cập nhật số đã về, đưa hồ sơ còn người trở lại Max-Heap/FIFO, không tạo bản sao. Chỉ DaCuu khi đủ toàn bộ. Tin trùng giữ mã, giờ ban đầu; sau bắt đầu cứu từng phần không sửa tổng hoặc điểm đón, chỉ sửa tình trạng. Không quản lý danh tính cá nhân hay số người bị thương chi tiết; cờ bị thương được dùng cho cả nhóm và ưu tiên đưa về trạm. Điểm ưu tiên vẫn dùng tổng nhóm gốc và thời gian đầu để duy trì tính nhất quán với công thức GĐ1.

`FeasibleCount` lấy giới hạn min(số còn tại điểm, số ghế còn). Với độ sâu H0+2*N, tập cạnh đi được giảm khi N tăng. Tính tồn tại đường về một trạm là đơn điệu, nên tìm nhị phân số người lớn nhất có thể đón; mỗi lần thử gọi Dijkstra về trạm gốc hoặc trạm thay thế. Độ phức tạp tối đa O(log K * S * (V+E)log(V+E)) cho mỗi ứng viên (K số ghế có thể dùng, S số trạm). Khi bật cứu từng phần, trong cùng một hồ sơ chọn xuồng đón nhiều nhất, nếu bằng thì ETA nhỏ nhất, rồi ID nhỏ nhất. Tắt cứu từng phần thì giữ quy tắc đủ cả nhóm, đến nhanh nhất. Cứu đa điểm vẫn duyệt hồ sơ theo ưu tiên, kiểm tra tải mới và deadline của hành khách; chọn tải khả thi lớn nhất rồi kiểm tra deadline, nếu quá giới hạn bỏ ứng viên (không tối ưu toàn cục). Các giới hạn không phải đảm bảo an toàn thực tế.

Demo `Data/PartialPickup`: 13 người tại C, 1 xuồng 8 chỗ, đường 60cm; đường A-B-C 10 phút, mỗi lượt đón 10 phút, trả tức thời. Bật cứu từng phần, tắt đi vòng, bật tự điều phối và tự trả. Các mốc dự kiến:

| Phút | Tại điểm | Trên xuồng | Về trạm |
|---:|---:|---:|---:|
|0|13|0|0|
|20|5|8|0|
|30|5|0|8|
|50|0|5|8|
|60|0|0|13|

Nếu đường B-C sâu 40cm, chỉ đón tối đa 5 (30+2*5=40); 31cm không thể cứu cả một người. Bản đồ 20 điểm mặc định bật cứu từng phần; nhóm 9 người không còn mặc định bị loại chỉ vì vượt sức chứa, vẫn cần đường đi và về. Mẫu 6 điểm/đa điểm/độ sâu gốc tắt tùy chọn này mặc định để giữ kết quả trước. Chuyển chế độ khi chuyến đã bắt đầu không hủy người trên xuồng hay đặt chỗ hiện có; khi rà soát có thể tính lại số ghế đặt trước.

## 3. Kiểm thử
`PartialPickupTests.cs` (8 phương thức): bảo toàn số người, tắt chia, nước giới hạn tải, không đường về, chống giao trùng, cập nhật trùng, thay đổi nước trước đón, giữa đường.
`FloodTimelineTests.cs` (8 phương thức): thứ tự, snapshot, ưu tiên, dừng/khôi phục, bước lớn/nhỏ, cadence tự điều phối, lỗi sự kiện, dữ liệu sai.
`Scripts/check_dynamic_partial_oracle.py`: Floyd–Warshall trên CSV, các mốc tính tay. Kết quả không thay thế MSTest. Chạy `dotnet test CuuHo.Tests/CuuHo.Tests.csproj -c Release` trên .NET 8; chưa chạy tại môi trường tạo mã.

## 4. Hướng tiếp theo
V2.6 trọng số thời gian phụ thuộc tải và dòng nước (cần thống nhất quy tắc hai chiều); V2.7 tối ưu ghép xuồng–tin toàn đội với ưu tiên, đối chiếu vét cạn; V2.8 tài nguyên trạm và lưu/phát lại phiên. Đo benchmark người chờ, người về trạm, thời gian trên xuồng, tổng chuyến trước khi chốt chính thức. Benchmark `multistop` hiện vẫn so sánh từng điểm/đa điểm với chia nhóm tắt, không phải benchmark V2.5. Cần bổ sung benchmark riêng cho cứu từng phần và sự kiện động trước báo cáo.
