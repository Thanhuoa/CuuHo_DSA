// Hệ thống điều phối cứu hộ lũ lụt (mô phỏng) - khung dùng chung cho cả nhóm.
// Quy ước: không dùng Dictionary, HashSet, Queue, Stack, PriorityQueue, SortedSet
// cho phần lõi. Mảng và List<T> chỉ dùng để chứa, trao đổi dữ liệu.
// Muốn sửa file này phải báo trưởng nhóm.
using System;
using System.Collections.Generic;

namespace CuuHoLuLut.Contracts
{
    // ===== MÔ HÌNH DỮ LIỆU =====
    public enum MucKhanCap { Thap = 0, TrungBinh = 1, Cao = 2 }
    public enum TrangThaiTin { ChoXuLy, DaDieuPhoi, DaCuu }

    public class TinCauCuu
    {
        public int Id { get; set; }
        public string SoDienThoai { get; set; } = "";
        public int NutGiaoId { get; set; }          // vị trí trên đồ thị
        public double X { get; set; }               // tọa độ, đơn vị mét
        public double Y { get; set; }
        public int SoNguoi { get; set; }
        public bool CoTreEm { get; set; }
        public bool CoNguoiGia { get; set; }
        public bool CoNguoiBiThuong { get; set; }
        public int MucNuocCm { get; set; }
        public string NoiDung { get; set; } = "";
        public DateTime ThoiDiem { get; set; }
        public MucKhanCap NhanAI { get; set; }
        public double DiemUuTien { get; set; }
        public TrangThaiTin TrangThai { get; set; }
    }

    public class NutGiao
    {
        public int Id { get; set; }                 // đánh số liên tục từ 0
        public string Ten { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
        public bool LaTramCuuHo { get; set; }
    }

    public class DoanDuong
    {
        public int Id { get; set; }
        public int TuNut { get; set; }
        public int DenNut { get; set; }             // đường hai chiều
        public double ThoiGianPhut { get; set; }    // luôn >= 0
        public int MucNuocCm { get; set; }
        public bool BiChan { get; set; }
    }

    public class Xuong
    {
        public int Id { get; set; }
        public int NutHienTai { get; set; }
        public int SucChua { get; set; }
        public int MucNuocToiThieuCm { get; set; }  // nước nông hơn thì không đi được
        public bool DangRanh { get; set; } = true;
    }

    public class HangCuuTro
    {
        public string Ten { get; set; } = "";
        public int KhoiLuong { get; set; }          // kg, số nguyên
        public int GiaTriUuTien { get; set; }
    }

    public class TuyenDuong
    {
        public bool TimThay { get; set; }
        public double TongPhut { get; set; }
        public List<int> CacNut { get; set; } = new List<int>();
    }

    // ===== INTERFACE THEO THÀNH VIÊN =====

    // TV2: Queue và bảng băm
    public interface IHangDoi<T>
    {
        int SoLuong { get; }
        void Them(T item);
        bool ThuLay(out T item);                    // false nếu rỗng
    }

    public interface IBangBam<TKey, TValue>
    {
        int SoLuong { get; }
        void GanGiaTri(TKey khoa, TValue giaTri);   // thêm mới hoặc ghi đè
        bool ThuTim(TKey khoa, out TValue giaTri);
        bool Xoa(TKey khoa);
    }

    // TV3 (Max-Heap) và TV5 (Min-Heap)
    public interface IHangUuTien<T>
    {
        int SoLuong { get; }
        void Them(T item, double doUuTien);
        bool ThuLay(out T item, out double doUuTien);
    }

    public interface ITinhDiemUuTien
    {
        double TinhDiem(TinCauCuu tin, DateTime hienTai);
    }

    // TV4: đồ thị
    public interface IDoThi
    {
        int SoNut { get; }
        void ThemNut(NutGiao nut);
        void ThemDuong(DoanDuong duong);
        NutGiao LayNut(int id);
        IEnumerable<DoanDuong> CacDuongKe(int nutId);
        void CapNhatDuong(int duongId, int mucNuocCm, bool biChan);
    }

    // TV5: Dijkstra
    public interface ITimDuong
    {
        TuyenDuong TimDuong(IDoThi doThi, int tuNut, int denNut, Xuong xuong);
    }

    // TV6: BFS và bảng băm theo ô lưới
    public interface IPhatHienCoLap
    {
        List<int> TimNutCoLap(IDoThi doThi, Xuong loaiXuong);
    }

    public interface IChiMucKhongGian
    {
        void Them(TinCauCuu tin);
        bool Xoa(int tinId);
        List<TinCauCuu> TimGan(double x, double y, double banKinhMet);
    }

    // TV7: quy hoạch động cái túi 0/1
    public interface IXepHang
    {
        List<HangCuuTro> ChonHang(HangCuuTro[] danhSach, int taiTrongKg);
    }

    // TV8: cây AVL, khóa (thời gian, mã tin)
    public interface INhatKy
    {
        void Ghi(DateTime thoiDiem, int tinId, string suKien);
        List<string> TraCuu(DateTime tu, DateTime den);
    }

    // TV10: Naive Bayes
    public interface IPhanLoaiKhanCap
    {
        void HuanLuyen(string[] noiDung, MucKhanCap[] nhan);
        MucKhanCap DuDoan(string noiDung);
    }

    // TV1: điều phối và tích hợp
    public interface IDieuPhoi
    {
        void TiepNhan(TinCauCuu tin);
        bool DieuPhoiTiepTheo(out TinCauCuu tin, out Xuong xuong, out TuyenDuong tuyen);
        void HoanThanh(int tinId, int xuongId);
    }

    // TV9: dữ liệu và kiểm thử
    public interface INguonDuLieu
    {
        List<NutGiao> DocNutGiao(string duongDan);
        List<DoanDuong> DocDoanDuong(string duongDan);
        List<Xuong> DocXuong(string duongDan);
        List<TinCauCuu> DocTin(string duongDan);
    }
}
