using System;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Dispatch;

/// <summary>Quy tắc độ sâu theo số người, chỉ dùng trong mô phỏng học tập.</summary>
public static class LoadDepthPolicy
{
    public static int RequiredDepth(Xuong boat,int load,int cmPerPassenger=2)
    {
        if(load<0||load>boat.SucChua||boat.MucNuocToiThieuCm<0||cmPerPassenger<0)
            throw new ArgumentException("Tải hoặc thông số độ sâu không hợp lệ");
        return checked(boat.MucNuocToiThieuCm+cmPerPassenger*load);
    }
    /// <summary>Tạo cấu hình duyệt đường độc lập, không ghi đè ngưỡng gốc của xuồng.</summary>
    public static Xuong ForLoad(Xuong boat,int load,int cmPerPassenger=2)=>new()
    {
        Id=boat.Id,NutHienTai=boat.NutHienTai,SucChua=boat.SucChua,DangRanh=boat.DangRanh,
        MucNuocToiThieuCm=RequiredDepth(boat,load,cmPerPassenger)
    };
}
