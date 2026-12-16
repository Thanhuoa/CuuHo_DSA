using System.IO.Compression;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Dispatch;
using CuuHo.Core.Graph;
using CuuHo.Core.Algorithms;
using CuuHo.Core.Data;

namespace CuuHo.Web.Components.Pages;

public partial class Home : IAsyncDisposable
{
    [Inject] private IJSRuntime JS { get; set; } = default!;
    private Scenario scenario = null!;
    private RescueDispatcher D => scenario.Dispatcher;
    private MultiStopFleet fleet=null!;
    private FloodTimeline timeline=null!;
    private bool partialPickup=true, cooperativePickup=false, optimizeFleet=false;
    private string eventKind="road",eventPhone="0000000888",eventText="Nước dâng nhanh cần cứu ngay";
    private int eventRoad=1,eventDepth=40,eventNode=1,eventPeople=2,eventTinId=1;
    private double eventDelay=5;
    private bool eventBlocked,eventInjured;
    private IReadOnlyList<MultiStopFleet.Trip> tracks=>fleet.Trips;
    private bool multiStop=true, pickupOnReturn=true, autoDispatch=false;
    private int extraMinutes=15, onboardMinutes=60;
    private readonly string[] pages = ["Tổng quan", "Tin cầu cứu", "Điều phối xuồng", "Cập nhật bản đồ", "Cô lập & tìm gần", "Hàng cứu trợ", "Nhật ký & AI", "Lịch sự kiện lũ", "Phòng thuật toán", "Sinh kịch bản", "Trạm & tài nguyên", "Môi trường lũ", "Nhiên liệu & xuồng", "Trung tâm cảnh báo", "Phòng thực nghiệm", "Phát lại mô phỏng", "Phòng cấu trúc dữ liệu"];
    private int diagnosticTin=-1;
    private string diagnosticTime="Chưa kiểm tra";
    private List<MultiStopFleet.DispatchExplanation> diagnosticRows=new();
    private void Diagnose()=>Act(()=>{
        var tin=D.Records.FirstOrDefault(t=>t.Id==diagnosticTin)??throw new ArgumentException("Chọn hồ sơ");
        diagnosticRows.Clear();foreach(var b in D.Boats)diagnosticRows.Add(fleet.Explain(tin,b));
        diagnosticTime=D.Now.AddHours(7).ToString("HH:mm:ss")+" · hồ sơ #"+tin.Id;
    });
    private int fuelBoat;
    private double fuelCapacity=100,fuelRemaining=100,fuelReserve=15;
    private bool fuelMaintenance,fuelEnabled;
    private void SelectFuel(int id){fuelBoat=id;var t=fleet.Fuel.Get(id);fuelCapacity=t.Capacity;fuelRemaining=t.Remaining;fuelReserve=t.Reserve;fuelMaintenance=t.Maintenance;}
    private void SaveFuel()=>Act(()=>{if(running||tracks.Count>0)throw new InvalidOperationException("Chỉ cấu hình khi không có chuyến đang hoạt động");var b=D.Boats.FirstOrDefault(x=>x.Id==fuelBoat)??throw new ArgumentException("Chọn xuồng");if(!D.Graph.LayNut(b.NutHienTai).LaTramCuuHo)throw new InvalidOperationException("Xuồng phải ở trạm");fleet.Fuel.Configure(b.Id,fuelCapacity,fuelRemaining,fuelReserve,fuelMaintenance);D.Journal.Ghi(D.Now,0,$"Cấu hình nhiên liệu xuồng {b.Id}");},"Đã cập nhật xuồng.");
    private void ApplyFuelMode()=>Act(()=>{if(running||tracks.Count>0)throw new InvalidOperationException("Chỉ đổi chế độ khi không có chuyến");fleet.Fuel.Enabled=fuelEnabled;},"Đã áp dụng chế độ nhiên liệu.");
    private RegionalFlood? region;
    private double zoneX1=0,zoneY1=0,zoneX2=500,zoneY2=500,flowX=0,flowY=0,zoneDelay=10;
    private int zoneReference=100,zoneLevel=100;
    private void CreateRegion()=>Act(()=>{if(region!=null)throw new InvalidOperationException("Đã tạo vùng; khôi phục mẫu để đổi phạm vi");region=new RegionalFlood(D,zoneX1,zoneY1,zoneX2,zoneY2,zoneReference);zoneLevel=zoneReference;},"Đã ghi nhận cao độ nền giả lập.");
    private void ApplyRegion()=>Act(()=>{(region??throw new InvalidOperationException("Tạo vùng trước")).Apply(zoneLevel);timeline.Advance(0,autoComplete,autoDispatch);},"Đã cập nhật độ sâu trong vùng.");
    private void ScheduleRegion()=>Act(()=>timeline.ScheduleRegion(zoneDelay,region??throw new InvalidOperationException("Tạo vùng trước"),zoneLevel),"Đã hẹn mực nước vùng.");
    private void ApplyFlow()=>Act(()=>{D.Graph.SetCurrent(flowX,flowY);D.Journal.Ghi(D.Now,0,$"Dòng tương đối: {flowX}, {flowY}");timeline.Advance(0,autoComplete,autoDispatch);},"Đã cập nhật trọng số theo hướng cho các chặng mới.");
    private int shelterNode, shelterCapacity=20, shelterWater=100, shelterFood=100, shelterMedical=20, leaveCount=1, issueWater=1, issueFood=1, issueMedical=0;
    private IEnumerable<NutGiao> StationNodes=>Enumerable.Range(0,D.Graph.SoNut).Select(D.Graph.LayNut).Where(n=>n.LaTramCuuHo);
    private void CheckStation(){if(shelterNode<0||shelterNode>=D.Graph.SoNut||!D.Graph.LayNut(shelterNode).LaTramCuuHo)throw new ArgumentException("Chọn trạm cứu hộ hợp lệ");}
    private void SelectShelter(int id){shelterNode=id;var s=fleet.Shelters.Get(id);shelterCapacity=s.Capacity==int.MaxValue?20:s.Capacity;shelterWater=s.Water;shelterFood=s.Food;shelterMedical=s.Medical;}
    private void SaveShelter()=>Act(()=>{CheckStation();fleet.Shelters.Configure(shelterNode,shelterCapacity,shelterWater,shelterFood,shelterMedical);D.Journal.Ghi(D.Now,0,$"Cập nhật trạm {shelterNode}: sức chứa {shelterCapacity}");},"Đã cập nhật sức chứa và tồn kho trạm.");
    private void DepartShelter()=>Act(()=>{CheckStation();fleet.Shelters.Depart(shelterNode,leaveCount);D.Journal.Ghi(D.Now,0,$"Trạm {shelterNode}: {leaveCount} người rời trạm");},"Đã giải phóng chỗ tại trạm; số người đã cứu không đổi.");
    private void IssueShelter()=>Act(()=>{CheckStation();fleet.Shelters.Issue(shelterNode,issueWater,issueFood,issueMedical);SelectShelter(shelterNode);D.Journal.Ghi(D.Now,0,$"Trạm {shelterNode}: cấp {issueWater} nước, {issueFood} suất ăn, {issueMedical} bộ sơ cứu");},"Đã cấp tài nguyên.");
    private int probeBoat, probeFrom, probeTarget, probeLoad, probePickup=4;
    private string probeResult="";
    private int page, nextId, speed=3, threshold=15, appliedThreshold=15, capacity=5, waterTinId, newTinWater=80;
    private string sampleChoice="dense", activeSample="20 điểm";
    private bool wideMap=true, showRoadLabels=false;
    private int mapZoom=100;
    private double MapWidth=>D.Graph.SoNut>40?1600:D.Graph.SoNut>10?1000:600;
    private double MapHeight=>D.Graph.SoNut>40?1400:D.Graph.SoNut>10?700:340;
    private bool terrain=true, showNames=true, showBoats=true, showRoutes=true, showHazards=true;
    private int selectedNode=0, traceFrom=0,traceTo=0,traceBoat,traceLoad,traceIndex;
    private Dijkstra.TraceResult? trace;
    private string traceInfo="";
    private string[] traceNames=[];
    private int genNodes=50,genBoats=10,genRequests=100,genBlocked=20,genSeed=42;
    private bool genConfirm;
    private (double X,double Y)[] positions=[];
    private int[] pendingAt=[],savedAt=[],waterAt=[];
    private int[] aboardAt=[];
    private bool running, autoComplete=true, importing, disposed, resetConfirm, error;
    private IReadOnlyList<string> integrityErrors=Array.Empty<string>();
    private void AuditIntegrity(){integrityErrors=fleet.CheckIntegrity();if(integrityErrors.Count>0){running=false;throw new InvalidOperationException("Sai bất biến: "+integrityErrors[0]);}}
    private string message="", phone="0000000099", content="", nodeName="Khu G";
    private int requestNode=1, people=3, water=80, editNode=-1, editRoad=-1, from=4, to=5, roadWater=60;
    private double nodeX=500,nodeY=200, roadMinutes=5, searchX=200,searchY=0,radius=150;
    private bool children, elderly, injured, station, blocked;
    private List<TinCauCuu> waiting=[], nearby=[];
    private List<int> isolated=[];
    private List<HangCuuTro> selected=[];
    private List<string> logs=[];
    private int[,]? matrix;
    private DateTime logFrom,logTo, appliedLogFrom, appliedLogTo;
    private readonly CancellationTokenSource stop=new();
    private Task? loop;
    protected override async Task OnInitializedAsync()
    {
        await LoadUserAsync();
        LoadSample();
        loop=RunClock();
    }
    private void Load(Scenario value)
    {
        defenseDemo=false;demoConfirm=false;history=new(); importedReplay=null; scenario=value; diagnosticRows.Clear();diagnosticTin=-1;diagnosticTime="Chưa kiểm tra"; region=null;flowX=flowY=0; cooperativePickup=false;optimizeFleet=false;fleet=new MultiStopFleet(D); timeline=new FloodTimeline(D,fleet); fuelEnabled=false;SelectFuel(D.Boats.FirstOrDefault()?.Id??-1); shelterNode=StationNodes.FirstOrDefault()?.Id??-1;shelterCapacity=20;shelterWater=100;shelterFood=100;shelterMedical=20; running=false; nextId=1;
        foreach(var e in scenario.Events) nextId=Math.Max(nextId,checked(e.Id+1));
        requestNode=Math.Min(1,Math.Max(0,D.Graph.SoNut-1)); from=0;to=Math.Min(1,Math.Max(0,D.Graph.SoNut-1));
        editNode=editRoad=-1; probeBoat=D.Boats.FirstOrDefault()?.Id??-1;probeFrom=D.Boats.FirstOrDefault()?.NutHienTai??0;probeTarget=Math.Min(2,Math.Max(0,D.Graph.SoNut-1));probeLoad=0;probePickup=Math.Min(4,D.Boats.FirstOrDefault()?.SucChua??0);probeResult=""; nearby.Clear(); selected.Clear(); matrix=null;
        selectedNode=0;trace=null;traceInfo="";traceNames=[];traceIndex=0;traceFrom=0;traceTo=Math.Max(0,D.Graph.SoNut-1);traceBoat=D.Boats.FirstOrDefault()?.Id??-1;traceLoad=0;genConfirm=false;
        eventRoad=D.Graph.Roads.FirstOrDefault()?.Id??0;eventNode=requestNode;eventTinId=D.Records.FirstOrDefault()?.Id??0;eventDelay=5;eventBlocked=false;eventDepth=40;logFrom=appliedLogFrom=D.Now.Date; logTo=appliedLogTo=D.Now.Date.AddDays(1); threshold=appliedThreshold=15; waterTinId=D.Records.FirstOrDefault()?.Id??0; Refresh();
    }
    private void Refresh()
    {
        AuditIntegrity();
        RefreshMap();
        waiting=D.Waiting(); nearby.RemoveAll(t=>D.AtSiteCount(t)==0); isolated=new MultiSourceBfs().TimNutCoLap(D.Graph,new Xuong{MucNuocToiThieuCm=appliedThreshold});
        logs=D.Journal.TraCuu(appliedLogFrom,appliedLogTo); CaptureReplay();
    }
    private void Act(Action action,string ok="")
    {
        if(importing)return;
        try {action(); Refresh();if(ok.Length>0){error=false;message=ok;}}
        catch(Exception ex){running=false;error=true;message=ex.Message;integrityErrors=fleet.CheckIntegrity();}
    }
    private void LoadSample()
    {
        string folder=Path.Combine(AppContext.BaseDirectory,"Data");
        bool dense=sampleChoice=="dense";
        bool multi=sampleChoice=="multi";
        bool loadDepth=sampleChoice=="depth";
        bool dynamicDemo=sampleChoice=="dynamic", partialDemo=sampleChoice=="partial", shelterDemo=sampleChoice=="shelter", coopDemo=sampleChoice=="coop"||shelterDemo, assignDemo=sampleChoice=="assign";
        Load(Scenario.Load(dense?Path.Combine(folder,"Dense20"):multi?Path.Combine(folder,"MultiStop"):loadDepth||dynamicDemo?Path.Combine(folder,"LoadDepth"):partialDemo?Path.Combine(folder,"PartialPickup"):coopDemo?Path.Combine(folder,"Cooperative"):assignDemo?Path.Combine(folder,"Assignment"):folder));
        if(shelterDemo){fleet.Shelters.Configure(0,10,100,100,20);SelectShelter(0);}
        activeSample=shelterDemo?"Trạm giới hạn – 18 người / 10 chỗ":dense?"20 điểm":multi?"Đa điểm – 4 nút":loadDepth?"Độ sâu theo tải – 4 nút":dynamicDemo?"Lũ biến động – 4 nút":partialDemo?"Cứu nhiều lượt – 13 người":coopDemo?"Phối hợp – 18 người":assignDemo?"So sánh phân công":"6 điểm"; wideMap=dense; showRoadLabels=!dense; mapZoom=100;
        partialPickup=dense||partialDemo||coopDemo;cooperativePickup=coopDemo;optimizeFleet=coopDemo;
        multiStop=true;pickupOnReturn=true;extraMinutes=15;onboardMinutes=60;autoComplete=true;autoDispatch=false;
        if(multi||loadDepth)extraMinutes=25;
        if(assignDemo){multiStop=false;pickupOnReturn=false;}
        if(partialDemo||coopDemo){multiStop=false;pickupOnReturn=false;autoDispatch=true;}
        if(dynamicDemo){
            // C đóng đường về khi xuồng đã đón 4 người; mở lại sau 7 phút.
            multiStop=false;pickupOnReturn=false;autoDispatch=true;
            timeline.ScheduleRoad(21,3,37,false);timeline.ScheduleRoad(28,3,50,false);
            timeline.ScheduleRoad(38,4,50,false);timeline.ScheduleRoad(50,1,40,false);
            var n=D.Graph.LayNut(1);timeline.ScheduleRequest(12,new TinCauCuu{Id=nextId++,SoDienThoai="0000000777",NutGiaoId=n.Id,X=n.X,Y=n.Y,SoNguoi=1,MucNuocCm=80,NoiDung="Cần hỗ trợ sơ tán"});
        }
        ConfigureFleet();Refresh();
    }
    private void Reset(){Act(()=>{LoadSample();resetConfirm=false;},"Đã nạp kịch bản mẫu được chọn.");}
    private void Submit(){Act(()=>{
        var n=D.Graph.LayNut(requestNode);
        D.TiepNhan(new TinCauCuu{Id=nextId,SoDienThoai=phone,NutGiaoId=n.Id,X=n.X,Y=n.Y,SoNguoi=people,CoTreEm=children,CoNguoiGia=elderly,CoNguoiBiThuong=injured,MucNuocCm=water,NoiDung=content,ThoiDiem=D.Now});
        nextId=checked(nextId+1);
    },"Đã tiếp nhận hoặc cập nhật hồ sơ trùng.");}
    private void ConfigureFleet(){fleet.CooperativePickup=cooperativePickup;fleet.OptimizeFleet=optimizeFleet;fleet.AllowPartialPickup=partialPickup;fleet.AllowDetour=multiStop;fleet.PickOnReturn=pickupOnReturn;fleet.MaxExtraMinutes=Math.Clamp(extraMinutes,0,120);fleet.MaxOnboardMinutes=Math.Clamp(onboardMinutes,10,240);}
    private void Dispatch(bool all)=>Act(()=>{ConfigureFleet();fleet.Dispatch(all);fleet.Advance(0,autoComplete);},"Đã xét điều phối; xem lý do hồ sơ còn chờ.");
    private void Review()=>Act(()=>{ConfigureFleet();fleet.Advance(0,autoComplete);},"Đã rà soát tại các nút; nếu đang giữa đường bị chặn, cần mở lại đường để tiếp tục.");
    private void Cancel(MultiStopFleet.Trip t)=>Act(()=>{fleet.CancelPickup(t);fleet.Advance(0,autoComplete);},"Đã trả hồ sơ về hàng chờ; xuồng quay trạm.");
    private void Complete(MultiStopFleet.Trip t)=>Act(()=>fleet.Unload(t),"Đã đưa người xuống trạm an toàn.");
    private bool Ready(MultiStopFleet.Trip t)=>t.State==MultiStopFleet.Phase.AwaitUnload;
    private int LoadOf(Xuong b)=>fleet.FindTrip(b.Id)?.Load??0;
    private int DepthOf(Xuong b)=>fleet.RequiredDepth(b,LoadOf(b));
    private void ProbeDepth()=>Act(()=>{
        probeResult="";
        var b=D.Boats.FirstOrDefault(x=>x.Id==probeBoat)??throw new ArgumentException("Chọn xuồng cần thử");
        var p=fleet.Preview(b,probeFrom,probeTarget,probeLoad,probePickup);
        string Describe(TuyenDuong r)=>r.TimThay?$"{string.Join(" → ",r.CacNut.Select(Node))} ({r.TongPhut:0.##} phút)":"Không có đường";
        probeResult=$"Tại {D.Now.AddHours(7):HH:mm:ss}: đi với tải {probeLoad} (≥ {p.CurrentDepth} cm): {Describe(p.Outbound)}. Về với tải {probeLoad+probePickup} (≥ {p.LoadedDepth} cm): {Describe(p.Return)}. "+(p.Outbound.TimThay&&p.Return.TimThay?"Khả thi về tuyến đường.":"Không khả thi về tuyến đường.");
    });
    private async Task RunClock()
    {
        using var timer=new PeriodicTimer(TimeSpan.FromMilliseconds(200));
        try{while(await timer.WaitForNextTickAsync(stop.Token))await InvokeAsync(()=>{if(running&&!importing&&!disposed){Tick(speed*.2);StateHasChanged();}});}catch(OperationCanceledException){}catch(ObjectDisposedException){}catch(InvalidOperationException) when(disposed){}
    }
    private void Tick(double minutes)=>Act(()=>{
        AuditIntegrity();ConfigureFleet();timeline.Advance(minutes,autoComplete,autoDispatch);
        if(timeline.Pending==0&&(tracks.Count==0||tracks.All(t=>t.State==MultiStopFleet.Phase.Blocked||Ready(t)))&&(!autoDispatch||timeline.IdleSettled))running=false;
    });
    private void Play(){if(importing)return;if(integrityErrors.Count>0){running=false;message="Hãy nạp lại phiên sau khi phát hiện lỗi bất biến.";error=true;return;}if(!running&&tracks.Count==0&&timeline.Pending==0&&(!autoDispatch||waiting.Count==0)){message="Hãy điều phối, bật tự điều phối hoặc hẹn sự kiện trước.";error=true;return;}running=!running;}
    private string Phase(MultiStopFleet.Trip t)=>t.State switch{MultiStopFleet.Phase.Travel=>"Đang tới điểm đón",MultiStopFleet.Phase.Pickup=>"Đang đón người",MultiStopFleet.Phase.Return=>"Đang quay về trạm",MultiStopFleet.Phase.AwaitUnload=>"Đã tới trạm – chờ trả người",_=>"Đang dừng – cần rà soát"};
    private double Percent(MultiStopFleet.Trip t)=>t.Edge!=null?(t.EdgeDuration==0?100:Math.Clamp(t.EdgeElapsed/t.EdgeDuration*100,0,100)):t.State==MultiStopFleet.Phase.Pickup?t.PickupElapsed/MultiStopFleet.ServiceMinutes*100:Ready(t)?100:0;
    private string Destination(MultiStopFleet.Trip t)=>t.Target!=null?Node(t.Target.Tin.NutGiaoId):t.Station>=0?Node(t.Station):"Chưa có trạm khả thi";
    private string RouteText(MultiStopFleet.Trip t)=>string.Join(" → ",t.Route.CacNut.Select(Node));
    private string Node(int id)=>D.Graph.LayNut(id).Ten;
    private static string Level(TinCauCuu t)=>Label(PriorityCalculator.Level(t));
    private static string Label(MucKhanCap l)=>l switch{MucKhanCap.Cao=>"Cao",MucKhanCap.TrungBinh=>"Trung bình",_=>"Thấp"};
    private string Status(TinCauCuu t)=>D.IsOnboard(t.Id)?(D.AvailableCount(t)>0?"Đang chở / còn người chưa phân công":D.ReservedCount(t)>0?"Đang chở / có xuồng đang đến":"Đang chở"):t.TrangThai switch{TrangThaiTin.DaCuu=>"Đã cứu đủ",TrangThaiTin.DaDieuPhoi=>"Đang đón",_=>D.DeliveredCount(t)>0?"Chờ lượt tiếp theo":"Đang chờ"};
    private void ScheduleEvent()=>Act(()=>{
        if(eventKind=="road")timeline.ScheduleRoad(eventDelay,eventRoad,eventDepth,eventBlocked);
        else if(eventKind=="water")timeline.ScheduleWater(eventDelay,eventTinId,eventDepth);
        else {var n=D.Graph.LayNut(eventNode);timeline.ScheduleRequest(eventDelay,new TinCauCuu{Id=nextId,SoDienThoai=eventPhone,NutGiaoId=n.Id,X=n.X,Y=n.Y,SoNguoi=eventPeople,MucNuocCm=eventDepth,CoNguoiBiThuong=eventInjured,NoiDung=eventText});nextId=checked(nextId+1);}
        ConfigureFleet();timeline.Advance(0,autoComplete,autoDispatch);
    },"Đã thêm sự kiện vào lịch.");
    private void NewNode(){editNode=-1;nodeName="Khu mới";nodeX=500;nodeY=200;station=false;}
    private void EditNode(NutGiao n){editNode=n.Id;nodeName=n.Ten;nodeX=n.X;nodeY=n.Y;station=n.LaTramCuuHo;}
    private void SaveNode()=>Act(()=>{probeResult="";if(editNode<0)D.ThemNutBanDo(nodeName,nodeX,nodeY,station);else {if(!station&&D.Graph.LayNut(editNode).LaTramCuuHo&&(fleet.Shelters.Get(editNode).Occupied>0||fleet.Shelters.Reserved(editNode)>0||tracks.Any(t=>t.Station==editNode)))throw new InvalidOperationException("Không thể bỏ trạm đang có người, đặt chỗ hoặc chuyến tới");D.CapNhatNutBanDo(editNode,nodeName,nodeX,nodeY,station);}NewNode();},"Đã cập nhật khu vực; tuyến được rà soát ở bước tiếp theo.");
    private void NewRoad(){editRoad=-1;from=0;to=Math.Min(1,D.Graph.SoNut-1);roadMinutes=5;roadWater=60;blocked=false;}
    private void EditRoad(DoanDuong r){editRoad=r.Id;from=r.TuNut;to=r.DenNut;roadMinutes=r.ThoiGianPhut;roadWater=r.MucNuocCm;blocked=r.BiChan;}
    private void SaveRoad()=>Act(()=>{probeResult="";if(editRoad<0)D.ThemDuongBanDo(from,to,roadMinutes,roadWater,blocked);else D.CapNhatThongTinDuongBanDo(editRoad,roadMinutes,roadWater,blocked);NewRoad();},"Đã cập nhật tuyến đường; xuồng sẽ kiểm tra lại ở bước tiếp theo.");
    private void CheckIsolation()=>Act(()=>{if(threshold<0)throw new ArgumentException("Ngưỡng phải không âm.");appliedThreshold=threshold;},"Đã kiểm tra BFS.");
    private void UpdateTinWater()=>Act(()=>D.CapNhatMucNuocTin(waterTinId,newTinWater),"Đã cập nhật mức nước và điểm ưu tiên của hồ sơ.");
    private void FindNearby()=>Act(()=>nearby=D.Grid.TimGan(searchX,searchY,radius),"Đã tìm kiếm theo bán kính.");
    private void Optimize()=>Act(()=>selected=new KnapsackSolver().ChonHang(scenario.Supplies,capacity),"Đã tối ưu danh sách hàng.");
    private void Evaluate()=>Act(()=>matrix=AiEvaluation.Confusion(D.AI,scenario.TestData),"Đã tính chỉ số trên tập kiểm thử giả lập.");
    private void QueryLog()=>Act(()=>{if(logFrom>logTo)throw new ArgumentException("Khoảng thời gian không hợp lệ.");appliedLogFrom=logFrom;appliedLogTo=logTo;},"Đã tra cứu nhật ký.");
    private async Task Import(InputFileChangeEventArgs e)
    {
        if(importing)return;importing=true;running=false;string folder=Path.Combine(Path.GetTempPath(),"cuuho-"+Guid.NewGuid().ToString("N"));
        try{
            Directory.CreateDirectory(folder);string[] names=["nodes.csv","roads.csv","boats.csv","requests.csv","supplies.csv","ai_train.csv","ai_test.csv"];
            var files=e.GetMultipleFiles(7);if(files.Count!=7)throw new ArgumentException("Chọn đúng 7 file CSV cùng lúc.");
            foreach(var file in files){if(!names.Contains(file.Name,StringComparer.Ordinal)||File.Exists(Path.Combine(folder,file.Name)))throw new ArgumentException("Tên file không đúng hoặc trùng.");await using var output=File.Create(Path.Combine(folder,file.Name));await using var input=file.OpenReadStream(2*1024*1024);await input.CopyToAsync(output);}
            Load(Scenario.Load(folder));ConfigureFleet();activeSample="CSV tùy chỉnh";wideMap=D.Graph.SoNut>10;showRoadLabels=!wideMap;mapZoom=100;message="Đã nạp phiên mới từ CSV.";error=false;
        }catch(Exception ex){message=ex.Message;error=true;}finally{try{Directory.Delete(folder,true);}catch(IOException){} importing=false;}
    }
    private async Task Export(){if(importing)return;string folder=Path.Combine(Path.GetTempPath(),"cuuho-"+Guid.NewGuid().ToString("N"));try{MapCsvWriter.Write(D.Graph,folder);using var ms=new MemoryStream();using(var zip=new ZipArchive(ms,ZipArchiveMode.Create,true)){zip.CreateEntryFromFile(Path.Combine(folder,"nodes.csv"),"nodes.csv");zip.CreateEntryFromFile(Path.Combine(folder,"roads.csv"),"roads.csv");}await JS.InvokeVoidAsync("cuuhoDownload","ban-do-cuu-ho.zip",ms.ToArray());message="Đã xuất hai file bản đồ.";error=false;}catch(Exception ex){message=ex.Message;error=true;}finally{try{if(Directory.Exists(folder))Directory.Delete(folder,true);}catch(IOException){}}}
    private void RefreshMap()
    {
        int count=D.Graph.SoNut;positions=new (double X,double Y)[count];pendingAt=new int[count];savedAt=new int[count];waterAt=new int[count];aboardAt=new int[count];
        if(count==0)return;
        double minX=double.PositiveInfinity,maxX=double.NegativeInfinity,minY=double.PositiveInfinity,maxY=double.NegativeInfinity;
        for(int i=0;i<count;i++){var n=D.Graph.LayNut(i);minX=Math.Min(minX,n.X);maxX=Math.Max(maxX,n.X);minY=Math.Min(minY,n.Y);maxY=Math.Max(maxY,n.Y);}
        for(int i=0;i<count;i++){var n=D.Graph.LayNut(i);positions[i]=(65+(MapWidth-130)*(n.X-minX)/Math.Max(1,maxX-minX),65+(MapHeight-135)*(maxY-n.Y)/Math.Max(1,maxY-minY));}
        foreach(var t in D.Records){int i=t.NutGiaoId;pendingAt[i]+=D.AtSiteCount(t);savedAt[i]+=D.DeliveredCount(t);aboardAt[i]+=D.CarriedCount(t);if(D.AtSiteCount(t)>0)waterAt[i]=Math.Max(waterAt[i],t.MucNuocCm);}
    }
    private (double X,double Y) P(int id)=>positions[id];
    private void Navigate(int index){if(!CanView(index))return;page=index;if(index>=8)wideMap=false;for(int i=0;i<navGroups.Length;i++)if(Array.IndexOf(navGroups[i].Pages,index)>=0)groupOpen[i]=true;}
    private void RunTrace()=>Act(()=>{
        running=false;trace=null;traceIndex=0;
        if(D.Graph.SoNut>200)throw new ArgumentException("Phòng thuật toán giới hạn 200 nút để tránh quá nhiều ảnh chụp.");
        var b=D.Boats.FirstOrDefault(x=>x.Id==traceBoat)??throw new ArgumentException("Chọn xuồng.");
        trace=D.Graph.SoNut==0?throw new InvalidOperationException("Chưa có bản đồ"):new Dijkstra().Trace(D.Graph,traceFrom,traceTo,LoadDepthPolicy.ForLoad(b,traceLoad));
        traceNames=Enumerable.Range(0,D.Graph.SoNut).Select(Node).ToArray();
        traceInfo=$"Ảnh chụp lúc {D.Now.AddHours(7):HH:mm:ss} · X{b.Id} · tải {traceLoad} · cần nước ≥ {LoadDepthPolicy.RequiredDepth(b,traceLoad)} cm · {traceNames[traceFrom]} → {traceNames[traceTo]}";
    });
    private void Generate()=>Act(()=>{
        var template=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data"));
        var fresh=InteractiveScenarioGenerator.Create(template,genNodes,genBoats,genRequests,genBlocked,genSeed);
        Load(fresh);activeSample=$"Sinh tự động – seed {genSeed}";wideMap=true;showRoadLabels=false;mapZoom=100;
        partialPickup=true;multiStop=true;pickupOnReturn=true;autoComplete=true;autoDispatch=false;extraMinutes=15;onboardMinutes=60;ConfigureFleet();
    },"Đã sinh bản đồ và hồ sơ giả lập; phiên cũ đã được thay thế.");
    // Bẻ đường qua trung điểm lệch nếu nó đi xuyên qua một nút khác.
    private (double X,double Y) Mid(int a,int b){if(a>b)(a,b)=(b,a);var p=P(a);var q=P(b);double dx=q.X-p.X,dy=q.Y-p.Y,len=Math.Sqrt(dx*dx+dy*dy),offset=0;if(len>0)for(int i=0;i<D.Graph.SoNut;i++){if(i==a||i==b)continue;var n=P(i);double u=((n.X-p.X)*dx+(n.Y-p.Y)*dy)/(len*len);double cross=Math.Abs((n.X-p.X)*dy-(n.Y-p.Y)*dx)/len;if(u>.05&&u<.95&&cross<12){offset=38;break;}}return len==0?p:((p.X+q.X)/2+dy/len*offset,(p.Y+q.Y)/2-dx/len*offset);}
    private static string N(double n)=>n.ToString("0.###",System.Globalization.CultureInfo.InvariantCulture);
    private string PathFor(int a,int b){var p=P(a);var m=Mid(a,b);var q=P(b);return $"M {N(p.X)} {N(p.Y)} L {N(m.X)} {N(m.Y)} L {N(q.X)} {N(q.Y)}";}
    private (double X,double Y) BoatPosition(Xuong b){var t=fleet.FindTrip(b.Id);var p=P(b.NutHienTai);if(t==null||t.Edge==null||t.EdgeDuration<=0)return p;var m=Mid(b.NutHienTai,t.EdgeTo);var z=P(t.EdgeTo);double f=Math.Clamp(t.EdgeElapsed/t.EdgeDuration,0,1);var u=f<.5?p:m;var v=f<.5?m:z;double k=f<.5?f*2:(f-.5)*2;return(u.X+(v.X-u.X)*k,u.Y+(v.Y-u.Y)*k);}
    public async ValueTask DisposeAsync(){disposed=true;stop.Cancel();if(loop!=null)try{await loop;}catch(OperationCanceledException){}stop.Dispose();}
}
