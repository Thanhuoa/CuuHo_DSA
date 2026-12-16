# CSV v1 — khớp Contracts.cs, chờ duyệt
UTF-8 có/không BOM, dấu phẩy, header bắt buộc, CRLF/LF, quote kép cho dấu phẩy hoặc quote (quote nội bộ lặp đôi), không xuống dòng trong field. Số theo InvariantCulture; double hữu hạn, dùng dấu chấm thập phân. Boolean 0/1. Giờ ISO 8601 có offset, đọc DateTimeOffset rồi lấy UtcDateTime; hiển thị giờ +07:00. Chỉ số điện thoại giả lập 10 chữ số tiền tố 000, luôn string, bỏ dấu cách/gạch nối khi chuẩn hóa.
| File | Header | Kiểm tra |
|---|---|---|
| nodes.csv | Id,Ten,X,Y,LaTramCuuHo | Id liên tục từ 0, duy nhất, ít nhất một trạm; tọa độ mét |
| roads.csv | Id,TuNut,DenNut,ThoiGianPhut,MucNuocCm,BiChan | Id duy nhất, hai nút tồn tại khác nhau, thời gian >=0, nước >=0, đường hai chiều; đường song song có ID riêng |
| boats.csv | Id,NutHienTai,SucChua,MucNuocToiThieuCm,DangRanh | Id duy nhất, xuất phát tại trạm, sức chứa >0, ngưỡng >=0, DangRanh=1 khi tạo kịch bản mới |
| requests.csv | Id,SoDienThoai,NutGiaoId,X,Y,SoNguoi,CoTreEm,CoNguoiGia,CoNguoiBiThuong,MucNuocCm,ThoiDiem,NoiDung | Id sự kiện int dương duy nhất; nút tồn tại; X/Y hữu hạn, vị trí thực giả lập có thể khác tâm nút; tổng >0, nước >=0, nội dung không rỗng |
| supplies.csv | Ten,KhoiLuong,GiaTriUuTien | mỗi dòng là một vật phẩm 0/1, khối lượng nguyên >0, giá trị nguyên >=0 |
| ai_train.csv / ai_test.csv | MaMau,Nhan,NoiDung | mã mẫu riêng không trùng giữa hai tập, nhãn Cao/TrungBinh/Thap; không lặp nội dung chuẩn hóa |

Đọc nodes trước roads/boats/requests. Kiểm tra toàn bộ lô trước khi thay đổi trạng thái, báo file/dòng/cột lỗi. Requests: Id đầu vào là mã sự kiện; khi tạo mới dùng chính Id đầu tiên làm mã hồ sơ; khi trùng điện thoại chưa cứu xong, giữ mã hồ sơ và giờ đầu; ghi riêng mã sự kiện mới trong bảng băm và nhật ký. Phát lại cùng Id được bỏ qua nếu nội dung giống, báo lỗi nếu khác; mọi Id nhập tay được cấp từ bộ đếm dùng chung lớn hơn max đã cấp. Phát theo thời điểm tăng dần, hòa giữ thứ tự dòng. NhanAI/DiemUuTien/TrangThai được Core khởi tạo, không tin dữ liệu tính sẵn. Chưa dự đoán = Thap cho mục đích cộng 0 điểm, Core có thể lưu cờ đã dự đoán riêng. Tọa độ dùng cho tìm gần, NutGiaoId dùng cho tìm đường. Hàng hóa và AI dùng API cụ thể của CsvDataSource. Tải kg độc lập sức chứa người.
