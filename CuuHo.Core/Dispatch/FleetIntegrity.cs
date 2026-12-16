using System;
using System.Collections.Generic;
using CuuHo.Core.Structures;
using CuuHoLuLut.Contracts;

namespace CuuHo.Core.Dispatch;

/// <summary>Đối chiếu các sổ độc lập ở biên thao tác. Không tự chữa dữ liệu.</summary>
internal static class FleetIntegrity
{
    public static IReadOnlyList<string> Check(RescueDispatcher d, MultiStopFleet fleet)
    {
        var errors = new List<string>();
        var records = new ChainedHashTable<int,TinCauCuu>();
        var boats = new ChainedHashTable<int,Xuong>();
        var trips = new ChainedHashTable<int,MultiStopFleet.Trip>();
        var expected = new ChainedHashTable<(int,int),long>();
        var actual = new ChainedHashTable<(int,int),long>();
        var carried = new ChainedHashTable<int,long>();
        var reserved = new ChainedHashTable<int,long>();
        var targets = new ChainedHashTable<int,RescueDispatcher.Mission>();
        var bookings = new ChainedHashTable<int,(int Node,int Count)>();
        var stationReserved = new ChainedHashTable<int,long>();
        long safe = 0, on = 0, total = 0, site = 0, occupied = 0;
        bool Node(int n) => n >= 0 && n < d.Graph.SoNut;
        bool Station(int n) => Node(n) && d.Graph.LayNut(n).LaTramCuuHo;
        static void Add<K>(ChainedHashTable<K,long> h,K k,long n) where K:notnull
        { h.ThuTim(k,out long prior); h.GanGiaTri(k,prior+n); }
        foreach(var t in d.Records)
        {
            if(records.ThuTim(t.Id,out _))errors.Add($"Hồ sơ #{t.Id}: ID trùng");
            records.GanGiaTri(t.Id,t);
        }
        foreach(var b in d.Boats)
        {
            if(boats.ThuTim(b.Id,out _))errors.Add($"Xuồng {b.Id}: ID trùng");
            boats.GanGiaTri(b.Id,b);
            if(!Node(b.NutHienTai)||b.SucChua<=0)errors.Add($"Xuồng {b.Id}: vị trí hoặc sức chứa sai");
        }
        foreach(var m in d.Missions)
        {
            if(!records.ThuTim(m.Tin.Id,out var rec)||!ReferenceEquals(rec,m.Tin)||!boats.ThuTim(m.Boat.Id,out var boat)||!ReferenceEquals(boat,m.Boat))errors.Add("Nhiệm vụ tham chiếu sai hồ sơ/xuồng");
            if(m.PickupCount<=0||m.PickupCount>m.Boat.SucChua)errors.Add($"Xuồng {m.Boat.Id}: số ghế đặt không hợp lệ");
            if(targets.ThuTim(m.Boat.Id,out _))errors.Add($"Xuồng {m.Boat.Id}: nhiều nhiệm vụ đón đồng thời");
            targets.GanGiaTri(m.Boat.Id,m);Add(reserved,m.Tin.Id,m.PickupCount);
        }
        foreach(var t in fleet.Trips)
        {
            int id=t.Boat.Id;long load=0;
            if(trips.ThuTim(id,out _))errors.Add($"Xuồng {id}: chuyến trùng");
            trips.GanGiaTri(id,t);
            if(!boats.ThuTim(id,out var b)||!ReferenceEquals(b,t.Boat)||t.Boat.DangRanh)errors.Add($"Xuồng {id}: trạng thái chuyến sai");
            foreach(var p in t.Passengers)
            {
                if(p.Count<=0||!records.ThuTim(p.Tin.Id,out var rec)||!ReferenceEquals(rec,p.Tin))errors.Add($"Xuồng {id}: nhóm hành khách không hợp lệ");
                Add(expected,(p.Tin.Id,id),p.Count);Add(carried,p.Tin.Id,p.Count);load+=p.Count;
            }
            on+=load;
            if(load<0||load+(t.Target?.PickupCount??0)>t.Boat.SucChua)errors.Add($"Xuồng {id}: quá tải hoặc đặt ghế vượt sức chứa");
            targets.ThuTim(id,out var target);
            if(!ReferenceEquals(target,t.Target))errors.Add($"Xuồng {id}: mục tiêu không khớp sổ nhiệm vụ");
            if(t.Edge!=null&&(!Node(t.EdgeTo)||!double.IsFinite(t.EdgeDuration)||!double.IsFinite(t.EdgeElapsed)||t.EdgeElapsed<0||t.EdgeElapsed>t.EdgeDuration+1e-7||!((t.Edge.TuNut==t.Boat.NutHienTai&&t.Edge.DenNut==t.EdgeTo)||(t.Edge.DenNut==t.Boat.NutHienTai&&t.Edge.TuNut==t.EdgeTo))))errors.Add($"Xuồng {id}: tiến độ cạnh sai");
            if(t.State==MultiStopFleet.Phase.AwaitUnload&&(!Station(t.Boat.NutHienTai)||t.Edge!=null||t.Target!=null||t.Station!=t.Boat.NutHienTai))errors.Add($"Xuồng {id}: chưa ở trạm hợp lệ để trả người");
        }
        foreach(var b in d.Boats)
        {
            bool active=trips.ThuTim(b.Id,out _);
            if(b.DangRanh==active)errors.Add($"Xuồng {b.Id}: cờ rảnh không khớp chuyến");
            if(targets.ThuTim(b.Id,out _)&&!active)errors.Add($"Xuồng {b.Id}: nhiệm vụ không có chuyến");
        }
        foreach(var row in d.OnboardSnapshot())foreach(var e in row)
        {
            if(e.Value<=0)errors.Add("Sổ hành khách có số lượng không dương");
            actual.GanGiaTri(e.Key,e.Value);expected.ThuTim(e.Key,out long n);
            if(n!=e.Value)errors.Add($"Hồ sơ {e.Key.TinId}, xuồng {e.Key.BoatId}: tải không khớp sổ");
        }
        foreach(var row in expected.Snapshot())foreach(var e in row){actual.ThuTim(e.Key,out long n);if(n!=e.Value)errors.Add($"Hành khách {e.Key}: thiếu hoặc sai số trong sổ");}
        foreach(var t in d.Records)
        {
            long saved=d.RecordedDelivered(t), c=d.CarriedCount(t), a=(long)t.SoNguoi-saved-c;
            carried.ThuTim(t.Id,out long fromTrips);reserved.ThuTim(t.Id,out long held);
            if(t.SoNguoi<=0||saved<0||c<0||a<0||held<0||held>a||c!=fromTrips||d.DeliveredCount(t)!=saved||d.ReservedCount(t)!=held)errors.Add($"Hồ sơ #{t.Id}: sai số người/đặt chỗ");
            if((t.TrangThai==TrangThaiTin.DaCuu)!=(saved==t.SoNguoi))errors.Add($"Hồ sơ #{t.Id}: trạng thái hoàn thành sai");
            total+=t.SoNguoi;safe+=saved;site+=a;
        }
        foreach(var b in fleet.Shelters.BookingSnapshot())
        {
            if(bookings.ThuTim(b.Boat,out _)||!Station(b.Node)||b.Count<=0||!trips.ThuTim(b.Boat,out _))errors.Add($"Xuồng {b.Boat}: đặt chỗ trạm không hợp lệ");
            bookings.GanGiaTri(b.Boat,(b.Node,b.Count));Add(stationReserved,b.Node,b.Count);
        }
        foreach(var t in fleet.Trips)
        {
            long need=(long)t.Load+(t.Target?.PickupCount??0);bool found=bookings.ThuTim(t.Boat.Id,out var b);
            if((need>0&&(!found||b.Node!=t.Station||b.Count!=need))||(need==0&&found))errors.Add($"Xuồng {t.Boat.Id}: đặt chỗ tại trạm không khớp tải và mục tiêu");
        }
        foreach(var s in fleet.Shelters.Stations)
        {
            stationReserved.ThuTim(s.Node,out long held);occupied+=s.Occupied;
            if(s.Occupied<0||s.Capacity<0||s.Occupied+held>s.Capacity||s.Water<0||s.Food<0||s.Medical<0||((held>0||s.Occupied>0)&&!Station(s.Node)))errors.Add($"Trạm {s.Node}: quá tải hoặc tài nguyên sai");
        }
        foreach(var row in fleet.Fuel.Snapshot())foreach(var e in row)
        {
            var t=e.Value;if(!double.IsFinite(t.Capacity)||!double.IsFinite(t.Remaining)||!double.IsFinite(t.Reserve)||t.Capacity<=0||t.Remaining<0||t.Remaining>t.Capacity||t.Reserve<0||t.Reserve>t.Capacity)errors.Add($"Xuồng {e.Key}: nhiên liệu sai");
        }
        if(!double.IsFinite(fleet.Fuel.Consumed)||fleet.Fuel.Consumed<0)errors.Add("Tổng nhiên liệu sai");
        if(safe!=fleet.DeliveredPeople||on!=fleet.OnboardCount||total!=site+on+safe||occupied+fleet.Shelters.DepartedPeople!=safe)errors.Add("Tổng người không khớp hồ sơ / chuyến / trạm");
        return errors;
    }
}
