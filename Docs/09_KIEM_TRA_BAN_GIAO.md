# Biên bản kiểm tra bản ứng viên GĐ1–GĐ7

## Đã thực hiện trong môi trường tạo mã nguồn
- Contracts.cs so từng byte với file được cung cấp; SHA-256 `e8d9d33102f5f94d603061b8d1a6960b832b5bf014b1ed792581d8f661d45730`.
- `Scripts/verify_static.py`: PASS kiểm tra XML, các đường dẫn ProjectReference, 4 project chính trong solution, mẫu tên collection bị cấm trong 19 file Core, 7 CSV gốc + 2 CSV AI mở rộng, ID liên kết cơ bản, ID/nội dung train-test không trùng. Đây chỉ là kiểm tra tĩnh, không chứng minh semantic hay compile.
- Kiểm tra cân bằng ngoặc ngoài chuỗi/chú thích bằng lexer Pygments: 33 file C# cân bằng. Không thay thế compiler.
- `Scripts/check_fixture_oracle.py`: PASS đối chiếu dữ liệu CSV độc lập bằng Floyd-Warshall và vét cạn: 3 hồ sơ, 7 người, C→xuồng1 10p, D→xuồng3 13p, F chưa có đường, BFS 30cm D/F, 15cm F; tải 5kg giá trị 16. Đây là kiểm tra tham chiếu Python, **không chạy C#**.
- 20 phương thức TestMethod + 11 DataRow = 31 ca kiểm thử khai báo trong MSTest. Không có kết quả chạy thực tế.

## Chưa kiểm chứng / blocker
Không có dotnet, csc hoặc Mono trong môi trường hiện tại, truy cập dot.net để lấy SDK không thành công (DNS). Chưa restore NuGet, chưa build, chưa chạy MSTest, chưa chạy giao diện WinForms hoặc mở Designer; chưa đo benchmark hay phân loại AI bằng C#. Chưa có file EXE. Chưa thể cam kết hết lỗi biên dịch hoặc bố cục UI. `Results` chỉ chứa kiểm tra tĩnh/oracle độc lập và hướng dẫn; benchmark/AI để trống cho tới khi chạy thật.

## Quyết định thiết kế bổ sung
Giữ nguyên Contracts.cs, các hàm bổ sung trong lớp Core cụ thể. Dùng project console tiện ích ngoài Solution để giữ đúng 4 project chính, dùng TextFieldParser chuẩn của .NET để đọc CSV; không dùng collection chuẩn bị cấm ở Core. Form dùng Designer cho vỏ giao diện, nội dung tab dựng động bằng C#; không phải tất cả control kéo-thả bằng Designer. Bộ nhớ phiên chạy, không database, không lưu hồ sơ qua lần mở app. Cập nhật đường đánh dấu tất cả nhiệm vụ cần rà soát (bảo thủ). Không mô phỏng vị trí xuồng trên đường hoặc chuyến quay lại. FIFO bỏ qua tin không khả thi giống heap, không phải FIFO chặn đầu hàng. Bộ dữ liệu AI mở rộng được tự tạo và không phải dữ liệu hiện trường. Các quyết định này cần nhóm kiểm tra trước khi nộp.

## Việc cần làm để nghiệm thu
1. Chạy Scripts/RunAll.ps1 trên Windows. Kiểm tra exit code, TRX, log. Nếu fail, không dùng số đo từ run đó.
2. Chạy app, thử các thao tác trong Docs/08_DEMO_VA_BAO_CAO.md; kiểm tra UI và Designer.
3. Kiểm tra log thật benchmark và AI; ghi cấu hình máy; điền báo cáo. Chỉ sau khi toàn bộ đạt mới gắn nhãn bản nộp chính thức.
