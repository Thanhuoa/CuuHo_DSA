# V4.0 RC2 — Sửa hai lỗi nghiệm thu RC1

## Bằng chứng RC1 do người dùng cung cấp (chưa tái chạy tại đây)
Release: 0 lỗi, 0 cảnh báo; MSTest 135/136 (9/9 kiểm tra bất biến); 15/15 lượt thực nghiệm bảo toàn số người; Chromium chạy qua phút 50, Replay hợp lệ xuất/nạp được. Hai lỗi cần sửa: lý do chờ gộp quá nhiều nguyên nhân và Replay nhận tải vượt sức chứa.

## P1 — Lý do chờ
- `RescueDispatcher.DispatchWithReturn` lấy lý do từ `MultiStopFleet.ExplainWaiting`, dùng chính `Explain` để hiển thị `[RETURN]`, `[SHELTER]`, `[FUEL]` (và các mã khác) theo từng xuồng. Không thay đổi tiêu chí chọn xuồng hoặc tuyến.
- `Dispatch` cập nhật lý do cho hồ sơ còn chờ sau vòng Bitmask; API điều phối legacy giữ nguyên hành vi. Nhật ký chỉ ghi khi lý do thay đổi. Lý do là ảnh chụp tại lần điều phối, không phải dự báo tự cập nhật liên tục.
- `LoadDepthTests.OutboundPossibleButLoadedReturnImpossible` kiểm tra mã RETURN, nội dung chẩn đoán, không phân công và hồ sơ vẫn chờ. Không chỉ sửa kỳ vọng chữ thường/hoa.
- `ExplanationTests.WaitingReasonMatchesDiagnosis`: 6 lượt (3 mã × 2 chế độ Greedy/Optimal); xác nhận lý do, không đặt chỗ, không có chuyến, xuồng rảnh, bảo toàn bất biến.
- Chi phí chẩn đoán thêm có thể tăng khi nhiều hồ sơ không khả thi; chưa đo lại runtime.

## P2 — Replay
- `ReplayHistory.ReadAsync(Stream)` dùng cùng đường xử lý cho Web và kiểm thử. Giữ các điều kiện kiểm tra RC1; thêm `0 <= Load <= Capacity`, tổng tải dùng `long` và phải bằng `Aboard`.
- Chỉ gán `importedReplay` sau khi toàn bộ khung hợp lệ; lỗi ghi số khung và xuồng hoặc tổng tải. Không thay dữ liệu nghiệp vụ của phiên sống. Như RC1, thao tác nạp tạm dừng đồng hồ.
- `ReplayImportTests` thêm 7 lượt: JSON hợp lệ gồm tải 0 và đầy tải; quá tải 9/8 với Aboard cũ hoặc sửa cho khớp; tải âm; sức chứa âm; tổng tải lệch khi các xuồng không vượt tải; khung sau lỗi từ chối cả tệp.
- Ba JSON mẫu tại `Docs/ReplayFixtures`: 01 hợp lệ, 02 vượt tải, 03 tổng tải lệch. Đây là fixture tổng hợp, không phải kết quả thực nghiệm.

## Kiểm tra tại môi trường đóng gói
9/9 script Python có sẵn chạy thành công; đối chiếu độc lập 3 JSON mẫu cho kết quả kỳ vọng. Không có .NET SDK (`dotnet --info` exit 127); DNS tải SDK không hoạt động. Không chạy được build, MSTest, Web hoặc RunAll. Số test dự kiến 149 (=136+13), chưa xác nhận discovery. Không cấp PASS cho runtime.

## Cổng nghiệm thu Final
Tại thư mục chứa CuuHo.sln, chạy `dotnet restore CuuHo.sln`, `dotnet build CuuHo.sln -c Release --no-restore`, `dotnet test CuuHo.Tests/CuuHo.Tests.csproj -c Release --no-build --logger "trx;LogFileName=rc2.trx"`. Sau đó chạy `powershell -ExecutionPolicy Bypass -File Scripts/RunAll.ps1`. Cổng Web giữ 5203 (dừng RC1 trước khi chạy). Vào mục 16, nạp 01_valid.json, kiểm tra 8/8; nạp 02_overload.json, phải báo lỗi tải 9 vượt giới hạn 0..8; nạp 03_aboard_mismatch.json, phải báo tổng tải 7 không khớp Aboard 8. Sau mỗi lần lỗi, khung hợp lệ trước đó và dữ liệu phiên sống không đổi. Kiểm tra thêm JSON do chính ứng dụng xuất ra và bản sửa Load thành 9 khi Capacity=8. Chỉ chốt Final khi build/test/RunAll/browser đạt thực tế và 15 lượt thực nghiệm vẫn bảo toàn số người. Không ghi kết quả giả định vào báo cáo chính thức.
