# V3.6 – Phòng giải thuật nâng cao

## Phạm vi
- Giữ nguyên Contracts.cs, dữ liệu CSV, điều phối, Web replay và benchmark V3.5.
- Menu 17: phòng Queue/Heap/Hash hiện có và 5 tab mới; menu 09 giữ Dijkstra.
- Mỗi tab dùng cấu trúc Core thật, dữ liệu demo độc lập (không sửa phiên điều phối). Các truy vết được tạo khi chạy demo, không bật trên đường xử lý điều phối thông thường.
- Cổng HTTP 5201. .NET 8, C# 12. Không thêm thư viện ngoài.

## Cách thử
| Tab | Thao tác | Kết quả kỳ vọng |
|---|---|---|
| AVL | Chọn LL/RR/LR/RL rồi Thử phép xoay | Gốc 20, con 10/30, chiều cao 2, cân bằng 0 ở gốc. Log ghi đúng loại xoay. Chèn ID 20 lần nữa: số sự kiện khóa 20 tăng, không tạo nút mới. |
| BFS | Ngưỡng 30, chặn 4–2 | Nguồn 0,4; thứ tự lấy 0,4,1; cô lập 2,3,5. |
| BFS | Mở 4–2, ngưỡng 30 | Thứ tự lấy 0,4,1,2,3; chỉ 5 cô lập. |
| Knapsack | Tải 5 kg, Tính bảng DP, Toàn bảng | Nước (2kg,6đ) và thực phẩm (3kg,10đ), tổng 16 điểm. |
| Spatial Hash | X=50, Y=50, R=80 | Hồ sơ 1,2,3,6; 4 và 5 ngoài vòng tròn. Ô của hồ sơ 1 có x=-1. |
| Naive Bayes | "bị thương cần cứu ngay" | Cao; log-score là tổng log-prior và các đóng góp từ token. |
| Naive Bayes | "zzz" | Bỏ qua token ngoài từ vựng; prior bằng nhau nên chọn Cao theo quy tắc hòa điểm gốc. |

## API bổ sung (không sửa interface)
- `AvlTree.GhiWithTrace`, `Snapshot`: chèn qua cùng hàm Insert; ghi xoay LL/RR/LR/RL. Snapshot đường dẫn L/R, cao độ, balance và số sự kiện; không lộ Node nội bộ. AVL demo chỉ chèn (không hỗ trợ xóa AVL), cùng timestamp, giới hạn 32 lần chèn.
- `MultiSourceBfs.Trace`: dùng chung Run với `TimNutCoLap`. Mỗi bước lưu nút lấy ra, nút vừa phát hiện, hàng đợi sau bước và mảng lớp. BFS gốc O(V+E), bộ nhớ O(V); trace O(V²+E) thời gian và O(V²) bộ nhớ trong trường hợp xấu nhất. Demo 6 nút.
- `KnapsackSolver.Trace`: dùng chung Solve, giữ bảng DP và các chỉ số được chọn. O(nW) thời gian/bộ nhớ (chính xác O((n+1)(W+1))). Demo 4 món, W=0..20. Hiển thị dần từng hàng đã tính; không chạy lại mỗi bước. Bảng kết quả chọn món là kết quả cuối.
- `SpatialHashGrid.Trace`, `Snapshot`: tìm trên cùng Search; ghi các ô gọi Scan, gồm cả ô rỗng ở nhánh duyệt hình chữ nhật; nhánh tối ưu chỉ duyệt ô có dữ liệu. Tìm theo Euclid sau lọc ô, không phải toàn bộ ô đều là kết quả. Demo ô 100m, sáu hồ sơ cố định. Chi phí phụ thuộc số ô và ứng viên, có thể O(n) hồ sơ; lưu danh sách ô bổ sung khi trace.
- `NaiveBayesClassifier.Trace`: dùng chung Score, lưu log-prior, số lượng từ mỗi nhãn, log đóng góp theo token (kể cả lặp), log-score và nhãn. Dữ liệu 6 câu giả lập độc lập, không đo accuracy từ demo. Token ngoài vocab bỏ qua; Laplace chỉ áp dụng token trong vocab; log-score không phải xác suất chuẩn hóa. O(T) kỳ vọng với 3 nhãn và T token (còn chi phí tokenizer); trace O(T) bản ghi.

## Nghiệm thu
Chạy tại thư mục gốc bằng PowerShell:
```
dotnet build CuuHo.sln -c Release
dotnet test CuuHo.sln -c Release
dotnet test CuuHo.Tests -c Release --filter FullyQualifiedName~AdvancedLabTests
dotnet run --project CuuHo.Web
```
Mở http://localhost:5201. Kiểm tra từng tab theo bảng và quay về menu điều phối để bảo đảm không thay đổi hồ sơ. Sáu phương thức kiểm thử mới (9 trường hợp, tính cả 4 DataRow AVL). Các phép đối chiếu Python là kiểm tra dữ liệu và kết quả kỳ vọng độc lập; không thay thế thực thi C# hoặc kiểm thử Razor.

## Giới hạn
- Không có .NET SDK trong môi trường đóng gói: chưa build/test C# và chưa chạy Web.
- Trace là dữ liệu giáo dục; không phải replay từng thao tác của tất cả cấu trúc trong phiên sống. AVL minh họa cây sau thao tác, chưa có hoạt ảnh xoay trước/sau từng bước. Naive Bayes hiển thị log-score, không khẳng định độ tin cậy thực tế.
- Chưa mở rộng checkpoint, chưa thêm nghiệp vụ cứu hộ mới.
