using System;
using CuuHo.Core.Structures;
namespace CuuHo.Core.Dispatch;
/// <summary>Nhiên liệu giả lập; không phải thông số phương tiện thật.</summary>
public sealed class FuelLedger
{
    public sealed class Tank { public double Capacity {get;internal set;}=100; public double Remaining {get;internal set;}=100; public double Reserve {get;internal set;}=15; public bool Maintenance {get;internal set;} }
    private readonly ChainedHashTable<int,Tank> tanks=new();
    public bool Enabled {get;set;}
    public double Consumed {get;private set;}
    public Tank Get(int id){if(tanks.ThuTim(id,out var t))return t;t=new();tanks.GanGiaTri(id,t);return t;}
    public static double Cost(double minutes,int load)=>minutes*(1+0.05*load);
    public bool CanPlan(int id,double cost){var t=Get(id);return !Enabled||(!t.Maintenance&&double.IsFinite(cost)&&cost>=0&&cost+t.Reserve<=t.Remaining+1e-8);}
    public bool CanMove(int id,double minutes,int load)
    {double c=Cost(minutes,load);return minutes>=0&&load>=0&&double.IsFinite(c)&&(!Enabled||c<=Get(id).Remaining+1e-8);}
    internal (int Key,Tank Value)[][] Snapshot()=>tanks.Snapshot();
    public void Burn(int id,double minutes,int load){if(!CanMove(id,minutes,load))throw new InvalidOperationException("Thiếu nhiên liệu hoặc tiêu hao không hợp lệ");if(!Enabled)return;var t=Get(id);double c=Cost(minutes,load);t.Remaining=Math.Max(0,t.Remaining-c);Consumed+=c;}
    public void Configure(int id,double capacity,double remaining,double reserve,bool maintenance){if(!double.IsFinite(capacity)||!double.IsFinite(remaining)||!double.IsFinite(reserve)||capacity<=0||remaining<0||remaining>capacity||reserve<0||reserve>capacity)throw new ArgumentException("Cấu hình nhiên liệu không hợp lệ");var t=Get(id);t.Capacity=capacity;t.Remaining=remaining;t.Reserve=reserve;t.Maintenance=maintenance;}
}
