# V4.0 RC3 — Sửa kiểm tra sức chứa trạm khi nạp Replay

Trạng thái: PENDING RUNTIME — không phải Final.

## Phạm vi
- Sửa duy nhất tệp mã nghiệp vụ `CuuHo.Core/Data/ReplayHistory.cs`, trong `ReadAsync()`: từng trạm phải có Capacity, Occupied, Reserved không âm; tổng `(long)Occupied + Reserved` không vượt Capacity. Thông báo có số khung (từ 1), ID trạm, Occupied, Reserved và Capacity.
- Không đổi `Home.Replay.cs`: phương thức ImportReplay chỉ gán importedReplay sau khi await ReadAsync hoàn tất; catch báo lỗi và không xóa lịch sử đang xem. Phiên sống không bị thay dữ liệu; hành vi tạm dừng đồng hồ khi nhập file đã có từ RC2 và giữ nguyên.
- Không đổi Contracts, CSV, điều phối hay bất kỳ tệp mã sản phẩm khác. Bổ sung 8 lượt MSTest trong ReplayImportTests.cs và 8 fixture JSON (04–11).

## Kiểm thử bổ sung
1. Capacity 20, Occupied 12, Reserved 8: chấp nhận.
2. 20, 12, 9: từ chối.
3. 20, 0, 21: từ chối (lỗi Chromium báo cáo).
4. -1, 0, 0: từ chối.
5. 20, -1, 0: từ chối.
6. 20, 0, -1: từ chối.
7. int.MaxValue, int.MaxValue, 1: từ chối, tránh tràn số nguyên.
8. Hai khung, khung cuối vi phạm: từ chối toàn bộ, tham chiếu lịch sử cũ không đổi.

## Kết quả thực tế tại môi trường đóng gói
- 9/9 script Python cũ exit 0; 8/8 fixture mới khớp kỳ vọng khi đối chiếu độc lập bằng Python. Không phải kết quả chạy C#.
- `dotnet --info`, `dotnet build CuuHo.sln -c Release`, `dotnet test CuuHo.Tests/CuuHo.Tests.csproj -c Release`: exit 127, dotnet không có trong môi trường. Tải SDK thất bại: DNS không phân giải builds.dotnet.microsoft.com.
- MSTest thực chạy: 0; dự kiến tổng 157 lượt nếu RC2 có đủ 149 lượt như dự kiến trước đó. Số tổng cần xác nhận bằng TRX.
- Chromium 144.0.7559.96 có sẵn; không khởi chạy được Blazor nên chưa có kiểm thử browser RC3.

## Gate Final
Từ thư mục chứa CuuHo.sln trên máy có SDK .NET 8:
```powershell
dotnet restore CuuHo.sln
dotnet build CuuHo.sln -c Release --no-restore
dotnet test CuuHo.Tests/CuuHo.Tests.csproj -c Release --no-build --logger "trx;LogFileName=rc3.trx"
dotnet run --project CuuHo.Web/CuuHo.Web.csproj -c Release --no-build
```
Dừng RC2 trước khi mở http://localhost:5203. Trong Chromium, mục 16:
- Nạp `Docs/ReplayFixtures/04_station_exact_capacity.json`. Kiểm tra trạm 0 hiển thị 12 đang ở, 8 đặt trước, sức chứa 20; ghi lại chỉ số phiên sống sau khi dừng đồng hồ.
- Nạp `06_station_reported_bug.json`: báo Khung 1, Trạm ID 0, đang ở 0, đặt trước 21, sức chứa 20; lịch sử 12/8/20 vẫn còn.
- Nạp `05_station_overcapacity.json`: báo 12/9/20; nạp `11_station_invalid_last_frame.json`: báo Khung 2; lịch sử hợp lệ trước đó không đổi. Đối chiếu chỉ số phiên sống trước/sau; xuất lại JSON và so nội dung với 04.
- Kiểm tra lại cả fixture 01–03 để xác nhận hồi quy tải xuồng.
- Chỉ đóng gói Final nếu build Release 0 lỗi, 0 cảnh báo, tất cả MSTest đạt và các thao tác Chromium đạt. Lưu TRX và bằng chứng trình duyệt.
