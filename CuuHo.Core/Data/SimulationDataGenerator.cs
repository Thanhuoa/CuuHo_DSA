using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Graph;
using CuuHo.Core.Dispatch;
using CuuHo.Core.Algorithms;
namespace CuuHo.Core.Data;
public static class SimulationDataGenerator
{
    public static (RescueDispatcher Dispatcher,List<TinCauCuu> Events) Create(int count=500,int boatCount=10,int seed=42,bool fifo=false)
    {
        if(count<0||boatCount<0)throw new ArgumentOutOfRangeException();
        var random=new Random(seed);var g=new RescueGraph();const int n=25;for(int i=0;i<n;i++)g.ThemNut(new(){Id=i,Ten=$"Nút {i}",X=i%5*100,Y=i/5*100,LaTramCuuHo=i==0||i==24});
        int id=0;for(int i=0;i<n;i++){if(i%5!=4)g.ThemDuong(new(){Id=id++,TuNut=i,DenNut=i+1,ThoiGianPhut=random.Next(1,8),MucNuocCm=random.Next(40,101)});if(i<20)g.ThemDuong(new(){Id=id++,TuNut=i,DenNut=i+5,ThoiGianPhut=random.Next(1,8),MucNuocCm=random.Next(40,101)});}
        var boats=new List<Xuong>();for(int i=0;i<boatCount;i++)boats.Add(new(){Id=i+1,NutHienTai=i%2==0?0:24,SucChua=6,MucNuocToiThieuCm=30,DangRanh=true});
        var start=new DateTime(2026,12,1,1,0,0,DateTimeKind.Utc);var events=new List<TinCauCuu>();
        for(int i=0;i<count;i++){int node=random.Next(n);var p=g.LayNut(node);events.Add(new(){Id=i+1,SoDienThoai=(i+1).ToString("D10"),NutGiaoId=node,X=p.X,Y=p.Y,SoNguoi=random.Next(1,7),CoNguoiBiThuong=random.Next(5)==0,CoTreEm=random.Next(4)==0,CoNguoiGia=random.Next(4)==0,MucNuocCm=random.Next(30,151),ThoiDiem=start.AddMinutes(i/5),NoiDung="Tin giả lập"});}
        // So sánh chính sách điều phối, không thêm biến động AI (chưa train => Thấp).
        return(new RescueDispatcher(g,boats,new NaiveBayesClassifier(),start,fifo),events);
    }
}
