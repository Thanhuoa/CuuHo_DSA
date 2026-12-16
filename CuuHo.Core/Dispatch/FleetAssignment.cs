using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Dispatch;

/// <summary>Ghép tối đa một xuồng/hồ sơ trong một vòng bằng DP bitmask, không sửa trạng thái.</summary>
public static class FleetAssignment
{
    public sealed record Candidate(int Count,TuyenDuong Route);
    public sealed record Pair(int Request,int Boat);
    private sealed record State(ulong Priority,long People,double Eta,Pair? Last,State? Parent);
    private static bool Better(State a,State? b)=>b==null||a.Priority>b.Priority||
        (a.Priority==b.Priority&&(a.People>b.People||(a.People==b.People&&a.Eta<b.Eta)));
    /// <summary>Hàng theo thứ tự ưu tiên. So sánh từ điển tập hồ sơ, số người, rồi tổng ETA thấp nhất.</summary>
    public static List<Pair> Solve(Candidate?[,] candidates)
    {
        int r=candidates.GetLength(0),b=candidates.GetLength(1);
        if(r>20||b>10)throw new ArgumentException("Tối đa 20 hồ sơ và 10 xuồng trong một vòng");
        var dp=new State?[1<<b];dp[0]=new(0,0,0,null,null);
        for(int i=0;i<r;i++){
            var next=(State?[])dp.Clone(); // bỏ qua hồ sơ i hoặc ghép một xuồng chưa dùng
            for(int mask=0;mask<dp.Length;mask++)if(dp[mask] is State prev)
                for(int j=0;j<b;j++)if((mask&(1<<j))==0&&candidates[i,j] is Candidate c&&c.Count>0&&c.Route.TimThay&&double.IsFinite(c.Route.TongPhut)&&c.Route.TongPhut>=0){
                    int m=mask|(1<<j);var candidate=new State(prev.Priority|(1UL<<(r-1-i)),prev.People+c.Count,prev.Eta+c.Route.TongPhut,new(i,j),prev);
                    if(Better(candidate,next[m]))next[m]=candidate;
                }
            dp=next;
        }
        State? best=null;foreach(var s in dp)if(s!=null&&Better(s,best))best=s;
        var result=new List<Pair>();for(var s=best;s!=null&&s.Last!=null;s=s.Parent)result.Add(s.Last);result.Reverse();return result;
    }
}
