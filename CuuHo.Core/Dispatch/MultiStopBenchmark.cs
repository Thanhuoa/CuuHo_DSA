using System;
using System.Diagnostics;
using CuuHo.Core.Data;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Dispatch;

/// <summary>So sánh hai chính sách có cùng quy tắc quay trạm, cùng dữ liệu và cùng đồng hồ.</summary>
public static class MultiStopBenchmark
{
    public sealed record Result(string Policy,int CompletedGroups,int CompletedPeople,int Waiting,int Onboard,int ActiveTrips,int Trips,double MeanWaitPickup,double MeanTimeSafety,double MeanOnboard,double TravelMinutes,double Makespan,double RuntimeMs,bool HitLimit);
    public static Result Run(int count=500,int boats=10,int seed=42,bool multi=true)
    {
        var(d,events)=SimulationDataGenerator.Create(count,boats,seed);
        var fleet=new MultiStopFleet(d){AllowDetour=multi,PickOnReturn=multi};
        var start=d.Now;var sw=Stopwatch.StartNew();int i=0;bool limit=false;
        // Các tin sinh theo phút nguyên. Hai phương án đều điều phối mỗi phút; các chặng kết thúc đúng mốc bên trong Advance.
        for(int minute=0;;minute++){
            while(i<events.Count&&events[i].ThoiDiem<=d.Now)d.TiepNhan(events[i++]);
            fleet.Dispatch();fleet.Advance(0);
            if(i==events.Count&&fleet.Trips.Count==0)break;
            if(minute>=10000){limit=true;break;}
            fleet.Advance(1);
        }
        sw.Stop();int waiting=0;foreach(var t in d.Records)if(t.TrangThai==TrangThaiTin.ChoXuLy)waiting++;
        int n=fleet.DeliveredGroups;return new(multi?"MultiStop":"SingleStop",n,fleet.DeliveredPeople,waiting,fleet.OnboardCount,fleet.Trips.Count,fleet.DeliveredTrips,n==0?0:fleet.TotalWaitToPickup/n,n==0?0:fleet.TotalWaitToSafety/n,n==0?0:fleet.TotalTimeOnboard/n,fleet.TotalTravelMinutes,(d.Now-start).TotalMinutes,sw.Elapsed.TotalMilliseconds,limit);
    }
}
