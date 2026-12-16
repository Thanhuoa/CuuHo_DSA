using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Graph;
using CuuHo.Core.Dispatch;
namespace CuuHo.Core.Data;
/// <summary>Sinh đồ thị lưới có đường chéo và hồ sơ giả lập với seed cố định.</summary>
public static class InteractiveScenarioGenerator
{
    public static Scenario Create(Scenario template,int nodes,int boats,int requests,int blockedPercent,int seed)
    {
        if(nodes<6||nodes>100||boats<1||boats>30||requests<1||requests>500||blockedPercent<0||blockedPercent>50)
            throw new ArgumentOutOfRangeException("Cấu hình ngoài giới hạn mô phỏng tương tác");
        var r=new Random(seed);var g=new RescueGraph();int cols=(int)Math.Ceiling(Math.Sqrt(nodes));
        int[] stations=[0,cols-1,nodes-1];
        for(int i=0;i<nodes;i++)g.ThemNut(new(){Id=i,Ten=Array.IndexOf(stations,i)>=0?$"Trạm {i:00}":$"Khu {i:00}",X=i%cols*100+r.Next(-12,13),Y=i/cols*100+r.Next(-12,13),LaTramCuuHo=Array.IndexOf(stations,i)>=0});
        int id=1;
        void Add(int a,int b)=>g.ThemDuong(new(){Id=id++,TuNut=a,DenNut=b,ThoiGianPhut=r.Next(3,13),MucNuocCm=r.Next(15,121),BiChan=r.Next(100)<blockedPercent});
        for(int i=0;i<nodes;i++){
            if(i%cols<cols-1&&i+1<nodes)Add(i,i+1);
            if(i+cols<nodes)Add(i,i+cols);
            if(i%cols<cols-1&&i+cols+1<nodes&&r.Next(2)==0)Add(i,i+cols+1);
        }
        var fleet=new List<Xuong>();for(int i=0;i<boats;i++)fleet.Add(new(){Id=i+1,NutHienTai=stations[i%stations.Length],SucChua=r.Next(2,9),MucNuocToiThieuCm=r.Next(15,51),DangRanh=true});
        var start=new DateTime(2026,12,1,1,0,0,DateTimeKind.Utc);var d=new RescueDispatcher(g,fleet,template.Dispatcher.AI,start);var events=new List<TinCauCuu>();
        for(int i=0;i<requests;i++){
            int k;do{k=r.Next(nodes);}while(g.LayNut(k).LaTramCuuHo);var n=g.LayNut(k);
            var t=new TinCauCuu{Id=i+1,SoDienThoai=(i+1).ToString("D10"),NutGiaoId=k,X=n.X,Y=n.Y,SoNguoi=r.Next(1,14),MucNuocCm=r.Next(20,201),CoNguoiBiThuong=r.Next(6)==0,CoTreEm=r.Next(4)==0,CoNguoiGia=r.Next(4)==0,ThoiDiem=start,NoiDung="Yêu cầu sơ tán giả lập"};
            events.Add(t);d.TiepNhan(t);
        }
        return new(){Dispatcher=d,Events=events,Supplies=template.Supplies,TestData=template.TestData};
    }
}
