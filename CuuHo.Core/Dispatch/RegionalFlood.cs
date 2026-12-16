using System;
using System.Collections.Generic;
namespace CuuHo.Core.Dispatch;
/// <summary>Vùng chữ nhật, cao độ nền giả lập suy ra từ độ sâu lúc cấu hình. Không phải mô hình thủy văn.</summary>
public sealed class RegionalFlood
{
    private readonly RescueDispatcher d;
    private readonly List<(int Id,long Elevation)> roads=new(), requests=new();
    public int ReferenceLevel {get;}
    public int Level {get;private set;}
    public int RoadCount=>roads.Count;
    public RegionalFlood(RescueDispatcher dispatcher,double x1,double y1,double x2,double y2,int referenceLevel)
    {
        if(!double.IsFinite(x1)||!double.IsFinite(y1)||!double.IsFinite(x2)||!double.IsFinite(y2)||x1>x2||y1>y2||referenceLevel<0)throw new ArgumentException("Vùng hoặc mực nước tham chiếu không hợp lệ");
        d=dispatcher;ReferenceLevel=Level=referenceLevel;
        bool Inside(double x,double y)=>x>=x1&&x<=x2&&y>=y1&&y<=y2;
        foreach(var r in d.Graph.Roads){var a=d.Graph.LayNut(r.TuNut);var b=d.Graph.LayNut(r.DenNut);if(Inside(a.X/2+b.X/2,a.Y/2+b.Y/2))roads.Add((r.Id,(long)referenceLevel-r.MucNuocCm));}
        foreach(var t in d.Records)if(d.AtSiteCount(t)>0&&Inside(t.X,t.Y))requests.Add((t.Id,(long)referenceLevel-t.MucNuocCm));
    }
    public static int Depth(int level,long elevation)=>(int)Math.Clamp((long)level-elevation,0,int.MaxValue);
    public void Apply(int level)
    {
        if(level<0)throw new ArgumentException("Mực nước phải không âm");
        foreach(var entry in roads)foreach(var r in d.Graph.Roads)if(r.Id==entry.Id){int depth=Depth(level,entry.Elevation);if(depth!=r.MucNuocCm)d.CapNhatDuong(r.Id,depth,r.BiChan);break;}
        foreach(var entry in requests)foreach(var t in d.Records)if(t.Id==entry.Id&&d.AtSiteCount(t)>0){int depth=Depth(level,entry.Elevation);if(depth!=t.MucNuocCm)d.CapNhatMucNuocTin(t.Id,depth);break;}
        Level=level;d.Journal.Ghi(d.Now,0,$"Mực nước vùng: {level} cm; {roads.Count} đường trong vùng");
    }
}
