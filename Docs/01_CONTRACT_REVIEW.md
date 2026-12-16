# Rà soát Contracts.cs — GĐ1 v2, chờ duyệt
2 enum, 6 class, 13 interface. Giữ nguyên file gốc. Namespace CuuHoLuLut.Contracts. Các tên lớp triển khai dự kiến, chưa phải code GĐ2.
| Interface gốc | Lớp dự kiến | TV |
|---|---|---|
| IHangDoi<T> | CircularQueue<T> | 2 |
| IBangBam<TKey,TValue> | ChainedHashTable<TKey,TValue> | 2 |
| IHangUuTien<T> | MaxHeap<T>, MinHeap<T> | 3,5 |
| ITinhDiemUuTien | PriorityCalculator | 3 |
| IDoThi | RescueGraph | 4 |
| ITimDuong | Dijkstra | 5 |
| IPhatHienCoLap | MultiSourceBfs | 6 |
| IChiMucKhongGian | SpatialHashGrid | 6 |
| IXepHang | KnapsackSolver | 7 |
| INhatKy | AvlJournal | 8 |
| IPhanLoaiKhanCap | NaiveBayesClassifier | 10 |
| IDieuPhoi | RescueDispatcher | 1 |
| INguonDuLieu | CsvDataSource | 9 |

- TinCauCuu dùng Id int, NutGiaoId int, X/Y double, cờ CoTreEm/CoNguoiGia/CoNguoiBiThuong bool. NhanAI không đồng nghĩa mức nghiệp vụ; suy ra mức bằng hàm Core từ DiemUuTien và cờ bị thương. ThoiDiem là lúc tiếp nhận đầu, cập nhật cuối ghi nhật ký và metadata Core nếu cần.
- IHangUuTien chỉ có Them/ThuLay/SoLuong: MaxHeap cụ thể bổ sung cập nhật theo ID (selector khóa tùy kiểu, bảng băm tự viết), tie-break theo thời gian/ID cho tin. Heap tổng quát không bắt buộc khóa duy nhất, MinHeap được phép nhiều entry cho một nút. Không sửa interface.
- IDieuPhoi trả bool cho một lần phân công thành công: bổ sung ở Core danh sách lý do hoãn theo tin, phương thức đọc snapshot; out khi false quy ước default! và không được sử dụng. HoanThanh phải kiểm tra cặp tin/xuồng; bảng băm Core lưu phân công. IDieuPhoi không có hủy; nếu cần thêm ở lớp cụ thể sau duyệt.
- IDoThi.CacDuongKe trả IEnumerable, foreach trực tiếp, không LINQ. Mỗi cạnh lưu chung một DoanDuong cho cả hai đầu; xác định nút đối diện từ TuNut/DenNut. Id nút liên tục từ 0; trọng số double hữu hạn >=0 (chấp nhận 0); đường không tới: TimThay=false, TongPhut=PositiveInfinity, CacNut rỗng.
- IPhatHienCoLap nhận Xuong loaiXuong: dùng ngưỡng của loại xuồng truyền vào; không xét vị trí, trạng thái hoặc sức chứa của mẫu. IChiMucKhongGian chỉ Them/Xoa/TimGan: cập nhật xóa theo ID trước khi sửa tọa độ rồi thêm lại, quản lý chỉ mục ID -> ô; chỉ giữ hồ sơ chưa cứu xong.
- HangCuuTro không có ID: mỗi chỉ số mảng là một vật phẩm; trả đúng đối tượng đã chọn. INguonDuLieu chỉ đọc bốn file chính; thêm DocHang/DocMauAI vào lớp cụ thể. INhatKy trả List<string> theo thứ tự khóa; khóa trùng append, không ghi đè. Thời gian nội bộ UTC DateTime, giao diện hiển thị +07:00.
- Không thay đổi Contracts.cs. Các mở rộng trên và quy tắc CSV/điểm cần xác nhận trước GĐ2. Chưa compile/runtime test.
