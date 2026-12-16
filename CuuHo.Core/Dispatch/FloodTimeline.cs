using System;
using System.Collections.Generic;
using CuuHo.Core.Structures;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Dispatch;

/// <summary>Lịch sự kiện giả lập: Min-Heap theo thời điểm, cùng giờ theo thứ tự đăng ký.</summary>
public sealed class FloodTimeline
{
    public sealed class Entry
    {
        public int Id {get;init;}
        public DateTime At {get;init;}
        public string Description {get;init;}="";
        public string Result {get;internal set;}="Chờ";
        internal Action Apply {get;init;}=null!;
    }
    private readonly RescueDispatcher d;
    private readonly MultiStopFleet fleet;
    private readonly DateTime start;
    private readonly MinHeap<Entry> queue=new((a,b)=>{int c=a.At.CompareTo(b.At);return c!=0?c:a.Id.CompareTo(b.Id);});
    private readonly List<Entry> entries=new();
    public IReadOnlyList<Entry> Entries=>entries;
    public int Pending=>queue.SoLuong;
    private DateTime? nextDispatch;
    public bool IdleSettled {get;private set;}
    private bool AllIdle()
    {foreach(var t in fleet.Trips)if(t.State!=MultiStopFleet.Phase.Blocked&&t.State!=MultiStopFleet.Phase.AwaitUnload)return false;return true;}
    public FloodTimeline(RescueDispatcher dispatcher,MultiStopFleet fleet){d=dispatcher;this.fleet=fleet;start=d.Now;}
    private void Add(double after,string text,Action action)
    {
        if(!double.IsFinite(after)||after<0||after>10080)throw new ArgumentException("Hẹn từ 0 đến 10080 phút tính từ hiện tại");
        var entry=new Entry{Id=checked(entries.Count+1),At=d.Now.AddMinutes(after),Description=text,Apply=action};
        queue.Them(entry,(entry.At-start).TotalMinutes);entries.Add(entry);
    }
    public void ScheduleRegion(double after,RegionalFlood region,int level)
    {if(level<0)throw new ArgumentException("Mực nước không hợp lệ");Add(after,$"Mực nước vùng: {level} cm",()=>region.Apply(level));}
    public void ScheduleRoad(double after,int id,int depth,bool blocked)
    {
        bool found=false;foreach(var r in d.Graph.Roads)if(r.Id==id)found=true;
        if(!found||depth<0)throw new ArgumentException("Đường hoặc mức nước không hợp lệ");
        Add(after,$"Đường #{id}: {depth} cm, {(blocked?"chặn":"mở")}",()=>d.CapNhatDuong(id,depth,blocked));
    }
    public void ScheduleWater(double after,int tinId,int depth)
    {
        bool found=false;foreach(var t in d.Records)if(t.Id==tinId&&t.TrangThai!=TrangThaiTin.DaCuu)found=true;
        if(!found||depth<0)throw new ArgumentException("Hồ sơ hoặc mức nước không hợp lệ");
        Add(after,$"Hồ sơ #{tinId}: nước {depth} cm",()=>d.CapNhatMucNuocTin(tinId,depth));
    }
    public void ScheduleRequest(double after,TinCauCuu tin)
    {
        // Chụp bản sao: thay đổi biểu mẫu sau khi hẹn không ảnh hưởng sự kiện.
        var copy=new TinCauCuu{Id=tin.Id,SoDienThoai=tin.SoDienThoai,NutGiaoId=tin.NutGiaoId,X=tin.X,Y=tin.Y,SoNguoi=tin.SoNguoi,CoTreEm=tin.CoTreEm,CoNguoiGia=tin.CoNguoiGia,CoNguoiBiThuong=tin.CoNguoiBiThuong,MucNuocCm=tin.MucNuocCm,NoiDung=tin.NoiDung};
        _=d.Graph.LayNut(copy.NutGiaoId);
        if(copy.SoNguoi<=0||copy.MucNuocCm<0||copy.Id<0||string.IsNullOrWhiteSpace(copy.SoDienThoai))throw new ArgumentException("Tin hẹn không hợp lệ");
        Add(after,$"Tin mới #{copy.Id}: {copy.SoNguoi} người tại nút {copy.NutGiaoId}",()=>{var node=d.Graph.LayNut(copy.NutGiaoId);copy.X=node.X;copy.Y=node.Y;copy.ThoiDiem=d.Now;d.TiepNhan(copy);});
    }
    private bool ApplyDue()
    {
        bool any=false;
        while(queue.TryPeek(out var e,out _)&&e.At<=d.Now)
        {
            queue.ThuLay(out e,out _);any=true;
            try{e.Apply();e.Result="Đã áp dụng";}
            catch(ArgumentException ex){e.Result="Không áp dụng: "+ex.Message;}
            catch(InvalidOperationException ex){e.Result="Không áp dụng: "+ex.Message;}
            d.Journal.Ghi(d.Now,0,$"Sự kiện #{e.Id}: {e.Description} – {e.Result}");
        }
        return any;
    }
    private void Settle(bool autoUnload,bool autoDispatch,bool force)
    {
        bool wasIdle=AllIdle();fleet.Advance(0,autoUnload);
        if(!wasIdle||!AllIdle())IdleSettled=false;
        if(!autoDispatch)return;
        bool due=nextDispatch.HasValue&&nextDispatch.Value<=d.Now;
        if(force||due){fleet.Dispatch();fleet.Advance(0,autoUnload);IdleSettled=AllIdle();}
        if(due){var at=nextDispatch!.Value;do{at=at.AddMinutes(1);}while(at<=d.Now);nextDispatch=at;}
    }
    /// <summary>Không nhảy qua mốc sự kiện. Nếu trùng giờ, hoàn tất chặng đến mốc rồi áp dụng sự kiện.</summary>
    public void Advance(double minutes,bool autoUnload=true,bool autoDispatch=false)
    {
        if(!double.IsFinite(minutes)||minutes<0||minutes>10080)throw new ArgumentException("Bước thời gian không hợp lệ");
        var end=d.Now.AddMinutes(minutes);
        if(!autoDispatch){nextDispatch=null;IdleSettled=false;}
        else if(!nextDispatch.HasValue)nextDispatch=d.Now;
        bool due=ApplyDue();Settle(autoUnload,autoDispatch,due||minutes==0);
        while(d.Now<end)
        {
            DateTime boundary=end;
            if(queue.TryPeek(out var next,out _)&&next.At<boundary)boundary=next.At;
            if(autoDispatch&&nextDispatch.HasValue&&nextDispatch.Value<boundary)boundary=nextDispatch.Value;
            bool wasIdle=AllIdle();fleet.Advance(Math.Max(0,(boundary-d.Now).TotalMinutes),autoUnload);
            // Làm tròn TimeSpan có thể làm lệch vài tick, chỉ bù tiến đồng hồ nếu cần.
            if(d.Now<boundary)d.AdvanceTo(boundary);
            if(!wasIdle||!AllIdle())IdleSettled=false;
            due=ApplyDue();Settle(autoUnload,autoDispatch,due);
        }
    }
}
