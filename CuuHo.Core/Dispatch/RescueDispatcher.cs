using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Structures;
using CuuHo.Core.Graph;
using CuuHo.Core.Algorithms;
namespace CuuHo.Core.Dispatch;

public sealed class RescueDispatcher : IDieuPhoi
{
    private readonly CircularQueue<TinCauCuu> inbox=new();
    private readonly ChainedHashTable<string,TinCauCuu> active=new();
    private readonly ChainedHashTable<int,bool> events=new();
    private readonly ChainedHashTable<int,TinCauCuu> byId=new();
    private readonly ChainedHashTable<int,string> reasons=new();
    private readonly ChainedHashTable<(int TinId,int BoatId),int> onboard=new();
    // Tổng tải và tải theo từng xuồng; phần đặt chỗ nằm trong missions.
    private readonly ChainedHashTable<int,int> delivered=new();
    private readonly ChainedHashTable<int,int> carried=new();
    public int DeliveredCount(TinCauCuu t)=>t.TrangThai==TrangThaiTin.DaCuu?t.SoNguoi:delivered.ThuTim(t.Id,out int n)?n:0;
    public int CarriedCount(TinCauCuu t)=>carried.ThuTim(t.Id,out int n)?n:0;
    public int AtSiteCount(TinCauCuu t)=>t.SoNguoi-DeliveredCount(t)-CarriedCount(t);
    public bool CooperativePickup {get; private set;}
    internal void ConfigureCooperation(bool enabled)
    {
        if(enabled==CooperativePickup)return;
        if(missions.Count>0)throw new InvalidOperationException("Không đổi chế độ khi còn nhiệm vụ");
        foreach(var t in records)if(CarriedCount(t)>0)throw new InvalidOperationException("Không đổi chế độ khi còn hành khách");
        CooperativePickup=enabled;Refresh();
    }
    /// <summary>Số người tại điểm đã được đặt chỗ, chưa lên xuồng.</summary>
    public int ReservedCount(TinCauCuu t){int n=0;foreach(var m in missions)if(m.Tin.Id==t.Id)n+=m.PickupCount;return n;}
    public int AvailableCount(TinCauCuu t)=>Math.Max(0,AtSiteCount(t)-ReservedCount(t));
    internal int AvailableCount(TinCauCuu t,Mission? own)=>Math.Max(0,AtSiteCount(t)-ReservedCount(t)+(own?.PickupCount??0));
    private void UpdateState(TinCauCuu t)
    {
        if(DeliveredCount(t)==t.SoNguoi){t.TrangThai=TrangThaiTin.DaCuu;return;}
        bool activeMission=false;foreach(var m in missions)if(m.Tin.Id==t.Id){activeMission=true;break;}
        t.TrangThai=(CooperativePickup&&AvailableCount(t)>0)||(!activeMission&&CarriedCount(t)==0)?TrangThaiTin.ChoXuLy:TrangThaiTin.DaDieuPhoi;
    }
    private MultiStopFleet? attachedFleet;
    private readonly List<TinCauCuu> records=new();
    private readonly List<Mission> missions=new();
    private readonly MaxHeap<TinCauCuu> heap=new(t=>t.Id,(a,b)=>{int c=a.ThoiDiem.CompareTo(b.ThoiDiem);return c!=0?c:a.Id.CompareTo(b.Id);});
    private CircularQueue<TinCauCuu> fifoQueue=new();
    private readonly PriorityCalculator scorer=new();
    private readonly Dijkstra pathfinder=new();
    public RescueGraph Graph {get;}
    public IReadOnlyList<Xuong> Boats {get;}
    public IReadOnlyList<TinCauCuu> Records=>records;
    public IReadOnlyList<Mission> Missions=>missions;
    public AvlTree Journal {get;}=new();
    public SpatialHashGrid Grid {get;}=new();
    public NaiveBayesClassifier AI {get;}
    public DateTime Now {get;private set;}
    public bool Fifo {get;}
    public sealed class Mission
    {
        public TinCauCuu Tin {get;init;}=null!;
        public Xuong Boat {get;init;}=null!;
        public TuyenDuong Route {get;set;}=null!;
        public int PickupCount {get;internal set;} // số ghế đặt trước, không phải tổng hồ sơ
        public bool NeedsReview {get;set;}
        internal bool ResetPickup {get;set;}
        public DateTime Started {get;init;}
    }
    public RescueDispatcher(RescueGraph graph,List<Xuong> boats,NaiveBayesClassifier ai,DateTime now,bool fifo=false)
    {
        Graph=graph;Boats=boats;AI=ai;Now=now;Fifo=fifo;
        var seen=new ChainedHashTable<int,bool>();foreach(var b in boats){_=graph.LayNut(b.NutHienTai);if(b.SucChua<=0||b.MucNuocToiThieuCm<0||!b.DangRanh||seen.ThuTim(b.Id,out _))throw new ArgumentException("Xuồng khởi tạo phải rảnh, ID duy nhất, thông số hợp lệ");seen.GanGiaTri(b.Id,true);}
    }
    public string Reason(int id)=>reasons.ThuTim(id,out var r)?r:"";
    private void Log(int id,string text)=>Journal.Ghi(Now,id,text);
    internal void RecordWaitingReason(int id,string reason)
    {if(Reason(id)!=reason)Log(id,reason);reasons.GanGiaTri(id,reason);}
    public void AdvanceTo(DateTime now){if(now<Now)throw new ArgumentException("Không lùi đồng hồ");Now=now;Refresh();}
    private static double HeapPriority(TinCauCuu t)=>((int)PriorityCalculator.Level(t))*1000+t.DiemUuTien;
    private void Refresh()
    {
        var data=new List<(TinCauCuu,double)>();fifoQueue=new();
        foreach(var t in records)if(t.TrangThai==TrangThaiTin.ChoXuLy){t.DiemUuTien=scorer.TinhDiem(t,Now);if(Fifo)fifoQueue.Them(t);else data.Add((t,HeapPriority(t)));}
        heap.Build(data);
    }
    private bool Pop(out TinCauCuu tin,out double p){if(Fifo){p=0;return fifoQueue.ThuLay(out tin);}return heap.ThuLay(out tin,out p);}
    public List<TinCauCuu> Waiting()
    {
        Refresh();var result=new List<TinCauCuu>();while(Pop(out var t,out _))result.Add(t);Refresh();return result;
    }
    public void TiepNhan(TinCauCuu tin)
    {
        if(events.ThuTim(tin.Id,out _))return; // Mã sự kiện đã tiếp nhận: bỏ phát lại.
        if(tin.Id<0||tin.SoNguoi<=0||tin.MucNuocCm<0||!double.IsFinite(tin.X)||!double.IsFinite(tin.Y)||Math.Abs(tin.X)>1e12||Math.Abs(tin.Y)>1e12||tin.ThoiDiem>Now)throw new ArgumentException("Tin không hợp lệ");
        _=Graph.LayNut(tin.NutGiaoId);string phone=tin.SoDienThoai.Trim().Replace(" ","").Replace("-","");
        if(phone.Length==0)throw new ArgumentException("Thiếu số điện thoại giả lập");foreach(char c in phone)if(c<'0'||c>'9')throw new ArgumentException("SĐT chỉ chứa chữ số");
        var copy=new TinCauCuu{Id=tin.Id,SoDienThoai=phone,NutGiaoId=tin.NutGiaoId,X=tin.X,Y=tin.Y,SoNguoi=tin.SoNguoi,CoTreEm=tin.CoTreEm,CoNguoiGia=tin.CoNguoiGia,CoNguoiBiThuong=tin.CoNguoiBiThuong,MucNuocCm=tin.MucNuocCm,ThoiDiem=tin.ThoiDiem,NoiDung=tin.NoiDung};
        // Sau khi đã bắt đầu cứu từng phần, không đổi tổng nhóm hoặc điểm đón.
        if(active.ThuTim(phone,out var partial)&&DeliveredCount(partial)>0&&
            (partial.SoNguoi!=copy.SoNguoi||partial.NutGiaoId!=copy.NutGiaoId))
            throw new InvalidOperationException("Hồ sơ đã cứu một phần: giữ nguyên tổng số người và điểm đón; chỉ cập nhật tình trạng.");
        // Người đã lên xuồng không thể thay đổi số ghế hoặc vị trí đón bằng tin cập nhật.
        if(active.ThuTim(phone,out var loaded)&&(CarriedCount(loaded)>0||(CooperativePickup&&ReservedCount(loaded)>0)))
        {
            if(loaded.SoNguoi!=copy.SoNguoi||loaded.NutGiaoId!=copy.NutGiaoId)
                throw new InvalidOperationException("Hồ sơ đang trên xuồng: không đổi số người hoặc điểm đón; cần xử lý riêng.");
            loaded.CoNguoiBiThuong|=copy.CoNguoiBiThuong;loaded.CoTreEm=copy.CoTreEm;loaded.CoNguoiGia=copy.CoNguoiGia;loaded.NoiDung=copy.NoiDung;loaded.MucNuocCm=copy.MucNuocCm;
            loaded.NhanAI=AI.DuDoan(loaded.NoiDung);loaded.DiemUuTien=scorer.TinhDiem(loaded,Now);events.GanGiaTri(copy.Id,true);Log(loaded.Id,"Cập nhật thông tin người đang trên xuồng");return;
        }
        inbox.Them(copy);
        while(inbox.ThuLay(out var next))
        {
            events.GanGiaTri(next.Id,true);
            if(active.ThuTim(next.SoDienThoai,out var old))
            {
                // Giữ mã hồ sơ và thời điểm đầu; cập nhật toàn bộ snapshot mới.
                bool changedPickup=old.NutGiaoId!=next.NutGiaoId||old.SoNguoi!=next.SoNguoi;
                Grid.Xoa(old.Id);old.NutGiaoId=next.NutGiaoId;old.X=next.X;old.Y=next.Y;old.SoNguoi=next.SoNguoi;old.CoTreEm=next.CoTreEm;old.CoNguoiGia=next.CoNguoiGia;old.CoNguoiBiThuong=next.CoNguoiBiThuong;old.MucNuocCm=next.MucNuocCm;old.NoiDung=next.NoiDung;
                old.NhanAI=AI.DuDoan(old.NoiDung);old.DiemUuTien=scorer.TinhDiem(old,Now);if(!Fifo&&old.TrangThai==TrangThaiTin.ChoXuLy)heap.Them(old,HeapPriority(old));Grid.Them(old);reasons.Xoa(old.Id);Log(old.Id,$"Cập nhật từ sự kiện {next.Id}");
                foreach(var m in missions)if(m.Tin.Id==old.Id){
                    // Chỉ nhánh không có người trên xuồng và không có đặt chỗ phối hợp mới cho đổi tổng.
                    if(m.PickupCount>AtSiteCount(old)){m.PickupCount=AtSiteCount(old);attachedFleet?.TrimBooking(m);}
                    m.NeedsReview=true;m.ResetPickup|=changedPickup;Log(old.Id,"Nhiệm vụ cần rà soát sau cập nhật");
                }
            }
            else
            {
                next.NhanAI=AI.DuDoan(next.NoiDung);next.TrangThai=TrangThaiTin.ChoXuLy;next.DiemUuTien=scorer.TinhDiem(next,Now);records.Add(next);if(!Fifo)heap.Them(next,HeapPriority(next));active.GanGiaTri(next.SoDienThoai,next);byId.GanGiaTri(next.Id,next);Grid.Them(next);Log(next.Id,"Tiếp nhận");
            }
        }
        if(Fifo)Refresh();
    }
    internal void AttachFleet(MultiStopFleet fleet){if(attachedFleet!=null||missions.Count>0)throw new InvalidOperationException("Phiên đã có bộ điều phối");attachedFleet=fleet;}
    internal int RecordedDelivered(TinCauCuu t)=>delivered.ThuTim(t.Id,out int n)?n:0;
    internal ((int TinId,int BoatId) Key,int Value)[][] OnboardSnapshot()=>onboard.Snapshot();
    private void RequireLegacy(){if(attachedFleet!=null)throw new InvalidOperationException("Phiên đa điểm: thao tác qua MultiStopFleet");}
    public bool DieuPhoiTiepTheo(out TinCauCuu tin,out Xuong xuong,out TuyenDuong tuyen)
    {RequireLegacy();return DispatchWithReturn(out tin,out xuong,out tuyen,null);}
    internal bool DispatchWithReturn(out TinCauCuu tin,out Xuong xuong,out TuyenDuong tuyen,Func<Xuong,TinCauCuu,bool>? canReturn,Func<Xuong,TinCauCuu,int>? pickupFor=null)
    {
        tin=null!;xuong=null!;tuyen=null!;Refresh();var deferred=new List<(TinCauCuu,double)>();
        try
        {
            while(Pop(out var t,out double p))
            {
                // Đưa vào danh sách hoãn trước khi xử lý, để lỗi không làm mất tin.
                deferred.Add((t,p));bool free=false,capacity=false,outbound=false;Xuong? chosen=null;TuyenDuong? best=null;int chosenCount=0;int remaining=AvailableCount(t);
                foreach(var b in Boats)
                {
                    if(!b.DangRanh)continue;free=true;if(b.SucChua<(pickupFor==null?remaining:1))continue;capacity=true;
                    var route=pathfinder.TimDuong(Graph,b.NutHienTai,t.NutGiaoId,b);if(!route.TimThay)continue;outbound=true;if(canReturn!=null&&!canReturn(b,t))continue;
                    int count=pickupFor==null?remaining:pickupFor(b,t);if(count<=0||count>remaining||count>b.SucChua)continue;
                    if(best==null||count>chosenCount||(count==chosenCount&&(route.TongPhut<best.TongPhut||(route.TongPhut==best.TongPhut&&b.Id<chosen!.Id)))){best=route;chosen=b;chosenCount=count;}
                }
                if(chosen==null||best==null)
                {
                    // Phiên đa điểm dùng đúng chẩn đoán của Fleet; giữ lý do cũ cho API legacy.
                    string reason=attachedFleet?.ExplainWaiting(t)??(!free?"Không có xuồng rảnh":!capacity?"Không có xuồng đủ chỗ":outbound?"Có đường đi nhưng không đủ điều kiện đường về, chỗ trạm, nhiên liệu hoặc tình trạng xuồng":"Không có đường đi phù hợp");
                    RecordWaitingReason(t.Id,reason);continue;
                }
                chosen.DangRanh=false;missions.Add(new Mission{Tin=t,Boat=chosen,Route=best,Started=Now,PickupCount=chosenCount});UpdateState(t);reasons.Xoa(t.Id);Log(t.Id,$"Phân công xuồng {chosen.Id}, ETA {best.TongPhut} phút, dự kiến đón {chosenCount}/{remaining} người");tin=t;xuong=chosen;tuyen=best;return true;
            }
            return false;
        }
        finally {if(Fifo)Refresh();else foreach(var d in deferred)if(d.Item1.TrangThai==TrangThaiTin.ChoXuLy)heap.Them(d.Item1,d.Item2);}
    }
    // Các thao tác nội bộ cho chuyến đa điểm: xuồng luôn bận tới khi trả khách.
    internal Mission ReserveInitial(TinCauCuu t,Xuong b,TuyenDuong route,int count)
    {
        if(!b.DangRanh||!route.TimThay||count>b.SucChua)throw new InvalidOperationException("Xuồng hoặc tuyến không hợp lệ");
        var m=Reserve(t,b,route,count);b.DangRanh=false;return m;
    }
    internal Mission ReserveExtra(TinCauCuu t,Xuong b,TuyenDuong route,int count)
    {
        if(b.DangRanh)throw new InvalidOperationException("Xuồng chưa có chuyến");
        return Reserve(t,b,route,count);
    }
    private Mission Reserve(TinCauCuu t,Xuong b,TuyenDuong route,int count)
    {
        if(t.TrangThai!=TrangThaiTin.ChoXuLy||count<=0||count>AvailableCount(t))throw new InvalidOperationException("Không thể giữ hồ sơ");
        var m=new Mission{Tin=t,Boat=b,Route=route,Started=Now,PickupCount=count};missions.Add(m);UpdateState(t);reasons.Xoa(t.Id);Log(t.Id,$"Xuồng {b.Id} đặt chỗ cho {count} người; ETA {route.TongPhut} phút");Refresh();return m;
    }
    internal void ResizeReservation(Mission m,int count)
    {
        if(!missions.Contains(m)||count<0||count>AvailableCount(m.Tin,m))throw new InvalidOperationException("Đặt chỗ vượt số người còn lại");
        m.PickupCount=count;UpdateState(m.Tin);Refresh();
    }
    internal void ReleasePickup(Mission m,string why)
    {
        if(!missions.Remove(m))throw new InvalidOperationException("Nhiệm vụ không còn tồn tại");
        UpdateState(m.Tin);reasons.GanGiaTri(m.Tin.Id,why);Log(m.Tin.Id,why);Refresh();
    }
    internal void Board(Mission m)
    {
        if(m.Boat.NutHienTai!=m.Tin.NutGiaoId||m.PickupCount<=0||m.PickupCount>AvailableCount(m.Tin,m)||!missions.Remove(m))throw new InvalidOperationException("Chưa tới điểm đón hoặc đặt chỗ không hợp lệ");
        var key=(m.Tin.Id,m.Boat.Id);onboard.ThuTim(key,out int prior);onboard.GanGiaTri(key,checked(prior+m.PickupCount));
        carried.GanGiaTri(m.Tin.Id,checked(CarriedCount(m.Tin)+m.PickupCount));UpdateState(m.Tin);
        if(AtSiteCount(m.Tin)==0)Grid.Xoa(m.Tin.Id);Log(m.Tin.Id,$"Đã đón {m.PickupCount} người lên xuồng {m.Boat.Id}; còn {AtSiteCount(m.Tin)} tại điểm đón");Refresh();
    }
    public bool IsOnboard(int id)=>byId.ThuTim(id,out var t)&&CarriedCount(t)>0;
    internal bool Deliver(TinCauCuu t,Xuong b,int n)
    {
        var key=(t.Id,b.Id);
        if(!Graph.LayNut(b.NutHienTai).LaTramCuuHo||!onboard.ThuTim(key,out int ownerCount)||n<=0||n>ownerCount)throw new InvalidOperationException("Chỉ trả đúng người của xuồng tại trạm");
        int total=checked(DeliveredCount(t)+n),remaining=CarriedCount(t)-n;
        if(remaining<0||total>t.SoNguoi)throw new InvalidOperationException("Sai số người trả tại trạm");
        if(ownerCount==n)onboard.Xoa(key);else onboard.GanGiaTri(key,ownerCount-n);
        if(remaining==0)carried.Xoa(t.Id);else carried.GanGiaTri(t.Id,remaining);delivered.GanGiaTri(t.Id,total);
        bool done=total==t.SoNguoi;UpdateState(t);
        if(done){active.Xoa(t.SoDienThoai);Grid.Xoa(t.Id);}
        else if(AtSiteCount(t)>0){Grid.Xoa(t.Id);Grid.Them(t);}
        Log(t.Id,$"Đã đưa {n} người về trạm {b.NutHienTai}; tổng an toàn {total}/{t.SoNguoi}");Refresh();return done;
    }
    // Tất cả thay đổi bản đồ đi qua bộ điều phối để giữ trạng thái đồng bộ.
    private void MapChanged(string message)
    {
        foreach(var t in records)if(t.TrangThai==TrangThaiTin.ChoXuLy)reasons.Xoa(t.Id);
        foreach(var m in missions){m.NeedsReview=true;Log(m.Tin.Id,"Bản đồ thay đổi; cần rà soát tuyến");}
        Log(0,message);
    }
    private static void ValidateMapNode(string name,double x,double y)
    {
        if(string.IsNullOrWhiteSpace(name)||!double.IsFinite(x)||!double.IsFinite(y)||Math.Abs(x)>1e12||Math.Abs(y)>1e12)throw new ArgumentException("Tên và tọa độ khu vực không hợp lệ");
    }
    public void ThemNutBanDo(string ten,double x,double y,bool laTram)
    {
        ValidateMapNode(ten,x,y);int id=Graph.SoNut;
        Graph.ThemNut(new NutGiao{Id=id,Ten=ten.Trim(),X=x,Y=y,LaTramCuuHo=laTram});MapChanged($"Thêm khu vực {id}");
    }
    public void CapNhatNutBanDo(int id,string ten,double x,double y,bool laTram)
    {
        ValidateMapNode(ten,x,y);var n=Graph.LayNut(id);
        if(n.LaTramCuuHo&&!laTram&&attachedFleet!=null&&attachedFleet.StationInUse(id))throw new InvalidOperationException("Không thể bỏ trạm đang có người, đặt chỗ hoặc chuyến tới");
        double dx=x-n.X,dy=y-n.Y;
        // Dời các hồ sơ chưa cứu cùng độ lệch với nút. Kiểm tra trước khi sửa.
        if(dx!=0||dy!=0)foreach(var t in records)if(t.NutGiaoId==id&&t.TrangThai!=TrangThaiTin.DaCuu)
            if(!double.IsFinite(t.X+dx)||!double.IsFinite(t.Y+dy)||Math.Abs(t.X+dx)>1e12||Math.Abs(t.Y+dy)>1e12)throw new ArgumentException("Tọa độ hồ sơ sau khi dời vượt giới hạn");
        Graph.CapNhatNut(id,ten,x,y,laTram);
        if(dx!=0||dy!=0)foreach(var t in records)if(t.NutGiaoId==id&&t.TrangThai!=TrangThaiTin.DaCuu)
        {Grid.Xoa(t.Id);t.X+=dx;t.Y+=dy;if(AtSiteCount(t)>0)Grid.Them(t);}
        MapChanged($"Cập nhật khu vực {id}");
    }
    public void ThemDuongBanDo(int tu,int den,double phut,int water,bool blocked)
    {
        int id=0;foreach(var r in Graph.Roads)if(r.Id>id)id=r.Id;
        // Tránh cạnh trùng từ giao diện; cập nhật cạnh hiện có thay vì tạo bản sao.
        foreach(var r in Graph.Roads)if((r.TuNut==tu&&r.DenNut==den)||(r.TuNut==den&&r.DenNut==tu))throw new ArgumentException("Hai khu đã có đường nối. Hãy sửa đường hiện có.");
        id=checked(id+1);Graph.ThemDuong(new DoanDuong{Id=id,TuNut=tu,DenNut=den,ThoiGianPhut=phut,MucNuocCm=water,BiChan=blocked});MapChanged($"Thêm đường {id}");
    }
    public void CapNhatThongTinDuongBanDo(int id,double phut,int water,bool blocked)
    {Graph.CapNhatThongTinDuong(id,phut,water,blocked);MapChanged($"Cập nhật đường {id}");}
    public void CapNhatDuong(int id,int water,bool blocked)
    {Graph.CapNhatDuong(id,water,blocked);MapChanged($"Cập nhật đường {id}");}
    public void CapNhatMucNuocTin(int id,int water)
    {
        if(water<0||!byId.ThuTim(id,out var t)||t.TrangThai==TrangThaiTin.DaCuu)throw new ArgumentException("Tin/mức nước sai");t.MucNuocCm=water;t.DiemUuTien=scorer.TinhDiem(t,Now);Log(id,"Cập nhật mức nước tại tin");Refresh();
    }
    public void RefreshAI(){foreach(var t in records)if(t.TrangThai!=TrangThaiTin.DaCuu){t.NhanAI=AI.DuDoan(t.NoiDung);t.DiemUuTien=scorer.TinhDiem(t,Now);}Refresh();}
    private int FindIndex(int tinId,int boatId){for(int i=0;i<missions.Count;i++)if(missions[i].Tin.Id==tinId&&missions[i].Boat.Id==boatId)return i;throw new InvalidOperationException("Không tìm được cặp nhiệm vụ");}
    public void Review(int tinId,int boatId)
    {
        RequireLegacy();int index=FindIndex(tinId,boatId);var m=missions[index];var r=pathfinder.TimDuong(Graph,m.Boat.NutHienTai,m.Tin.NutGiaoId,m.Boat);if(!r.TimThay||m.Boat.SucChua<m.Tin.SoNguoi)throw new InvalidOperationException("Không còn khả thi, hãy hủy và phân công lại");m.Route=r;m.NeedsReview=false;Log(tinId,"Đã rà soát nhiệm vụ");
    }
    public void Cancel(int tinId,int boatId){RequireLegacy();int index=FindIndex(tinId,boatId);var m=missions[index];m.Tin.TrangThai=TrangThaiTin.ChoXuLy;m.Boat.DangRanh=true;missions.RemoveAt(index);Log(tinId,"Hủy phân công, xuồng ở nút xuất phát mô phỏng");Refresh();}
    public void HoanThanh(int tinId,int xuongId)
    {
        RequireLegacy();int index=FindIndex(tinId,xuongId);var m=missions[index];if(m.NeedsReview)throw new InvalidOperationException("Cần rà soát nhiệm vụ trước khi hoàn thành");
        m.Tin.TrangThai=TrangThaiTin.DaCuu;m.Boat.DangRanh=true;m.Boat.NutHienTai=m.Tin.NutGiaoId;active.Xoa(m.Tin.SoDienThoai);Grid.Xoa(tinId);missions.RemoveAt(index);Log(tinId,"Xác nhận đã cứu");
    }
}
