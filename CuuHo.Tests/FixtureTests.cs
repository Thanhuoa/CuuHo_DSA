using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CuuHo.Tests;

[TestClass]
public class FixtureTests
{
    // Chỉ kiểm tra bộ dữ liệu mẫu GĐ1, chưa kiểm thử thuật toán.
    [DataTestMethod]
    [DataRow("ai_test.csv", "MaMau,Nhan,NoiDung", 3)]
    [DataRow("ai_train.csv", "MaMau,Nhan,NoiDung", 6)]
    [DataRow("boats.csv", "Id,NutHienTai,SucChua,MucNuocToiThieuCm,DangRanh", 3)]
    [DataRow("nodes.csv", "Id,Ten,X,Y,LaTramCuuHo", 6)]
    [DataRow("requests.csv", "Id,SoDienThoai,NutGiaoId,X,Y,SoNguoi,CoTreEm,CoNguoiGia,CoNguoiBiThuong,MucNuocCm,ThoiDiem,NoiDung", 4)]
    [DataRow("roads.csv", "Id,TuNut,DenNut,ThoiGianPhut,MucNuocCm,BiChan", 5)]
    [DataRow("supplies.csv", "Ten,KhoiLuong,GiaTriUuTien", 3)]
    public void CsvMauCoDungHeaderVaSoDong(string file, string header, int rows)
    {
        string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", file));
        Assert.AreEqual(header, lines[0]);
        Assert.AreEqual(rows + 1, lines.Length);
    }
}
