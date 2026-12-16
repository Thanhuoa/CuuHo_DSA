using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Structures;
namespace CuuHo.Core.Graph;
/// <summary>Danh sách kề, hai hướng cùng tham chiếu một đoạn đường.</summary>
public sealed class RescueGraph : IDoThi
{
    private readonly List<NutGiao> nodes=new();
    private readonly List<List<DoanDuong>> adj=new();
    private readonly ChainedHashTable<int,DoanDuong> roads=new();
    private readonly List<DoanDuong> roadList=new();
    private double currentX, currentY;
    public void SetCurrent(double x,double y)
    {if(!double.IsFinite(x)||!double.IsFinite(y)||Math.Sqrt(x*x+y*y)>0.8)throw new ArgumentException("Độ lớn dòng tương đối tối đa 0.8");currentX=x;currentY=y;}
    /// <summary>Trọng số theo hướng, dòng tương đối so với tốc độ nền; luôn không âm.</summary>
    public double TravelMinutes(DoanDuong road,int from)
    {var a=LayNut(from);var b=LayNut(NutConLai(road,from));double dx=b.X-a.X,dy=b.Y-a.Y,len=Math.Sqrt(dx*dx+dy*dy);double projection=len>0&&double.IsFinite(len)?(currentX*dx+currentY*dy)/len:0;return road.ThoiGianPhut/(1+Math.Clamp(projection,-0.8,0.8));}
    public int SoNut=>nodes.Count;
    public IReadOnlyList<DoanDuong> Roads=>roadList;
    public void ThemNut(NutGiao nut)
    {
        if(nut.Id!=nodes.Count || !double.IsFinite(nut.X) || !double.IsFinite(nut.Y)) throw new ArgumentException("ID nút phải liên tục từ 0, tọa độ hữu hạn");
        nodes.Add(nut); adj.Add(new());
    }
    public NutGiao LayNut(int id)=>nodes[id];
    public IEnumerable<DoanDuong> CacDuongKe(int nutId)=>adj[nutId];
    public void ThemDuong(DoanDuong duong)
    {
        _=LayNut(duong.TuNut); _=LayNut(duong.DenNut);
        if(duong.TuNut==duong.DenNut || !double.IsFinite(duong.ThoiGianPhut) || duong.ThoiGianPhut<0 || duong.MucNuocCm<0 || roads.ThuTim(duong.Id,out _)) throw new ArgumentException("Đường không hợp lệ hoặc trùng ID");
        roads.GanGiaTri(duong.Id,duong); roadList.Add(duong); adj[duong.TuNut].Add(duong); adj[duong.DenNut].Add(duong);
    }
    public void CapNhatDuong(int duongId,int mucNuocCm,bool biChan)
    { if(mucNuocCm<0 || !roads.ThuTim(duongId,out var d)) throw new ArgumentException("Đường/mức nước không hợp lệ"); d.MucNuocCm=mucNuocCm; d.BiChan=biChan; }
    /// <summary>Chỉnh thông tin nút, giữ nguyên ID và danh sách kề.</summary>
    public void CapNhatNut(int id,string ten,double x,double y,bool laTram)
    {
        if(string.IsNullOrWhiteSpace(ten)||!double.IsFinite(x)||!double.IsFinite(y)) throw new ArgumentException("Tên và tọa độ nút không hợp lệ");
        var n=LayNut(id);n.Ten=ten.Trim();n.X=x;n.Y=y;n.LaTramCuuHo=laTram;
    }
    /// <summary>Chỉnh trọng số và điều kiện của cùng một cạnh hai chiều.</summary>
    public void CapNhatThongTinDuong(int id,double phut,int water,bool blocked)
    {
        if(!double.IsFinite(phut)||phut<0||water<0||!roads.ThuTim(id,out var d)) throw new ArgumentException("Đường, thời gian hoặc mức nước không hợp lệ");
        d.ThoiGianPhut=phut;d.MucNuocCm=water;d.BiChan=blocked;
    }
    public static bool DiDuoc(DoanDuong d,Xuong x)=>!d.BiChan && d.MucNuocCm>=x.MucNuocToiThieuCm;
    public static int NutConLai(DoanDuong d,int u)=>d.TuNut==u?d.DenNut:d.TuNut;
}
