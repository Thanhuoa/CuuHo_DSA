using System;
using System.Collections.Generic;
using CuuHo.Core.Graph;
using CuuHoLuLut.Contracts;

namespace CuuHo.Core.Dispatch;

/// <summary>Điều phối chuyến đa điểm. Mỗi xuồng giữ tải đến khi về một trạm an toàn.</summary>
public sealed class MultiStopFleet
{
    public enum Phase { Travel, Pickup, Return, AwaitUnload, Blocked }
    public sealed record Passenger(TinCauCuu Tin, int Count, DateTime PickedAt, DateTime Deadline);
    public sealed class Trip
    {
        public Xuong Boat { get; init; } = null!;
        public int Home { get; init; }
        public int Station { get; internal set; }
        public RescueDispatcher.Mission? Target { get; internal set; }
        public List<Passenger> Passengers { get; } = new();
        public List<string> History { get; } = new();
        public TuyenDuong Route { get; internal set; } = new();
        public DoanDuong? Edge { get; internal set; }
        public int EdgeTo { get; internal set; }
        public double EdgeDuration { get; internal set; }
        public double EdgeElapsed { get; internal set; }
        public double PickupElapsed { get; internal set; }
        public Phase State { get; internal set; }
        public string Notice { get; internal set; } = "";
        public int Load { get { int n=0; foreach(var p in Passengers)n+=p.Count; return n; } }
        public bool HasInjured { get { foreach(var p in Passengers)if(p.Tin.CoNguoiBiThuong)return true;return false; } }
        public int FreeSeats => Boat.SucChua-Load;
        public bool Returning => Target==null;
    }
    private readonly RescueDispatcher d;
    private readonly Dijkstra path=new();
    private readonly List<Trip> trips=new();
    private readonly List<(int BoatId,int Home)> homes=new();
    public IReadOnlyList<Trip> Trips=>trips;
    public FuelLedger Fuel {get;}=new();
    public ShelterLedger Shelters {get;}=new();
    public const double ServiceMinutes=10;
    // Hệ số cố định trong một phiên, đơn vị cm/người; 0 dùng để đối chiếu mô hình cũ.
    public int DepthPerPassenger {get;}
    public int RequiredDepth(Xuong boat,int load)=>LoadDepthPolicy.RequiredDepth(boat,load,DepthPerPassenger);
    private Xuong ForLoad(Xuong boat,int load)=>LoadDepthPolicy.ForLoad(boat,load,DepthPerPassenger);
    public sealed record RoutePreview(int CurrentDepth,int LoadedDepth,TuyenDuong Outbound,int Station,TuyenDuong Return);
    /// <summary>Thử tuyến với tải giả định, không đổi trạng thái xuồng/hồ sơ.</summary>
    public RoutePreview Preview(Xuong boat,int from,int target,int currentLoad,int pickup)
    {
        if(pickup<0||currentLoad<0||currentLoad>boat.SucChua||pickup>boat.SucChua-currentLoad)
            throw new ArgumentException("Tải giả định vượt sức chứa hoặc âm");
        int next=currentLoad+pickup;var outbound=To(from,target,boat,currentLoad);var ret=ReturnPath(target,boat,next,FuelLedger.Cost(outbound.TongPhut,currentLoad));
        return new(RequiredDepth(boat,currentLoad),RequiredDepth(boat,next),outbound,ret.Station,ret.Route);
    }
    public bool CooperativePickup {get=>d.CooperativePickup;set=>d.ConfigureCooperation(value);}
    public bool OptimizeFleet {get;set;}
    public string LastAssignment {get;private set;}="Tham lam";
    public int LastDispatchCount {get;private set;}
    public double LastDispatchEta {get;private set;}
    public bool AllowPartialPickup {get;set;} // mặc định tắt để giữ tương thích test cũ
    public bool AllowDetour {get;set;}=true;
    public bool PickOnReturn {get;set;}=true;
    public double MaxExtraMinutes {get;set;}=15;
    public double MaxOnboardMinutes {get;set;}=60;
    public int DeliveredTrips {get;private set;}
    public int DeliveredPeople {get;private set;}
    public int DeliveredGroups {get;private set;}
    public int DeliveredBatches {get;private set;}
    public double TotalWaitToPickup {get;private set;}
    public double TotalWaitToSafety {get;private set;}
    public double TotalTimeOnboard {get;private set;}
    public double TotalTravelMinutes {get;private set;}
    public double PersonWaitPickup {get;private set;}
    public double PersonWaitSafety {get;private set;}
    public double InjuredGroupWaitPickup {get;private set;}
    public int DeliveredInjuredGroupPeople {get;private set;}
    public MultiStopFleet(RescueDispatcher dispatcher,int depthPerPassenger=2)
    {
        if(depthPerPassenger<0)throw new ArgumentOutOfRangeException(nameof(depthPerPassenger));
        d=dispatcher;DepthPerPassenger=depthPerPassenger;
        foreach(var b in d.Boats){_=RequiredDepth(b,b.SucChua);homes.Add((b.Id,b.NutHienTai));}
        d.AttachFleet(this);
    }
    internal bool StationInUse(int node)
    {if(Shelters.Get(node).Occupied>0||Shelters.Reserved(node)>0)return true;foreach(var t in trips)if(t.Station==node)return true;return false;}
    internal void TrimBooking(RescueDispatcher.Mission m)
    {var t=FindTrip(m.Boat.Id);if(t==null||t.Target!=m)throw new InvalidOperationException("Thiếu chuyến khi giảm đặt chỗ");if(!Shelters.TryReserve(t.Boat.Id,t.Station,t.Load+m.PickupCount))throw new InvalidOperationException("Không giảm được đặt chỗ trạm");}
    /// <summary>Đối chiếu trạng thái ổn định, không điều phối hoặc thay đổi dữ liệu.</summary>
    public IReadOnlyList<string> CheckIntegrity()=>FleetIntegrity.Check(d,this);
    public int HomeOf(Xuong b){foreach(var h in homes)if(h.BoatId==b.Id)return h.Home;throw new ArgumentException("Xuồng không tồn tại");}
    public Trip? FindTrip(int boatId){foreach(var t in trips)if(t.Boat.Id==boatId)return t;return null;}
    public int OnboardCount {get{int total=0;foreach(var t in trips)total+=t.Load;return total;}}
    private TuyenDuong To(int a,int b,Xuong boat,int load)=>path.TimDuong(d.Graph,a,b,ForLoad(boat,load));
    // Ưu tiên trạm gốc; nếu không thể về, chọn trạm khác gần nhất có đường đi.
    private (int Station,TuyenDuong Route) ReturnPath(int from,Xuong b,int load,double outboundCost=0,bool emergency=false)
    {
        int home=HomeOf(b);if(d.Graph.LayNut(home).LaTramCuuHo&&Shelters.Available(home,b.Id)>=load){var r=To(from,home,b,load);if(r.TimThay&&FuelOkay(b,r,load,outboundCost,emergency))return(home,r);}
        int chosen=-1;var best=new TuyenDuong{TongPhut=double.PositiveInfinity};
        for(int i=0;i<d.Graph.SoNut;i++)if(d.Graph.LayNut(i).LaTramCuuHo&&Shelters.Available(i,b.Id)>=load){var r=To(from,i,b,load);if(r.TimThay&&FuelOkay(b,r,load,outboundCost,emergency)&&r.TongPhut<best.TongPhut){chosen=i;best=r;}}
        return(chosen,best);
    }
    private bool FuelOkay(Xuong b,TuyenDuong route,int load,double outboundCost,bool emergency)=>emergency?Fuel.CanMove(b.Id,route.TongPhut,load):Fuel.CanPlan(b.Id,outboundCost+FuelLedger.Cost(route.TongPhut,load));
    // Tính số người có thể đón dựa trên cả ghế và đường về với tải dự kiến.
    // Tính đơn điệu: nếu tải n về được thì mọi tải nhỏ hơn cũng về được.
    private int FeasibleCount(TinCauCuu tin,Xuong boat,int load,RescueDispatcher.Mission? own=null)
    {
        int remaining=d.AvailableCount(tin,own),max=Math.Min(remaining,boat.SucChua-load);
        if(max<=0)return 0;
        var outward=To(boat.NutHienTai,tin.NutGiaoId,boat,load);if(!outward.TimThay)return 0;double cost=FuelLedger.Cost(outward.TongPhut,load);
        if(!AllowPartialPickup)return max==remaining&&ReturnPath(tin.NutGiaoId,boat,load+max,cost).Route.TimThay?max:0;
        int lo=0,hi=max;
        while(lo<hi){int mid=lo+(hi-lo)/2+1;if(ReturnPath(tin.NutGiaoId,boat,load+mid,cost).Route.TimThay)lo=mid;else hi=mid-1;}
        return lo;
    }
    public sealed record DispatchExplanation(int BoatId, string Code, string Detail, int FeasiblePeople, double? Eta);
    /// <summary>Chẩn đoán tại thời điểm hiện tại, không đặt chỗ hay phân công.</summary>
    public DispatchExplanation Explain(TinCauCuu tin,Xuong boat)
    {
        DispatchExplanation Result(string code,string detail,int count=0,double? eta=null)=>new(boat.Id,code,detail,count,eta);
        int remaining=d.AvailableCount(tin);
        if(tin.TrangThai!=TrangThaiTin.ChoXuLy||remaining==0)return Result("REQUEST","Hồ sơ chưa sẵn sàng phân công thêm");
        if(!boat.DangRanh)return Result("BUSY","Xuồng đang bận");
        if(Fuel.Enabled&&Fuel.Get(boat.Id).Maintenance)return Result("MAINTENANCE","Xuồng đang bảo dưỡng");
        int max=Math.Min(remaining,boat.SucChua);
        if(max<=0||(!AllowPartialPickup&&max<remaining))return Result("CAPACITY","Không đủ sức chứa; xem xét cứu từng phần");
        var outward=To(boat.NutHienTai,tin.NutGiaoId,boat,0);
        if(!outward.TimThay)return Result("OUTBOUND","Không có đường đi phù hợp độ sâu và trạng thái đường");
        int feasible=FeasibleCount(tin,boat,0);
        if(feasible>0)return Result("READY",feasible<remaining?"Có thể cứu từng phần":"Đủ điều kiện phân công ban đầu",feasible,outward.TongPhut);
        int load=AllowPartialPickup?1:remaining;
        bool station=false,route=false,space=false;
        for(int i=0;i<d.Graph.SoNut;i++)if(d.Graph.LayNut(i).LaTramCuuHo){
            station=true;var ret=To(tin.NutGiaoId,i,boat,load);if(!ret.TimThay)continue;route=true;
            if(Shelters.Available(i,boat.Id)<load)continue;space=true;
        }
        if(!station)return Result("STATION","Không có trạm tiếp nhận");
        if(!route)return Result("RETURN","Không có đường về với tải dự kiến");
        if(!space)return Result("SHELTER","Các trạm tiếp cận được không đủ chỗ");
        return Result("FUEL","Không đủ nhiên liệu đi/về và dự phòng");
    }
    /// <summary>Lý do chờ theo từng xuồng, dùng chung mã và nội dung với phòng chẩn đoán.</summary>
    internal string ExplainWaiting(TinCauCuu tin)
    {
        if(d.Boats.Count==0)return "[BUSY] Không có xuồng trong đội";
        var details=new List<string>();
        foreach(var boat in d.Boats)
        {
            var result=Explain(tin,boat);
            details.Add($"[{result.Code}] Xuồng X{result.BoatId}: {result.Detail}");
        }
        return string.Join("; ",details);
    }
    public int Dispatch(bool all=true)
    {
        LastDispatchCount=0;LastDispatchEta=0;LastAssignment="Tham lam theo hàng ưu tiên";
        if(all&&OptimizeFleet)
        {
            int optimal=DispatchOptimal();
            if(optimal>=0)
            {
                // Bitmask không đi qua DispatchWithReturn; ghi lý do cho các tin còn chờ.
                foreach(var tin in d.Waiting())d.RecordWaitingReason(tin.Id,ExplainWaiting(tin));
                return optimal;
            }
            LastAssignment="Tham lam dự phòng: vượt giới hạn tối ưu (10 xuồng / 20 hồ sơ)";
        }
        int count=0;
        do{
            Func<Xuong,TinCauCuu,bool>? fullReturn=null;
            Func<Xuong,TinCauCuu,int>? partialCount=null;
            if(AllowPartialPickup)partialCount=(b,t)=>FeasibleCount(t,b,0);
            else fullReturn=(b,t)=>FeasibleCount(t,b,0)>0;
            if(!d.DispatchWithReturn(out var tin,out var boat,out _,fullReturn,partialCount))break;
            RescueDispatcher.Mission? m=null;foreach(var job in d.Missions)if(job.Tin.Id==tin.Id&&job.Boat.Id==boat.Id){m=job;break;}
            if(m==null)throw new InvalidOperationException("Thiếu nhiệm vụ");
            Start(m);count++;
        }while(all);
        return count;
    }
    private void Start(RescueDispatcher.Mission m)
    {var ret=ReturnPath(m.Tin.NutGiaoId,m.Boat,m.PickupCount,FuelLedger.Cost(m.Route.TongPhut,0));if(!ret.Route.TimThay||!Shelters.TryReserve(m.Boat.Id,ret.Station,m.PickupCount))throw new InvalidOperationException("Không có chỗ tiếp nhận");LastDispatchCount++;LastDispatchEta+=m.Route.TongPhut;var boat=m.Boat;var trip=new Trip{Boat=boat,Home=HomeOf(boat),Station=ret.Station,Target=m,Route=m.Route,State=Phase.Travel};trip.History.Add($"Xuất phát nút {boat.NutHienTai}; nhận hồ sơ #{m.Tin.Id}, giữ {m.PickupCount} chỗ");trips.Add(trip);}
    // Một hồ sơ tối đa một xuồng trong mỗi vòng ghép; vòng sau có thể chia tiếp nếu bật phối hợp.
    private int DispatchOptimal()
    {
        int total=0;LastAssignment="Quy hoạch động bitmask: ưu tiên hồ sơ, số người, ETA";
        while(true){var free=new List<Xuong>();foreach(var b in d.Boats)if(b.DangRanh)free.Add(b);
            var waiting=d.Waiting();if(free.Count==0||waiting.Count==0)return total;
            if(free.Count>10||waiting.Count>20){if(total==0)return -1;return total;}
            var matrix=new FleetAssignment.Candidate?[waiting.Count,free.Count];
            for(int i=0;i<waiting.Count;i++)for(int j=0;j<free.Count;j++){
                var b=free[j];var tin=waiting[i];int n=FeasibleCount(tin,b,0);if(n<=0)continue;
                var route=To(b.NutHienTai,tin.NutGiaoId,b,0);if(route.TimThay)matrix[i,j]=new(n,route);
            }
            var plan=FleetAssignment.Solve(matrix);if(plan.Count==0)return total;
            int committed=0;
            foreach(var pair in plan){var candidate=matrix[pair.Request,pair.Boat]!;var tin=waiting[pair.Request];var boat=free[pair.Boat];int count=FeasibleCount(tin,boat,0);if(count<=0)continue;Start(d.ReserveInitial(tin,boat,candidate.Route,count));total++;committed++;}
            if(committed==0)return total;
        }
    }
    private void Log(Trip t,int id,string s){t.History.Add(s);d.Journal.Ghi(d.Now,id,$"Xuồng {t.Boat.Id}: {s}");}
    private bool WithinDeadline(Trip t,double minutes)
    {foreach(var p in t.Passengers)if((p.Deadline-d.Now).TotalMinutes+1e-7<minutes)return false;return true;}
    private bool CanAdd(Trip t,TinCauCuu candidate,int count,TuyenDuong outRoute,double serviceRemaining=ServiceMinutes)
    {
        if(count<=0||t.FreeSeats<count||t.HasInjured||!outRoute.TimThay)return false;
        var ret=ReturnPath(candidate.NutGiaoId,t.Boat,t.Load+count,FuelLedger.Cost(outRoute.TongPhut,t.Load));if(!ret.Route.TimThay)return false;
        return WithinDeadline(t,outRoute.TongPhut+serviceRemaining+ret.Route.TongPhut);
    }
    // Danh sách Waiting được lấy theo Max-Heap. Chọn hồ sơ ưu tiên cao nhất khả thi.
    private bool SelectExtra(Trip t,bool onlyHere)
    {
        if(t.Load==0||t.FreeSeats==0||t.HasInjured)return false;
        if(onlyHere?!PickOnReturn:!AllowDetour)return false;
        foreach(var next in d.Waiting()){
            if(onlyHere&&next.NutGiaoId!=t.Boat.NutHienTai)continue;
            var r=To(t.Boat.NutHienTai,next.NutGiaoId,t.Boat,t.Load);
            int count=FeasibleCount(next,t.Boat,t.Load);if(!CanAdd(t,next,count,r))continue;
            var ret=ReturnPath(next.NutGiaoId,t.Boat,t.Load+count,FuelLedger.Cost(r.TongPhut,t.Load));if(!ret.Route.TimThay||!Shelters.TryReserve(t.Boat.Id,ret.Station,t.Load+count))continue;t.Station=ret.Station;
            t.Target=d.ReserveExtra(next,t.Boat,r,count);t.Route=r;t.PickupElapsed=0;Log(t,next.Id,onlyHere?"Nhận thêm trên đường về":"Chọn điểm cứu tiếp theo");return true;
        }return false;
    }
    private void ReleaseTarget(Trip t,string why)
    {if(t.Target==null)return;d.ReleasePickup(t.Target,why);if(t.Load==0)Shelters.Release(t.Boat.Id);else if(t.Station>=0)Shelters.TryReserve(t.Boat.Id,t.Station,t.Load);t.Target=null;t.PickupElapsed=0;}
    private void Board(Trip t)
    {
        var m=t.Target!;
        if(m.PickupCount<=0||t.FreeSeats<m.PickupCount||m.PickupCount>d.AvailableCount(m.Tin,m)){ReleaseTarget(t,"Không đủ chỗ sau cập nhật");return;}
        int newLoad=t.Load+m.PickupCount;
        var ret=ReturnPath(t.Boat.NutHienTai,t.Boat,newLoad);
        if(!ret.Route.TimThay){ReleaseTarget(t,$"Sau khi đón cần nước ≥ {RequiredDepth(t.Boat,newLoad)} cm nhưng không có đường về trạm; giữ hồ sơ chờ");return;}
        if(t.Load>0&&(t.HasInjured||!WithinDeadline(t,ret.Route.TongPhut))){ReleaseTarget(t,"Không thể đón thêm do tình trạng hoặc giới hạn thời gian");return;}
        if(!Shelters.TryReserve(t.Boat.Id,ret.Station,newLoad)){ReleaseTarget(t,"Trạm không còn đủ chỗ");return;}
        d.Board(m);double allowed=Math.Min(ret.Route.TongPhut+Math.Max(0,MaxExtraMinutes),Math.Max(0,MaxOnboardMinutes));
        // Nếu đường về đã dài hơn giới hạn, không cấm chuyến đầu; không nhận thêm.
        t.Passengers.Add(new(m.Tin,m.PickupCount,d.Now,d.Now.AddMinutes(allowed)));t.Station=ret.Station;t.Target=null;t.PickupElapsed=0;
        Log(t,m.Tin.Id,$"Đón #{m.Tin.Id}: tải {t.Load}/{t.Boat.SucChua}; cần nước ≥ {RequiredDepth(t.Boat,t.Load)} cm");
        if(!d.Graph.LayNut(t.Boat.NutHienTai).LaTramCuuHo)SelectExtra(t,false);
    }
    public void Unload(Trip t)
    {
        if(!trips.Contains(t)||t.State!=Phase.AwaitUnload||t.Edge!=null||t.Target!=null||!d.Graph.LayNut(t.Boat.NutHienTai).LaTramCuuHo)throw new InvalidOperationException("Chưa về trạm an toàn");
        Shelters.Accept(t.Boat.Id,t.Boat.NutHienTai,t.Load);
        foreach(var p in t.Passengers){if(d.Deliver(p.Tin,t.Boat,p.Count))DeliveredGroups++;DeliveredPeople+=p.Count;PersonWaitPickup+=p.Count*(p.PickedAt-p.Tin.ThoiDiem).TotalMinutes;PersonWaitSafety+=p.Count*(d.Now-p.Tin.ThoiDiem).TotalMinutes;if(p.Tin.CoNguoiBiThuong){DeliveredInjuredGroupPeople+=p.Count;InjuredGroupWaitPickup+=p.Count*(p.PickedAt-p.Tin.ThoiDiem).TotalMinutes;}DeliveredBatches++;TotalWaitToPickup+=(p.PickedAt-p.Tin.ThoiDiem).TotalMinutes;TotalWaitToSafety+=(d.Now-p.Tin.ThoiDiem).TotalMinutes;TotalTimeOnboard+=(d.Now-p.PickedAt).TotalMinutes;}
        if(t.Load>0)DeliveredTrips++;t.Passengers.Clear();t.Boat.DangRanh=true;trips.Remove(t);Log(t,0,"Đã trả người, xuồng rảnh tại trạm");
    }
    // Không hủy chuyến đang chở người. Chỉ hủy điểm đón khi đang ở nút, rồi quay trạm.
    public void CancelPickup(Trip t)
    {if(!trips.Contains(t)||(t.Edge!=null&&t.EdgeElapsed>0)||t.Target==null||t.Load>0)throw new InvalidOperationException("Chỉ hủy điểm đón khi xuồng trống và đang tại một nút");t.Edge=null;ReleaseTarget(t,"Hủy điểm đón; xuồng quay trạm");}
    private bool Block(Trip t,string reason){t.State=Phase.Blocked;if(t.Notice!=reason)Log(t,t.Target?.Tin.Id??0,reason);t.Notice=reason;return false;}
    // Chuẩn bị bước tiếp theo tại một nút. Cạnh đang đi được giữ nguyên, không dịch chuyển tức thời.
    private bool Prepare(Trip t,bool autoUnload)
    {
        if(t.Edge!=null&&t.EdgeElapsed<=0)t.Edge=null;
        if(t.Edge!=null){if(!Fuel.CanMove(t.Boat.Id,Remaining(t),t.Load))return Block(t,"Không đủ nhiên liệu hoàn tất cạnh; giữ nguyên hành khách");if(!RescueGraph.DiDuoc(t.Edge,ForLoad(t.Boat,t.Load)))return Block(t, $"Đường đang đi bị chặn/nước nông (cần ≥ {RequiredDepth(t.Boat,t.Load)} cm); đứng tại vị trí hiện tại");t.State=t.Returning?Phase.Return:Phase.Travel;t.Notice="";return true;}
        int here=t.Boat.NutHienTai;
        // Nếu đã đến trạm thay thế và đang chờ trả người, không tự rời trạm.
        if(t.State==Phase.AwaitUnload&&t.Target==null&&d.Graph.LayNut(here).LaTramCuuHo){if(autoUnload||t.Load==0)Unload(t);return false;}
        if(t.Target!=null){var m=t.Target;var route=To(here,m.Tin.NutGiaoId,t.Boat,t.Load);
            if(m.NeedsReview){int count=FeasibleCount(m.Tin,t.Boat,t.Load,m);if(m.ResetPickup||count!=m.PickupCount)t.PickupElapsed=0;d.ResizeReservation(m,count);m.NeedsReview=false;m.ResetPickup=false;}
            (int Station,TuyenDuong Route) back=m.PickupCount>0&&t.FreeSeats>=m.PickupCount?ReturnPath(m.Tin.NutGiaoId,t.Boat,t.Load+m.PickupCount,FuelLedger.Cost(route.TongPhut,t.Load)):(-1,new TuyenDuong());
            if(!route.TimThay||!back.Route.TimThay||m.PickupCount<=0||t.FreeSeats<m.PickupCount||m.PickupCount>d.AvailableCount(m.Tin,m)||(t.Load>0&&!CanAdd(t,m.Tin,m.PickupCount,route,ServiceMinutes-t.PickupElapsed)))
                ReleaseTarget(t,"Điểm đón không còn khả thi với tải hiện tại/sau đón hoặc giới hạn thời gian; trả hồ sơ về hàng chờ");
            else if(!Shelters.TryReserve(t.Boat.Id,back.Station,t.Load+m.PickupCount))ReleaseTarget(t,"Trạm không đủ chỗ tiếp nhận");
            else {t.Route=route;m.Route=route;t.Station=back.Station;t.Notice="";if(here==m.Tin.NutGiaoId){t.State=Phase.Pickup;return true;}}
        }
        if(t.Target==null){var ret=ReturnPath(here,t.Boat,t.Load,0,true);t.Route=ret.Route;
            if(!ret.Route.TimThay)return Block(t, $"Không có đường về trạm đủ độ sâu/chỗ/nhiên liệu với tải {t.Load} người (cần ≥ {RequiredDepth(t.Boat,t.Load)} cm); giữ nguyên người trên xuồng");
            if(!Shelters.TryReserve(t.Boat.Id,ret.Station,t.Load))return Block(t,"Không đủ chỗ tại trạm");t.Station=ret.Station;
            if(here==ret.Station){t.State=Phase.AwaitUnload;t.Notice="";if(autoUnload||t.Load==0)Unload(t);return false;}
            if(SelectExtra(t,true))return Prepare(t,autoUnload);
            t.State=Phase.Return;
        }else t.State=Phase.Travel;
        int next=t.Route.CacNut[1];DoanDuong? best=null;var profile=ForLoad(t.Boat,t.Load);
        foreach(var e in d.Graph.CacDuongKe(here))if(RescueGraph.NutConLai(e,here)==next&&RescueGraph.DiDuoc(e,profile)&&(best==null||d.Graph.TravelMinutes(e,here)<d.Graph.TravelMinutes(best,here)))best=e;
        if(best==null)return Block(t,"Không còn cạnh phù hợp");
        if(!Fuel.CanMove(t.Boat.Id,d.Graph.TravelMinutes(best,here),t.Load))return Block(t,"Không đủ nhiên liệu cho chặng tiếp theo");
        t.Edge=best;t.EdgeTo=next;t.EdgeDuration=d.Graph.TravelMinutes(best,here);t.EdgeElapsed=0;t.Notice="";return true;
    }
    private static double Remaining(Trip t)=>t.Edge!=null?Math.Max(0,t.EdgeDuration-t.EdgeElapsed):Math.Max(0,ServiceMinutes-t.PickupElapsed);
    /// <summary>Tiến đồng hồ chung theo các mốc đến nút/đón xong; các xuồng chạy song song.</summary>
    public void Advance(double minutes,bool autoUnload=true)
    {
        if(!double.IsFinite(minutes)||minutes<0)throw new ArgumentException("Thời gian không hợp lệ");
        double left=minutes;int guard=0;
        while(true){if(++guard>100000)throw new InvalidOperationException("Quá nhiều mốc mô phỏng trong một bước");
            var movable=new List<Trip>();double step=left;
            foreach(var t in trips.ToArray())if(Prepare(t,autoUnload)){movable.Add(t);step=Math.Min(step,Remaining(t));}
            if(movable.Count==0){if(left>0)d.AdvanceTo(d.Now.AddMinutes(left));return;}
            if(step<=1e-8&&left<=1e-8){bool immediate=false;foreach(var t in movable)if(Remaining(t)<=1e-8){immediate=true;break;}if(!immediate)return;}
            if(step>0){d.AdvanceTo(d.Now.AddMinutes(step));left=Math.Max(0,left-step);}
            bool changed=false;
            foreach(var t in movable){if(t.Edge!=null){Fuel.Burn(t.Boat.Id,step,t.Load);t.EdgeElapsed+=step;TotalTravelMinutes+=step;if(Remaining(t)<=1e-8){t.Boat.NutHienTai=t.EdgeTo;t.Edge=null;t.EdgeElapsed=0;changed=true;}}else{t.PickupElapsed+=step;if(Remaining(t)<=1e-8){Board(t);changed=true;}}}
            if(left<=1e-8&&!changed)return;
        }
    }
}
