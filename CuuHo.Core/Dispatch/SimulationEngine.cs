using System;
using System.Collections.Generic;
using System.Diagnostics;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Data;
namespace CuuHo.Core.Dispatch;
public static class SimulationEngine
{
    public sealed record Result(string Policy,int Completed,int Waiting,double MeanWait,double MeanHighWait,double MeanInjuredWait,double Makespan,double RuntimeMs);
    public static Result Run(int count=500,int boats=10,int seed=42,bool fifo=false)
    {
        var (d,events)=SimulationDataGenerator.Create(count,boats,seed,fifo);var start=d.Now;var watch=Stopwatch.StartNew();var jobs=new List<(int Tin,int Boat,DateTime End)>();int i=0,done=0,high=0,inj=0;double sum=0,sh=0,si=0;
        while(true)
        {
            // Hoàn thành trước, rồi nhận toàn bộ tin cùng thời điểm, rồi điều phối.
            for(int j=jobs.Count-1;j>=0;j--)if(jobs[j].End<=d.Now){d.HoanThanh(jobs[j].Tin,jobs[j].Boat);jobs.RemoveAt(j);done++;}
            while(i<events.Count&&events[i].ThoiDiem<=d.Now)d.TiepNhan(events[i++]);
            while(d.DieuPhoiTiepTheo(out var t,out var b,out var r)){double wait=(d.Now-t.ThoiDiem).TotalMinutes;sum+=wait;if((t.CoNguoiBiThuong||new PriorityCalculator().TinhDiem(t,t.ThoiDiem)>=75)){high++;sh+=wait;}if(t.CoNguoiBiThuong){inj++;si+=wait;}jobs.Add((t.Id,b.Id,d.Now.AddMinutes(r.TongPhut+10)));}
            DateTime? next=i<events.Count?events[i].ThoiDiem:null;foreach(var j in jobs)if(next==null||j.End<next.Value)next=j.End;if(next==null)break;d.AdvanceTo(next.Value);
        }
        watch.Stop();return new(fifo?"FIFO":"Max-Heap",done,count-done,done==0?0:sum/done,high==0?0:sh/high,inj==0?0:si/inj,(d.Now-start).TotalMinutes,watch.Elapsed.TotalMilliseconds);
    }
}
