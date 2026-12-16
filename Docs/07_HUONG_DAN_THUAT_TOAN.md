# Hướng dẫn thuật toán và ví dụ chạy tay (GĐ2–GĐ5)

## GĐ2 — TV2, TV3, TV5
| File (Core/Structures) | Cơ chế | Độ phức tạp | Ví dụ |
|---|---|---|---|
| CircularQueue.cs | Mảng vòng, head và số lượng; tăng gấp đôi, sao chép đúng thứ tự | Thêm/lấy O(1) amortized; tăng mảng O(n), bộ nhớ O(n) | capacity=3, thêm 1,2,3; lấy 1; thêm 4 vào ô đầu; lấy 2,3,4 |
| ChainedHashTable.cs | Bucket là đầu danh sách đơn; cập nhật khóa cũ; rehash khi tải >0,75 | Trung bình O(1) amortized, xấu nhất O(n), rehash O(n+m), bộ nhớ O(n+m) | hash 1 và 9 cùng bucket 8, móc xích; ghi đè 1 không tăng count |
| BinaryHeap.cs, MaxHeap.cs | So khóa ưu tiên và tie-break; tùy chọn ánh xạ ID→index bằng bảng băm tự viết. Them cùng ID = thay phần tử và sift lên/xuống | Thêm/lấy/cập nhật O(log n) kỳ vọng/amortized; Build O(n) kỳ vọng; bộ nhớ O(n) | ID1=5, ID2=8, ID1 cập nhật=10; chỉ lấy ID1=10 rồi ID2=8 |
| MinHeap.cs | Cùng cấu trúc nhưng ưu tiên thấp nhất; cho phép nhiều entry cùng đỉnh | O(log n) amortized mỗi lần thêm/lấy | (A,0), (C,15), (B,4), (C,10); lấy A,B,C10,C15; Dijkstra bỏ C15 |

Không dùng các collection chuẩn bị cấm trong Core. IEqualityComparer chỉ là công cụ so sánh/hash, không phải bảng băm. List làm mảng động chứa dữ liệu. Các collection chuẩn ở Tests chỉ làm oracle.

## GĐ3 — TV4, TV5, TV6
- RescueGraph.cs: danh sách kề; mỗi cạnh hai chiều dùng chung đối tượng DoanDuong. Chặn một đường ảnh hưởng cả hai hướng. Nút liên tục 0..V-1. Thêm nút/cạnh trung bình amortized O(1), cập nhật đường trung bình O(1); lưu O(V+E).
- Dijkstra.cs: dist[]=∞, prev[]=-1, dist[start]=0; lấy min, bỏ entry cũ, relax cạnh đủ nước và không chặn. Truy vết ngược rồi đảo danh sách. O((V+E) log(V+E)) thời gian, O(V+E) bộ nhớ phụ trong biến thể heap có entry cũ. Không có đường: TimThay=false, TongPhut=∞. Cùng nút: [nút], 0 phút. Ví dụ A-B 4, B-C 6, A-C 15; A-C tối ưu 10. Với xuồng 30cm, cạnh C-D 20cm không hợp lệ.
- MultiSourceBfs.cs: đánh dấu/tống tất cả trạm vào Queue, lan theo cạnh hợp lệ; nút chưa thấy là cô lập theo ngưỡng. O(V+E) thời gian, O(V) bộ nhớ phụ. Từ A và E, 30cm => D,F; 15cm => F. Nếu không có trạm, tất cả nút chưa tới được.
- SpatialHashGrid.cs: (floor(X/100),floor(Y/100)), ví dụ x=-1 thuộc ô -1, không phải 0. Tra các ô giao hộp bao bán kính, lọc khoảng cách Euclid gồm biên. Trung bình O(c+k) với c ô xét, k ứng viên; truy vấn lớn chuyển sang duyệt ô có dữ liệu. Xóa quét bucket và danh sách ô khi ô rỗng (xấu nhất O(n)); lưu O(n+m). Tìm gần (200,0) bán kính 150m gồm C,D; không có nghĩa là có đường đi.

## GĐ4 — TV7, TV8, TV10
- KnapsackSolver.cs: dp[i,w] = max(dp[i-1,w], dp[i-1,w-weight]+value) nếu đủ chỗ; nếu hòa ưu tiên không lấy vật phẩm hiện tại. Truy vết từ i=n, nếu giá trị thay đổi thì lấy món và giảm w. Cho phép hàng khối lượng 0 chọn tối đa một lần. O(n(W+1)) thời gian/bộ nhớ; giới hạn 10 triệu ô để tránh hết RAM. W=5, vật phẩm (2,6),(3,10),(4,12): chọn hai món đầu, 16 điểm.
- AvlTree.cs: khóa thời điểm UTC + Id; so thời gian trước, Id sau. Khi trùng khóa append sự kiện vào List. Chênh chiều cao vượt 1 thì LL/RR/LR/RL; ví dụ thêm 3,2,1 cùng thời gian, xoay phải ở 3 thành gốc 2. Chèn O(log k) với k khóa khác nhau, tra khoảng O(log k+r) với r số sự kiện trả về (và khóa liên quan); bộ nhớ O(tổng sự kiện).
- NaiveBayesClassifier.cs: tách token chữ/số Unicode lowercase, không tách từ tiếng Việt theo ngôn ngữ học. Vocab tự băm; prior = số văn bản lớp/tổng; likelihood = (count+1)/(total tokens lớp+|V|); cộng log theo từng token. Từ ngoài vocab bị bỏ qua; văn bản không có token hợp lệ dùng prior; hòa chọn Cao trước, rồi TrungBinh, Thap. Với lớp Cao có 2 token “thương”, tổng 2, vocab 4: P(thương|Cao)=3/6, từ không xuất hiện trong Cao nhưng có trong vocab là 1/6. Huấn luyện O(T+C*V) kỳ vọng, dự đoán O(C*L) kỳ vọng, bộ nhớ O(C*V); C=3. AI chưa train trả Thap (0 điểm AI); nhãn không thay mức Cao bắt buộc.
- AiEvaluation.cs: ma trận hàng thực tế, cột dự đoán, nhãn Thap/TrungBinh/Cao; Precision=TP/(TP+FP), Recall=TP/(TP+FN), F1=2PR/(P+R); mẫu số 0 quy ước 0. Macro là trung bình ba nhãn.

## GĐ5 — TV1, TV9
- CsvReader.cs: đọc UTF-8 BOM, header chính xác, TextFieldParser của .NET xử lý trường ngoặc kép; bool 0/1; số invariant; giờ có offset chuyển UTC. Không dùng thư viện ngoài cho thuật toán. Mã tin trong CSV là mã sự kiện; phát lại cùng ID được bỏ qua, kể cả nếu payload khác (giả định ID duy nhất). Nạp theo thời gian không giảm.
- RescueDispatcher.cs: Queue nhận sự kiện; bảng băm SĐT→hồ sơ đang hoạt động; giữ ID/giờ ban đầu, sửa snapshot, cập nhật MaxHeap theo ID và chỉ mục không gian; hồ sơ hoàn thành bị bỏ khỏi chỉ mục hoạt động nhưng còn lịch sử. Mức = Cao nếu bị thương hoặc >=75; TrungBinh >=35; còn lại Thap. Khóa Heap=1000*mức+điểm; hòa giờ đầu rồi ID. Điểm tối đa 230 nên không vượt biên mức. Rebuild trước mỗi vòng để phản ánh thời gian chờ; chi phí scan toàn bộ h hồ sơ + heapify n hồ sơ chờ O(h+n) kỳ vọng. UI xem hàng chờ bằng lấy n phần tử rồi rebuild O(h+n log n) kỳ vọng. Với mỗi vòng, xét tối đa n hồ sơ, b xuồng; xấu nhất O(h+n log n + n*b*(V+E)log(V+E)). Không phù hợp đưa vào deferred, khôi phục khi thoát; false nếu không có phân công. Tie ETA chọn Id xuồng nhỏ. FIFO dùng Queue vòng, cùng cơ chế skip tin không khả thi. Mỗi lần gọi trả tối đa một phân công.
- Mỗi lần cập nhật tin đang điều phối hoặc sửa đường sẽ gắn cờ rà soát nhiệm vụ (thận trọng, có thể rộng hơn cần thiết); không tự hủy; Review tính lại tuyến từ nút xuất phát, Cancel giải phóng xuồng; HoanThanh kiểm tra cặp và cờ. Mô phỏng không định vị xuồng trên cạnh.
- SimulationEngine.cs: lịch sự kiện đến/hoàn thành; bước nhảy thời gian tới sự kiện kế tiếp; xử lý hoàn thành rồi đến tin rồi điều phối. Xuồng bận ETA+10 phút, sau đó ở nút cứu, không quay trạm. Cùng seed tạo cùng dữ liệu cho FIFO/heap. Không tự động tách nhóm.

## Kịch bản mẫu tính tay (không phải log chạy C#)
4 dòng cầu cứu hợp nhất thành ID1 (C, 4 người, có bị thương), ID2 (D, 2 người), ID4 (F, 1 người). ID1 có 141 điểm trước điểm AI lúc 08:20; nếu AI Cao =151. Nhãn thật từ classifier có thể khác giả định GĐ1. Chọn xuồng 1 đến C trong 10 phút, xuồng 3 đến D trong 13 phút, F không có đường giữ chờ. Xác nhận hoàn thành hai nhiệm vụ: 6/7 người. Cảnh báo BFS 30cm là D và F, dù xuồng 15cm đi được D. Knapsack 5kg: nước và lương khô. Nhật ký lưu tiếp nhận, cập nhật, phân công, lý do chờ, hoàn thành.
