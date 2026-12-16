using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Structures;
namespace CuuHo.Core.Graph;
public sealed record SpatialCellView(long X,long Y,int[] Ids);
public sealed record SpatialQueryTrace(List<TinCauCuu> Matches, (long X,long Y)[] Scanned);
public sealed class SpatialHashGrid : IChiMucKhongGian
{
    private readonly double cell;
    private readonly ChainedHashTable<(long,long),List<TinCauCuu>> cells=new();
    private readonly ChainedHashTable<int,(long,long)> index=new();
    private readonly List<(long,long)> occupied=new();
    public SpatialHashGrid(double cellSize=100) { if(!double.IsFinite(cellSize)||cellSize<=0) throw new ArgumentOutOfRangeException(nameof(cellSize)); cell=cellSize; }
    private long Coord(double x) { double v=Math.Floor(x/cell); if(!double.IsFinite(v)||v < -1e12 || v > 1e12) throw new ArgumentOutOfRangeException(nameof(x)); return (long)v; }
    public void Them(TinCauCuu tin)
    { var k=(Coord(tin.X),Coord(tin.Y)); Xoa(tin.Id); if(!cells.ThuTim(k,out var list)) { list=new(); cells.GanGiaTri(k,list); occupied.Add(k); } list.Add(tin); index.GanGiaTri(tin.Id,k); }
    public bool Xoa(int tinId)
    {
        if(!index.ThuTim(tinId,out var k)) return false;
        if(cells.ThuTim(k,out var list)) { for(int i=0;i<list.Count;i++) if(list[i].Id==tinId) { list.RemoveAt(i); break; } if(list.Count==0) { cells.Xoa(k); for(int i=0;i<occupied.Count;i++) if(occupied[i]==k) { occupied.RemoveAt(i); break; } } }
        index.Xoa(tinId); return true;
    }
    public SpatialCellView[] Snapshot()
    {var result=new List<SpatialCellView>();foreach(var k in occupied)if(cells.ThuTim(k,out var list)){var ids=new int[list.Count];for(int i=0;i<ids.Length;i++)ids[i]=list[i].Id;result.Add(new(k.Item1,k.Item2,ids));}return result.ToArray();}
    public SpatialQueryTrace Trace(double x,double y,double radius)
    {var scanned=new List<(long,long)>();var matches=Search(x,y,radius,scanned);return new(matches,scanned.ToArray());}
    public List<TinCauCuu> TimGan(double x,double y,double banKinhMet)=>Search(x,y,banKinhMet,null);
    private List<TinCauCuu> Search(double x,double y,double banKinhMet,List<(long,long)>? scanned)
    {
        if(!double.IsFinite(banKinhMet)||banKinhMet<0) throw new ArgumentOutOfRangeException(nameof(banKinhMet));
        long a=Coord(x-banKinhMet),b=Coord(x+banKinhMet),c=Coord(y-banKinhMet),d=Coord(y+banKinhMet); var result=new List<TinCauCuu>();
        void Scan((long,long) k) { scanned?.Add(k);if(cells.ThuTim(k,out var list)) foreach(var t in list) { double dx=t.X-x,dy=t.Y-y; if(Math.Sqrt(dx*dx+dy*dy)<=banKinhMet) result.Add(t); } }
        // Bán kính rất lớn: duyệt các ô có dữ liệu để tránh vòng lặp khổng lồ.
        if((double)(b-a+1)*(d-c+1)>Math.Max(100,occupied.Count*4.0)) { foreach(var k in occupied) if(k.Item1>=a&&k.Item1<=b&&k.Item2>=c&&k.Item2<=d) Scan(k); }
        else for(long i=a;i<=b;i++) for(long j=c;j<=d;j++) Scan((i,j));
        return result;
    }
}
