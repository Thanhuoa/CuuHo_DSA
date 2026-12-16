# Phân công 10 thành viên theo Contracts.cs
| TV | Trách nhiệm |
|---|---|
| 1 | Trưởng nhóm, IDieuPhoi, tích hợp và chủ trì WinForms |
| 2 | IHangDoi, IBangBam |
| 3 | MaxHeap, ITinhDiemUuTien |
| 4 | IDoThi |
| 5 | MinHeap, ITimDuong |
| 6 | IPhatHienCoLap, IChiMucKhongGian |
| 7 | IXepHang |
| 8 | INhatKy |
| 9 | INguonDuLieu, sinh dữ liệu, tổng hợp test/benchmark, hỗ trợ UI |
| 10 | IPhanLoaiKhanCap, đánh giá AI |
Mỗi TV tự viết test phần của mình. Để TV1 không quá tải, TV3 phụ trách màn hàng ưu tiên, TV4/5/6 hỗ trợ bản đồ/cảnh báo, TV7/8/10 hỗ trợ màn module tương ứng trong GĐ6. TV9 tập hợp test; TV1 tích hợp. Không đổi phân công interface gốc.
Tuần 1: GĐ1 ngày 1, GĐ2 ngày 2–4, GĐ3 ngày 5–7. Tuần 2: GĐ4 ngày 8–11, GĐ5 ngày 12–14. Tuần 3: GĐ6 ngày 15–18, GĐ7 ngày 19–21. Chờ xác nhận từng giai đoạn.
GĐ1 exit: đối chiếu hợp đồng gốc, xác nhận không sửa, duyệt CSV và quy tắc, restore/build/test có log thật. Hiện chưa có log .NET.
