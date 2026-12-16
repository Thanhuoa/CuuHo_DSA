# V4.0 RC1 — Kiểm tra bất biến và hồi quy

Bản ứng viên nghiệm thu, kế thừa V3.7. Không phải bản Final đã chạy kiểm thử .NET. Chỉ dùng dữ liệu giả lập.

## Thay đổi

- `FleetIntegrity.Check` đối chiếu độc lập sổ hành khách theo (hồ sơ, xuồng), tổng đã cứu thực ghi trong dispatcher (không suy ra chỉ từ trạng thái DaCuu), nhiệm vụ, tải, cờ rảnh, tiến độ cạnh, sức chứa trạm, đặt chỗ theo xuồng và nhiên liệu. Đối chiếu số người ở trạm + đã rời trạm với tổng đã cứu. Dùng bảng băm tự cài, List, mảng; không dùng collection bị cấm.
- `MultiStopFleet.CheckIntegrity()` chỉ đọc các sổ và trả danh sách lỗi; không sửa tự động. Gọi ở biên thao tác Web (trước bước đồng hồ, khi Refresh và khi thao tác lỗi), và cuối mỗi thực nghiệm. Web tạm dừng khi phát hiện sai lệch, không cho Play khi lỗi còn tồn tại; nạp lại mẫu sau khi xuất dữ liệu cần thiết. Không phải cơ chế rollback giao dịch hay kiểm chứng mọi trạng thái trung gian.
- Khi tin cập nhật giảm số người trong nhiệm vụ chưa đón, giảm đặt chỗ hồ sơ và trạm ngay; tuyến vẫn phải rà soát ở bước sau. Giữ quy tắc không đổi số người/điểm đón khi đã chở/đã cứu một phần hoặc đang đặt chỗ phối hợp.
- Chặn bỏ trạm có người, có đặt chỗ hoặc chuyến đang hướng tới ở API dispatcher, không chỉ Web. API Graph cấp thấp và đối tượng Contracts vẫn có thể sửa trực tiếp; không dùng các API đó để thay đổi trạng thái phiên sống.
- `ShelterLedger.Accept` không cho nhận 0 người để xóa một đặt chỗ dương. Theo dõi `DepartedPeople` lũy kế.
- `FuelLedger.CanMove` và `Burn` từ chối thời gian âm/NaN/vô hạn, tải âm, tiêu hao không hữu hạn. Không thay đổi công thức tiêu hao hay mô hình dòng chảy.
- `Scripts/RunAll.ps1` bổ sung 15 lượt benchmark (5 chính sách x 3 seed) với 500 hồ sơ, 10 xuồng và giới hạn 3000 phút.

## Ca kiểm thử mới (MSTest, chưa chạy)

| Ca | Điều cần kiểm chứng |
|---|---|
| CooperativeWithShelterAndFuelEachMinute | 18 người, trạm 10 chỗ, kiểm tra từng phút; giải phóng 8 chỗ, cứu nốt; nhiên liệu bật |
| ReducedRequestImmediatelyTrimsBothBookings | 13 người giảm còn 3 trước khi đón; hai sổ đặt chỗ cùng giảm |
| CannotRemoveStationWithBookingsOrResidents | Chặn bỏ trạm trước/sau khi đưa người về |
| DetectTamperedPassenger | Xóa danh sách hành khách trái phép, bộ kiểm tra phải báo lỗi |
| DetectOrphanBookingAndBusyFlag | Phát hiện đặt chỗ không có chuyến và cờ rảnh sai |
| ZeroAcceptCannotErasePositiveBooking | Không xóa nhầm đặt chỗ khi trả 0 người |
| InvalidFuelCannotIncreaseTank | Không tăng nhiên liệu bằng tiêu hao âm; từ chối NaN |
| BlockedLoadedTripPreservesIntegrity | Chặn đường khi đã đón 8 người, mở lại, bảo toàn tải |
| DetectFalseCompletedStatus | Trạng thái DaCuu giả không che khuất sổ đã cứu |

## Chạy nghiệm thu trên Windows

Cài .NET 8 SDK và workload ASP.NET/Web của Visual Studio. Từ thư mục chứa `CuuHo.sln`:

```powershell
dotnet --info
dotnet restore CuuHo.sln
dotnet build CuuHo.sln -c Release --no-restore
dotnet test CuuHo.Tests/CuuHo.Tests.csproj -c Release --no-build --logger "trx;LogFileName=rc1.trx"
```

Hoặc chạy `powershell -ExecutionPolicy Bypass -File Scripts/RunAll.ps1` để lưu thông tin môi trường, TRX và CSV thực nghiệm trong Results. Lệnh chỉ đổi execution policy cho tiến trình PowerShell này. Kiểm tra exit code và TRX trước khi công bố kết quả. Web: `dotnet run --project CuuHo.Web/CuuHo.Web.csproj`, mở http://localhost:5203.

## Cổng nghiệm thu Final

1. Build cả solution và tool Demo thành công.
2. MSTest đạt toàn bộ; rà soát lỗi nếu có, không bỏ test để đạt.
3. Chạy 8 mẫu Web, kiểm tra demo, replay, phòng giải thuật, import/export và giao diện sáng/tối. Thử tình huống kết hợp trạm giới hạn + nhiên liệu + đường chặn. Không có cảnh báo bất biến ở phiên hợp lệ.
4. Thu CSV 15 lượt, so sánh cùng seed và giới hạn; không xem người chưa xuất hiện là đã cứu. Kiểm tra tỷ lệ fallback của Optimal. Không lấy oracle Python làm kết quả C#.
5. Kiểm tra thời gian phản hồi Web khi bật kiểm tra bất biến. Chi phí dự kiến theo số hồ sơ, xuồng, hành khách và đặt chỗ; kiểm tra tổng đặt chỗ qua API hiện hữu có thể quét nhiệm vụ theo từng hồ sơ. Chưa đo overhead thực tế.

## Giới hạn

Không có .NET SDK trong môi trường đóng gói, nên chưa chạy build, test, Web, benchmark. 9 script Python trước đây chỉ kiểm tra tĩnh hoặc mô hình tham chiếu. Kiểm tra bất biến không chứng minh tính tối ưu, an toàn vật lý, hay tính đúng đắn mọi giải thuật. Đầu vào cực lớn, thay đổi trực tiếp đối tượng Contracts, chuyển giữa chế độ điều phối legacy và fleet sau khi đã cứu người, checkpoint đang chạy và kiểm thử đồng thời nhiều phiên chưa được nghiệm thu. Mục tiêu RC2: chạy .NET và sửa lỗi, đo hiệu năng trước khi chốt Final.
