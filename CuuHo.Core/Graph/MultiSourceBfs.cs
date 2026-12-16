using System.Collections.Generic;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Structures;
namespace CuuHo.Core.Graph;
public sealed record BfsStep(int Node,int[] Discovered,int[] Queue,int[] Levels);
public sealed record BfsTrace(int[] Sources,BfsStep[] Steps,int[] Isolated);
public sealed class MultiSourceBfs : IPhatHienCoLap
{
    public List<int> TimNutCoLap(IDoThi doThi,Xuong loaiXuong)=>Run(doThi,loaiXuong,null,null);
    public BfsTrace Trace(IDoThi graph,Xuong boat)
    {
        var sources = new List<int>();
        var steps = new List<BfsStep>();
        var isolated = Run(graph,boat,sources,steps);
        return new(sources.ToArray(),steps.ToArray(),isolated.ToArray());
    }
    private static List<int> Run(IDoThi doThi,Xuong loaiXuong,List<int>? sources,List<BfsStep>? steps)
    {
        var seen = new bool[doThi.SoNut]; 
        var queue = new CircularQueue<int>();
        var levels = steps == null?null:new int[seen.Length];
        if(levels!=null) System.Array.Fill(levels,-1);
        for(int i=0; i<seen.Length; i++) if(doThi.LayNut(i).LaTramCuuHo) { 
            seen[i] = true; 
            queue.Them(i);
            sources?.Add(i);
            if(levels != null) levels[i] = 0; 
         }
        while(queue.ThuLay(out int u))
        {
            var discovered=steps==null?null:new List<int>();
            foreach(var d in doThi.CacDuongKe(u))
            { 
                int v=RescueGraph.NutConLai(d,u); 
                if(!seen[v] && RescueGraph.DiDuoc(d,loaiXuong)) 
                { 
                    seen[v]=true; 
                    queue.Them(v);
                    discovered?.Add(v);
                    if(levels!=null) levels[v]=levels[u]+1; 
                } 
            }
            if(steps!=null) steps.Add(new(u,discovered!.ToArray(),queue.Snapshot(), (int[])levels!.Clone()));
        }
        var result=new List<int>(); 
        for(int i=0;i<seen.Length;i++) 
            if(!seen[i]) result.Add(i); return result;
    }
}
