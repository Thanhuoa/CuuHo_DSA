# CuuHo BTL V4.0 RC2 — Sửa lỗi nghiệm thu (.NET 8)
Ứng dụng Blazor Interactive Server, chỉ phục vụ học tập với dữ liệu giả lập. Giữ nguyên Contracts.cs. V2.2 bổ sung chuyến cứu hộ nhiều điểm, chở người về trạm, tải hành khách, giới hạn thời gian và rà soát tuyến ở nút. Không phải công cụ cứu hộ thực tế.

## Chạy bằng Visual Studio
1. Cài Visual Studio 2022 với workload **ASP.NET and web development** và .NET 8 SDK.
2. Giải nén, mở `CuuHo.sln`, chọn `CuuHo.Web` làm Startup Project. Chọn profile CuuHo.Web, F5.
3. Mở http://localhost:5203 nếu trình duyệt không tự mở. Đã đổi cổng từ 5188 để hạn chế xung đột phiên bản cũ. Nếu 5203 đang bận, chọn cổng khác trong `CuuHo.Web/Properties/launchSettings.json`.

## Chạy bằng terminal (tại thư mục chứa CuuHo.sln)
```powershell
dotnet run --project CuuHo.Web/CuuHo.Web.csproj --no-launch-profile --urls http://localhost:5203
```
Không cần SQL Server, Node.js hay API bản đồ. Ctrl+C để dừng máy chủ. NuGet có thể cần Internet để tải MSTest.

## V4.0 RC2: sửa lỗi chẩn đoán và Replay
- Lý do chờ dùng `MultiStopFleet.Explain`, hiển thị mã và nguyên nhân theo từng xuồng (Greedy/Bitmask).
- Replay đọc JSON qua `ReplayHistory.ReadAsync`, kiểm tra tải từng xuồng và tổng tải trước khi thay lịch sử.
- Xem `Docs/30_NGHIEM_THU_V4_RC2.md`. Chưa chạy lại .NET/MSTest hoặc kiểm thử Web vì môi trường đóng gói không có SDK.

## V4.0 RC1: kiểm tra bất biến
- Kiểm tra độc lập hồ sơ, nhiệm vụ, sổ hành khách, đặt chỗ trạm và nhiên liệu ở mỗi lần làm mới Web.
- Đã sửa giảm đặt chỗ khi cập nhật hồ sơ và bảo vệ trạm trong Core.
- Xem `Docs/29_NGHIEM_THU_V4_RC1.md`. Chưa xác nhận biên dịch hoặc MSTest.

## V3.7: giao diện và demo bảo vệ
- 17 mục cũ được chia 4 nhóm, giữ nguyên số thứ tự; từng nhóm có thể đóng/mở. Nút Thu gọn menu chỉ hiện số, rê chuột để xem tên.
- Nút Giao diện tối/sáng đổi màu giao diện; bản đồ giữ màu gốc. Nút Trình chiếu bản đồ ẩn bảng nghiệp vụ và sidebar, giữ điều khiển chạy, lỗi và tiến độ. Thoát trình chiếu không nạp lại dữ liệu.
- Demo bảo vệ: xác nhận thay phiên → nạp mẫu lũ động 4 nút → tự điều phối, tự trả người, 3 phút mô phỏng/giây. Có chỉ dẫn mốc lịch; không cam kết cứu được tất cả người.
- Xem `Docs/28_TRINH_CHIEU_V3_7.md`. Chưa build/chạy Blazor hoặc MSTest trong môi trường đóng gói.

## V3.1: nhiên liệu
Menu 13, bật và áp dụng giới hạn nhiên liệu. Xem `Docs/23_NHIEN_LIEU_V3_1.md`. Chưa build hoặc chạy MSTest.

## V3.0: môi trường lũ
- Menu 12 Môi trường lũ: tạo một vùng theo tọa độ, hẹn mực nước, áp dụng vector dòng tương đối. Xem `Docs/22_MOI_TRUONG_LU_V3_0.md`.
- 5 MSTest mới chưa chạy.

## V2.9: trạm cứu hộ và tài nguyên
- Mục 11 **Trạm & tài nguyên**: cấu hình sức chứa, nước, suất ăn và bộ sơ cứu; xem số đang ở, đặt chỗ và còn trống. Các mẫu cũ mặc định không giới hạn sức chứa; chọn trạm rồi lưu để áp giới hạn.
- Mẫu **Demo trạm giới hạn – 18 người / 10 chỗ**: điều phối/chạy, dự kiến 10 người về trạm sau 30 phút, 8 người còn chờ. Tại mục 11 chọn trạm 0, nhập 8 người rời trạm và xác nhận; điều phối tiếp, chạy đến khi đủ 18 người về an toàn. Tổng đã cứu không giảm khi rời trạm.
- Đặt chỗ trước khi xuất phát; tính lại khi đón thêm hoặc thay đổi đường. Nếu trạm gốc không phù hợp, chọn trạm khác có đủ chỗ và tuyến khả thi. Cấu hình không cho giảm sức chứa dưới tổng đã tiếp nhận + đặt chỗ.
- Tài nguyên cấp thủ công, không tự tiêu hao. Chưa mô phỏng nhiên liệu, chuyển người giữa trạm hoặc lưu phiên. DP phân công kiểm tra lại sức chứa khi chốt từng cặp; chưa tối ưu đồng thời toàn bộ các trạm.
- Xem `Docs/21_TRAM_VA_TAI_NGUYEN_V2_9.md`. 8 phương thức MSTest mới chưa chạy C#.

## V2.6: địa hình, quan sát Dijkstra, sinh kịch bản
- Bản đồ mặc định 20 điểm vẫn giữ nguyên. Bật/tắt địa hình 2D (biểu tượng nhà/trạm) hoặc xem đồ thị, lớp nhãn, vùng cảnh báo, xuồng, lộ trình. Bấm nút bản đồ hoặc chọn khu trong bảng thông tin. Vùng màu biểu diễn mức nước cao nhất của hồ sơ còn người tại điểm, không phải địa hình thủy lực.
- **Phòng thuật toán**: chọn xuồng, tải, nút đầu và đích, nhấn Chạy và ghi từng bước; xem bảng khoảng cách, nút trước, cạnh bị loại và kết quả. Chạy cùng Dijkstra của Core, không phân công xuồng. Khi chạy trace, đồng hồ tạm dừng; trace là ảnh chụp, không thay đổi sau sửa đường.
- **Sinh kịch bản**: chọn 20/50/100 nút, 1–30 xuồng, 1–500 hồ sơ, xác suất chặn 0–50%, seed. Xác nhận thay phiên; các nhóm 1–13 người đều đến lúc 08:00 ngày mô phỏng. Dữ liệu sinh không bảo đảm cứu được hết. Tỷ lệ chặn là xác suất độc lập, không phải số cạnh chính xác. Để thử lại, dùng cùng cấu hình/seed. Có thể hẹn sự kiện lũ thủ công sau khi sinh.
- Đã thêm 3 phương thức MSTest trong VisualizationTests.cs, chưa chạy C#. Xem Docs/19_TRUNG_TAM_CHI_HUY_V2_6.md.

## V2.4 + V2.5: biến động theo thời gian, cứu từng phần
- Chọn **Demo lũ biến động – 4 nút**, nạp mẫu. Bật tự điều phối (mẫu đã bật), điều phối hoặc nhấn chạy. Sự kiện có sẵn ở mục **Lịch sự kiện lũ**. Phút 12 nhận tin mới; 21 đường A-C rút xuống 37 cm; 28 phục hồi 50 cm; 38 C-D lên 50 cm; 50 A-B lên 40 cm. Xuồng đang chở 4 người phải dừng 7 phút, về trạm dự kiến phút 42.
- Chọn **Demo cứu nhiều lượt – 13 người**, nạp mẫu. Một xuồng 8 ghế, A-B-C mất 10 phút mỗi chiều. Cứu từng phần và tự điều phối mặc định bật, đi vòng tắt. Dự kiến phút 20 đón 8, phút 30 đưa 8 về trạm, phút 50 đón 5, phút 60 đưa đủ 13 về trạm; vẫn chỉ một hồ sơ.
- Trong mục **Lịch sự kiện lũ**, tự hẹn sự kiện theo số phút tính từ đồng hồ đang hiển thị. Các sự kiện chạy kể cả khi tất cả xuồng đang dừng. Chế độ tự điều phối thử tại mỗi phút và sau sự kiện; không bật thì phải phân công thủ công. Lịch không lưu sau khi nạp lại.
- Một hồ sơ chỉ do một xuồng giữ tại một thời điểm; sau khi trả người, phần chưa cứu trở lại hàng chờ. Tổng người gốc không đổi sau khi bắt đầu cứu từng phần. Không chia danh tính cá nhân; cờ có người bị thương áp dụng thận trọng cho mọi lượt.
- Đọc `Docs/18_LU_DONG_VA_CUU_TUNG_PHAN.md` để xem thuật toán, kiểm thử và giới hạn. 16 phương thức MSTest mới; chưa chạy C#.

## V2.3: kiểm tra đường đi/về theo tải
- Quy tắc mới mặc định: nước yêu cầu = nước tối thiểu khi rỗng + 2 cm × số người trên xuồng. Hệ số giả lập, không dùng cho cứu hộ thật.
- Chọn `Demo độ sâu theo tải – 4 nút`, nạp mẫu. Tại Điều phối xuồng > Thử đường đi và đường về theo tải, chọn X1, A, C, tải 0, đón 4. Kết quả đi 10p qua B, về 15p qua đường A-C.
- Chạy mẫu gốc: 4 người tại C về an toàn phút 35; nhóm 2 người tại D vẫn chờ (đường 32cm không đủ 34cm sau đón). Thử sửa C-D lên 40cm: còn chỗ, tới D với tải 4 được nhưng không có đường về với tải 6. Sửa C-D lên 42cm từ đầu: một chuyến cứu 6 người dự kiến 51 phút.
- Xem Docs/17_DO_SAU_THEO_TAI.md để kiểm thử nước rút, độ phức tạp và các hướng cải tiến. Bản đồ 20 điểm mặc định và tất cả dữ liệu cũ giữ nguyên.
- Cổng Web mới 5198; chạy `python Scripts/check_load_depth_oracle.py` nếu có Python để đối chiếu dữ liệu. 9 ca MSTest mới trong LoadDepthTests.cs chưa chạy tại môi trường tạo mã.

## Demo V2.2: 1 xuồng cứu 3 điểm rồi quay về trạm
- Chọn `Demo đa điểm – 4 nút, 1 xuồng` -> Nạp / khôi phục mẫu -> Xác nhận.
- 8 người chia 3 hồ sơ: C=4, D=2, B=2. Xuồng sức chứa 8; đường A-B 5, B-C 5, C-D 2 phút, đều sâu 60 cm. Không người bị thương trong demo để cho phép ghé thêm.
- Tùy chọn mặc định demo: cho phép đi vòng, đón trên đường về, chậm thêm tối đa 25 phút, giới hạn trên xuồng 60 phút, tự trả khách; không tự điều phối lượt mới.
- Nhấn Điều phối tất cả -> Chạy mô phỏng. Dự kiến phút 20 tải 4/8, phút 32 tải 6/8, phút 49 tải 8/8, phút 54 về A và trả 8 người. Trước phút 54, số đã về trạm vẫn là 0.
- Thử chế độ chỉ đón trên đường về: khôi phục demo, bỏ tích cứu thêm điểm, giữ đón trên đường về. Sau 40 phút về A với 6 người; D vẫn chờ.
- Thử chế độ từng điểm: bỏ cả hai lựa chọn cứu thêm, bật tự điều phối lượt tiếp theo. Nếu điều phối ngay sau mỗi lần về trạm thì tổng 84 phút theo tính tay (C 30 + D 34 + B 20).
- Thử chặn đường B-C khi xuồng đang trên cạnh quay về; xuồng dừng giữa cạnh, không mất tải. Mở lại đường và chạy tiếp. Khi đang ở nút, tự tính tuyến mới; nếu trạm gốc không thể tiếp cận, tìm trạm khác. Nếu không có trạm nào, giữ người trên xuồng.
- Bản đồ mặc định vẫn là 20 điểm, 37 đường, 6 xuồng, 12 hồ sơ, 41 người. Mẫu 6 điểm vẫn còn. V2.5 bật cứu từng phần mặc định ở Dense20: nhóm 9 người có thể được cứu qua nhiều lượt nếu đường đi/về khả thi. Tắt lựa chọn này để thử quy tắc cũ.

## Kiểm thử và thực nghiệm
```powershell
dotnet restore CuuHo.sln
dotnet build CuuHo.sln -c Release --no-restore
dotnet test CuuHo.Tests/CuuHo.Tests.csproj -c Release --no-build
powershell -ExecutionPolicy Bypass -File .\Scripts\RunAll.ps1
```
Lệnh đo riêng so sánh SingleStop / MultiStop với cùng 500 tin, 10 xuồng, 3 seed:
```powershell
dotnet run --project Tools/CuuHo.Demo/CuuHo.Demo.csproj -c Release -- multistop
```
Script RunAll ghi kết quả thật vào Results. benchmark.csv cũ so FIFO/Max-Heap theo mô hình cũ (không quay trạm), multistop.csv so hai mô hình đều quay trạm, từ V2.3 cùng dùng độ sâu theo tải. Không trộn hai nhóm kết quả. Đọc Docs/15_CUU_HO_DA_DIEM.md.

## Giới hạn và trạng thái
- Contracts và các thuật toán cũ được giữ; RescueDispatcher bổ sung hook cho MultiStopFleet. API IDieuPhoi cũ chỉ chạy khi chưa gắn fleet (phục vụ test/benchmark lịch sử), không dùng để kết thúc chuyến web.
- Ưu tiên trạm gốc; khi không thể về, chọn trạm khả thi gần nhất tại nút. Xuồng giữa cạnh bị chặn dừng tại vị trí hiện tại; không tự lùi hoặc đổi hướng giữa cạnh. Thời gian cạnh đã vào được giữ nguyên nếu sửa trọng số.
- Mỗi lượt đón đủ 10 phút, trả khách tức thời tại trạm. Giới hạn chậm thêm cộng dồn tính lúc mỗi nhóm được đón; thay đổi cài đặt không sửa deadline cũ. Không bảo đảm thời gian về nếu mạng đường bị phá vỡ. Người bị thương trên xuồng không nhận thêm nhóm; nếu cập nhật khi giữa cạnh thì xử lý ở nút tiếp theo.
- Nạp lại CSV/khôi phục mẫu/tải lại trang có thể xóa toàn bộ phiên. Không có đăng nhập, database, lưu trạng thái hoặc địa hình 3D. Xuất CSV chỉ lưu cấu trúc bản đồ. Tất cả kết quả demo là tính tay, không phải số đo C#.
- Chưa build/chạy MSTest/trình duyệt trong môi trường tạo mã (không có .NET SDK). Các tài liệu Docs/01–14 là lịch sử thiết kế, không dùng quy tắc cũ 'đã cứu tại điểm đón' cho V2.2.

## V2.7–V2.8: phối hợp nhiều xuồng và phân công tối ưu
- Hai tùy chọn độc lập, mặc định tắt cho các kịch bản cũ. Chọn Demo phối hợp hoặc Demo tối ưu phân công.
- 18 người, 3 xuồng: bật phối hợp + cứu từng phần, điều phối cả đội; 30 phút dự kiến về đủ 18 người.
- Demo tối ưu: tắt tự điều phối và cứu thêm; thử tham lam rồi khôi phục mẫu và bật tối ưu. Tổng ETA 15 so với 9 phút.
- Xem Docs/20_PHOI_HOP_VA_TOI_UU.md. Chạy Scripts/check_cooperative_assignment_oracle.py để đối chiếu độc lập. Chưa build/test C# tại môi trường đóng gói.

## V3.2
Menu 14: cảnh báo và giải thích khả năng phân công. Xem Docs/24_CANH_BAO_V3_2.md.

## V3.3
Menu 15: phòng thực nghiệm độc lập, xuất CSV; xem Docs/25_THUC_NGHIEM_V3_3.md. Cổng 5199.

## V3.5
Menu 16 phát lại chỉ đọc / JSON; menu 17 phòng Queue, Heap, Hash. Cổng 5200. Xem Docs/26_REPLAY_LAB_V3_5.md.

## V3.6
Menu 17 bổ sung AVL (xoay + snapshot), BFS (từng bước), Knapsack (bảng DP), Spatial Hash (ô truy vấn), Naive Bayes (giải thích log-score). Dữ liệu thực hành độc lập; dùng cùng thuật toán Core. Cổng 5201. Xem `Docs/27_ADVANCED_LAB_V3_6.md`.
