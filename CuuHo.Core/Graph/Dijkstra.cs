using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Structures;
namespace CuuHo.Core.Graph;
public sealed class Dijkstra : ITimDuong
{
    public sealed record TraceStep(int Node, double[] Distances, int[] Previous, int[] Improved, int RejectedEdges);
    public sealed record TraceResult(TuyenDuong Route, List<TraceStep> Steps);
    public TuyenDuong TimDuong(IDoThi doThi,int tuNut,int denNut,Xuong xuong)=>Run(doThi,tuNut,denNut,xuong,null);
    /// <summary>Chạy đúng thuật toán thường, chỉ bổ sung bản chụp sau mỗi nút được lấy hợp lệ từ Min-Heap.</summary>
    public TraceResult Trace(IDoThi doThi,int tuNut,int denNut,Xuong xuong)
    {
        var steps=new List<TraceStep>();var route=Run(doThi,tuNut,denNut,xuong,steps);return new(route,steps);
    }
    private TuyenDuong Run(IDoThi doThi,int tuNut,int denNut,Xuong xuong,List<TraceStep>? trace)
    {
        int n=doThi.SoNut; _=doThi.LayNut(tuNut); _=doThi.LayNut(denNut);
        var dist=new double[n]; var prev=new int[n]; Array.Fill(dist,double.PositiveInfinity); Array.Fill(prev,-1);
        var heap=new MinHeap<int>((a,b)=>a.CompareTo(b)); dist[tuNut]=0; heap.Them(tuNut,0);
        while(heap.ThuLay(out int u,out double du))
        {
            if(du!=dist[u]) continue; // Bỏ bản ghi khoảng cách đã lỗi thời.
            if(u==denNut){trace?.Add(new(u,(double[])dist.Clone(),(int[])prev.Clone(),Array.Empty<int>(),0));break;}
            List<int>? improved=trace==null?null:new();int rejected=0;
            foreach(var d in doThi.CacDuongKe(u))
            {
                if(!RescueGraph.DiDuoc(d,xuong)){rejected++;continue;}
                int v=RescueGraph.NutConLai(d,u); double next=du+(doThi is RescueGraph graph?graph.TravelMinutes(d,u):d.ThoiGianPhut);
                if(!double.IsFinite(next)) throw new OverflowException("Tổng thời gian vượt giới hạn");
                if(next<dist[v]) { dist[v]=next; prev[v]=u; heap.Them(v,next); improved?.Add(v); }
            }
            if(trace!=null)trace.Add(new(u,(double[])dist.Clone(),(int[])prev.Clone(),improved!.ToArray(),rejected));
        }
        var result=new TuyenDuong{TimThay=double.IsFinite(dist[denNut]),TongPhut=dist[denNut]};
        if(result.TimThay) { for(int v=denNut;v!=-1;v=prev[v]) result.CacNut.Add(v); for(int i=0,j=result.CacNut.Count-1;i<j;i++,j--) (result.CacNut[i],result.CacNut[j])=(result.CacNut[j],result.CacNut[i]); }
        return result;
    }
}
