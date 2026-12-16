# CỨU HỘ LŨ LỤT — BÀI TẬP LỚN CTDL&GT

**Bản V1.2 – cửa sổ mô phỏng trực tiếp (trên nền V1.1).** C# 12, .NET 8, Windows Forms, MSTest. Dữ liệu hoàn toàn giả lập. Không dùng để điều phối cứu hộ thật. Giữ nguyên Contracts.cs do nhóm cung cấp. Chưa được build/chạy trên .NET trong môi trường tạo mã nguồn; không gọi bản này là bản đã nghiệm thu.

## Mở nhanh
1. Trên Windows cài Visual Studio 2022 hỗ trợ .NET 8, workload .NET desktop development, .NET 8 SDK.
2. Giải nén, mở `CuuHo.sln`. Chọn `CuuHo.App` làm Startup Project, nhấn F5. App tự nạp bộ CSV mẫu; không cần máy chủ hay Internet lúc chạy.
3. Màn hình Tổng quan: 4 chỉ số, bản đồ, hàng chờ ưu tiên và nút thao tác nhanh. Nhấn `+ Nhập tin cầu cứu` để nhập số giả lập, vị trí, số người, mức nước, nhóm dễ tổn thương và mô tả. Cùng SĐT chưa cứu xong: cập nhật hồ sơ. `+5 phút` tiến đồng hồ.
4. Điều phối xuồng: chọn `Điều phối tất cả` hoặc `Điều phối 1 tin`. Chọn từng dòng nhiệm vụ và `Xác nhận đã cứu`; nếu tuyến/tin thay đổi, rà soát hoặc hủy nhiệm vụ trước khi xác nhận.
5. Bản đồ & đường: chọn đoạn đường trong bảng, chỉnh độ sâu và chặn/mở; chọn hồ sơ để sửa mức nước tại tin. Tuyến xanh là nhiệm vụ, cam cần rà soát, đỏ nét đứt là đường chặn. Bản đồ chính hiển thị nghiệp vụ; nhấn Mô phỏng trực tiếp để xem hoạt cảnh.
6. Cô lập & tìm gần: nhập ngưỡng nước tối thiểu, tọa độ và bán kính. Hàng cứu trợ: nhập tải trọng, tối ưu và xem cả hàng được chọn lẫn không chọn. Nhật ký & AI: tra khoảng UTC hoặc chạy đánh giá AI.
7. `Nạp thư mục CSV` chọn thư mục có 7 file đúng schema; `Khôi phục mẫu` đặt lại toàn bộ phiên sau khi xác nhận. Không lưu trạng thái qua lần chạy.
8. Giao diện mở tối đa; khuyến nghị màn hình 1440×900 trở lên, Windows scaling 100%. Giao diện thực tế chưa được chạy để xác minh bố cục/DPI.

## Mô phỏng trực tiếp (V1.2)
Mở nút `Mô phỏng trực tiếp` ở Tổng quan hoặc menu trái, nhấn `Điều phối tất cả` rồi `Chạy mô phỏng`. Có tốc độ 1/3/6 phút/giây, bước +1 phút, tự xác nhận cứu xong và nút xếp hai cửa sổ khi màn hình đủ rộng. Xem `Docs/11_MO_PHONG_TRUC_TIEP.md` để kiểm tra kịch bản và giới hạn.

## Build, test và chạy console
Tại thư mục chứa CuuHo.sln:
```powershell
dotnet restore CuuHo.sln
dotnet build CuuHo.sln -c Release --no-restore
dotnet test CuuHo.Tests/CuuHo.Tests.csproj -c Release --no-build
dotnet run --project CuuHo.App/CuuHo.App.csproj -c Release --no-build
```
Console demo là project tiện ích nằm ngoài Solution 4 project chính, không làm thay đổi cấu trúc hợp đồng:
```powershell
dotnet run --project Tools/CuuHo.Demo/CuuHo.Demo.csproj -c Release -- demo
dotnet run --project Tools/CuuHo.Demo/CuuHo.Demo.csproj -c Release -- ai
dotnet run --project Tools/CuuHo.Demo/CuuHo.Demo.csproj -c Release -- ai-expanded
dotnet run --project Tools/CuuHo.Demo/CuuHo.Demo.csproj -c Release -- structures
dotnet run --project Tools/CuuHo.Demo/CuuHo.Demo.csproj -c Release -- benchmark
```
Hoặc chạy toàn bộ và thu log thật:
```powershell
powershell -ExecutionPolicy Bypass -File .\Scripts\RunAll.ps1
```
Script không tự thay đổi policy toàn hệ thống; tham số Bypass áp dụng cho tiến trình gọi script. Có thể mở script kiểm tra và chạy từng lệnh thủ công. Cần mạng để restore MSTest lần đầu nếu chưa có cache.

## Bàn giao theo giai đoạn
- GĐ1: Contracts.cs gốc, bảy CSV mẫu, kiến trúc và quy tắc (Docs/01–05).
- GĐ2: Core/Structures + các test Queue, Hash, Max/Min Heap.
- GĐ3: Core/Graph + GraphTests.
- GĐ4: Core/Algorithms + AlgorithmTests.
- GĐ5: Core/Data, Core/Dispatch, Tools/CuuHo.Demo + DispatchTests, CsvTests.
- GĐ6: CuuHo.App/MainForm.cs và Designer (khung Designer; các trang/controls tạo bằng code).
- GĐ7: Tools/CuuHo.Demo, Scripts/RunAll.ps1, Docs/07–09, Results/README.md.

## Giới hạn / giả định
Mô phỏng một luồng, không database, không GPS thật, không AI y tế, không cứu nhiều chuyến/tách nhóm, không đi về trạm. Xuồng giữ vị trí xuất phát đến khi xác nhận hoàn thành, sau đó ở nút cứu. Cửa sổ mô phỏng có tùy chọn tự xác nhận sau ETA + 10 phút; giao diện xác nhận thủ công vẫn không buộc chờ ETA. Benchmark hoàn thành sau ETA + 10 phút. Thời gian UTC trong UI, giờ UTC+7 trong CSV mẫu. Nhãn AI là gợi ý, luôn giữ quy tắc bị thương = Cao. Dữ liệu AI mẫu 6 train/3 test, bộ mở rộng riêng 36/18 câu tự tạo, không đại diện dữ liệu thực. FIFO xét theo giờ đến, bỏ qua tin không khả thi tạm thời giống heap; không được hiểu là FIFO cứng gây chặn đầu hàng. Tất cả quy tắc GĐ1 được giữ ở mức quyết định thiết kế đề xuất (người dùng đã yêu cầu triển khai tiếp toàn bộ, chưa ký riêng các giả định).

## V1.3 – Cập nhật bản đồ
Mục 08 cho phép thêm/sửa khu vực và đường, xuất hai CSV bản đồ; xem Docs/12_CAP_NHAT_BAN_DO_V1_3.md.
