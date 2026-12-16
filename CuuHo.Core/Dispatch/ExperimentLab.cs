using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using CuuHo.Core.Data;
namespace CuuHo.Core.Dispatch;

/// <summary>Thực nghiệm độc lập, cùng dữ liệu và giới hạn thời gian cho mỗi chính sách.</summary>
public static class ExperimentLab
{
    public enum Policy { FIFO, Greedy, MultiStop, Cooperative, Optimal }
    public sealed record Result(Policy Strategy,int Seed,int Requests,int Boats,int Horizon,int Total,int Safe,int AtSite,int Onboard,int Trips,double Elapsed,double Travel,double? MeanPickup,double? MeanSafety,double? MeanInjuredGroupPickup,double RuntimeMs,int OptimalRounds,int FallbackRounds,string Stop)
    {
        public double Rate=>Total==0?0:100.0*Safe/Total;
    }
    public static Result Run(Policy policy,int count,int boats,int seed,int horizon)
    {
        if(!Enum.IsDefined(policy)||count<1||count>500||boats<1||boats>30||horizon<1||horizon>3000)throw new ArgumentOutOfRangeException("Cấu hình thực nghiệm ngoài giới hạn");
        var(d,events)=SimulationDataGenerator.Create(count,boats,seed,policy==Policy.FIFO);
        var f=new MultiStopFleet(d){AllowPartialPickup=true,AllowDetour=(int)policy>=(int)Policy.MultiStop,PickOnReturn=(int)policy>=(int)Policy.MultiStop,CooperativePickup=(int)policy>=(int)Policy.Cooperative,OptimizeFleet=policy==Policy.Optimal};
        int total=0;foreach(var t in events)total+=t.SoNguoi;
        // Không để hồ sơ chưa xuất hiện bị loại khỏi mẫu số; chạy đủ lịch đến hoặc ghi rõ giới hạn.
        int next=0,optimal=0,fallback=0;var start=d.Now;string stop="Horizon";var sw=Stopwatch.StartNew();
        for(int minute=0;;minute++){
            while(next<events.Count&&events[next].ThoiDiem<=d.Now)d.TiepNhan(events[next++]);
            if(minute==horizon){if(next==events.Count&&f.DeliveredPeople==total)stop="Complete";break;}
            bool free=false;foreach(var b in d.Boats)if(b.DangRanh){free=true;break;}
            if(free&&d.Waiting().Count>0){f.Dispatch();if(policy==Policy.Optimal){if(f.LastAssignment.Contains("dự phòng"))fallback++;else optimal++;}}
            f.Advance(0);
            if(next==events.Count&&f.DeliveredPeople==total){stop="Complete";break;}
            if(next==events.Count&&f.Trips.Count==0){stop="NoProgress";break;}
            f.Advance(1);
        }
        sw.Stop();var integrity=f.CheckIntegrity();if(integrity.Count>0)throw new InvalidOperationException("Sai bất biến thực nghiệm: "+integrity[0]);int site=total;foreach(var t in d.Records)site-=d.DeliveredCount(t)+d.CarriedCount(t);
        if(total!=site+f.OnboardCount+f.DeliveredPeople)throw new InvalidOperationException("Sai bảo toàn người");
        return new(policy,seed,count,boats,horizon,total,f.DeliveredPeople,site,f.OnboardCount,f.DeliveredTrips,(d.Now-start).TotalMinutes,f.TotalTravelMinutes,f.DeliveredPeople==0?null:f.PersonWaitPickup/f.DeliveredPeople,f.DeliveredPeople==0?null:f.PersonWaitSafety/f.DeliveredPeople,f.DeliveredInjuredGroupPeople==0?null:f.InjuredGroupWaitPickup/f.DeliveredInjuredGroupPeople,sw.Elapsed.TotalMilliseconds,optimal,fallback,stop);
    }
    public static string Csv(IEnumerable<Result> rows)
    {
        string N(double? x)=>x?.ToString("0.###",CultureInfo.InvariantCulture)??"";
        var s=new StringBuilder("policy,seed,requests,boats,horizon,total,safe,not_yet_safe_at_site_or_future,onboard,rescue_pct,trips,elapsed_min,travel_boat_min,mean_pickup_delivered_person_min,mean_safety_delivered_person_min,mean_pickup_delivered_injured_group_person_min,runtime_ms,optimal_attempt_rounds,fallback_rounds,stop\n");
        foreach(var r in rows)s.AppendLine(string.Join(",",r.Strategy,r.Seed,r.Requests,r.Boats,r.Horizon,r.Total,r.Safe,r.AtSite,r.Onboard,N(r.Rate),r.Trips,N(r.Elapsed),N(r.Travel),N(r.MeanPickup),N(r.MeanSafety),N(r.MeanInjuredGroupPickup),N(r.RuntimeMs),r.OptimalRounds,r.FallbackRounds,r.Stop));
        return s.ToString();
    }
}
