using System;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Dispatch;
public sealed class PriorityCalculator : ITinhDiemUuTien
{
    public double TinhDiem(TinCauCuu t,DateTime now)=>(t.CoNguoiBiThuong?100:0)+(t.CoTreEm?20:0)+(t.CoNguoiGia?20:0)+2*Math.Min(t.SoNguoi,10)+Math.Min(t.MucNuocCm/10,30)+Math.Min(Math.Floor(Math.Max(0,(now-t.ThoiDiem).TotalMinutes)/5),30)+5*(int)t.NhanAI;
    public static MucKhanCap Level(TinCauCuu t)=>t.CoNguoiBiThuong||t.DiemUuTien>=75?MucKhanCap.Cao:t.DiemUuTien>=35?MucKhanCap.TrungBinh:MucKhanCap.Thap;
}
