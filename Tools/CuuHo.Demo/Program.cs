using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
using CuuHo.Core.Graph;
using CuuHo.Core.Structures;
using CuuHo.Core.Algorithms;
Console.OutputEncoding=Encoding.UTF8;
CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
string mode=args.Length>0?args[0]:"demo";
if(mode=="experiment")
{
    int count=args.Length>1?int.Parse(args[1]):100;
    int boats=args.Length>2?int.Parse(args[2]):10;
    int horizon=args.Length>3?int.Parse(args[3]):600;
    var results=new System.Collections.Generic.List<ExperimentLab.Result>();
    foreach(var p in Enum.GetValues<ExperimentLab.Policy>())_=ExperimentLab.Run(p,5,2,41,60);
    for(int seed=42;seed<45;seed++)for(int i=0;i<5;i++)results.Add(ExperimentLab.Run((ExperimentLab.Policy)((i+seed)%5),count,boats,seed,horizon));
    Console.Write(ExperimentLab.Csv(results));return;
}
if(mode=="multistop")
{
    _=MultiStopBenchmark.Run(10,3,multi:false);_=MultiStopBenchmark.Run(10,3,multi:true);
    Console.WriteLine("n,seed,policy,completed_groups,completed_people,waiting_groups,onboard_people,active_trips,completed_trips,mean_wait_pickup,mean_time_safety,mean_onboard,travel_minutes,makespan,runtime_ms,hit_limit");
    for(int seed=42;seed<45;seed++)for(int order=0;order<2;order++){
        var r=MultiStopBenchmark.Run(500,10,seed,multi:(seed+order)%2==0);
        Console.WriteLine($"500,{seed},{r.Policy},{r.CompletedGroups},{r.CompletedPeople},{r.Waiting},{r.Onboard},{r.ActiveTrips},{r.Trips},{r.MeanWaitPickup:F3},{r.MeanTimeSafety:F3},{r.MeanOnboard:F3},{r.TravelMinutes:F3},{r.Makespan:F3},{r.RuntimeMs:F3},{r.HitLimit}");
    }
    return;
}
if(mode=="benchmark")
{
    // Warmup ngoài phép đo. Kết quả chỉ được ghi khi thực sự chạy .NET.
    _=SimulationEngine.Run(10,10);_=SimulationEngine.Run(10,10,fifo:true);
    Console.WriteLine("n,seed,policy,completed,waiting,mean_wait,mean_high_at_arrival_wait,mean_injured_wait,makespan,runtime_ms");
    foreach(int size in new[]{100,500,1000})for(int seed=42;seed<45;seed++)for(int order=0;order<2;order++)
    {bool fifo=(order+seed)%2==0;var r=SimulationEngine.Run(size,10,seed,fifo);Console.WriteLine($"{size},{seed},{r.Policy},{r.Completed},{r.Waiting},{r.MeanWait:F3},{r.MeanHighWait:F3},{r.MeanInjuredWait:F3},{r.Makespan:F3},{r.RuntimeMs:F3}");}
    return;
}
if(mode=="structures")
{
    Console.WriteLine("n,repeat,queue_ms,hash_ms,maxheap_ms,minheap_ms");
    foreach(int n in new[]{1000,10000,100000})for(int k=0;k<3;k++){
        var q=new CircularQueue<int>();var h=new ChainedHashTable<int,int>();var max=new MaxHeap<int>();var min=new MinHeap<int>();var w=Stopwatch.StartNew();for(int i=0;i<n;i++)q.Them(i);while(q.ThuLay(out _)){}double a=w.Elapsed.TotalMilliseconds;w.Restart();for(int i=0;i<n;i++)h.GanGiaTri(i,i);for(int i=0;i<n;i++)h.ThuTim(i,out _);double b=w.Elapsed.TotalMilliseconds;w.Restart();for(int i=0;i<n;i++)max.Them(i,i);while(max.ThuLay(out _,out _)){}double c=w.Elapsed.TotalMilliseconds;w.Restart();for(int i=0;i<n;i++)min.Them(i,i);while(min.ThuLay(out _,out _)){}Console.WriteLine($"{n},{k},{a:F3},{b:F3},{c:F3},{w.Elapsed.TotalMilliseconds:F3}");}
    return;
}
var s=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data"));var d=s.Dispatcher;
if(mode=="ai"||mode=="ai-expanded"){
    var model=d.AI;var test=s.TestData;
    if(mode=="ai-expanded"){var reader=new CsvReader();string folder=Path.Combine(AppContext.BaseDirectory,"Data","AI_Expanded");var train=reader.DocAI(Path.Combine(folder,"ai_train.csv"));test=reader.DocAI(Path.Combine(folder,"ai_test.csv"));model=new NaiveBayesClassifier();var texts=new string[train.Count];var labels=new MucKhanCap[train.Count];for(int i=0;i<train.Count;i++){texts[i]=train[i].Text;labels[i]=train[i].Label;}model.HuanLuyen(texts,labels);}
    var matrix=AiEvaluation.Confusion(model,test);Console.WriteLine("Actual/Predicted,Thap,TrungBinh,Cao,Precision,Recall,F1");double p=0,r=0,f=0;for(int i=0;i<3;i++){var m=AiEvaluation.Metrics(matrix,i);p+=m.Precision;r+=m.Recall;f+=m.F1;Console.WriteLine($"{(MucKhanCap)i},{matrix[i,0]},{matrix[i,1]},{matrix[i,2]},{m.Precision:F4},{m.Recall:F4},{m.F1:F4}");}Console.WriteLine($"Macro,,,,{p/3:F4},{r/3:F4},{f/3:F4}");return;
}
d.AdvanceTo(d.Now.AddMinutes(17));Console.WriteLine("DEMO: dữ liệu giả lập, đồng hồ UTC");foreach(var t in d.Waiting())Console.WriteLine($"#{t.Id} {t.SoNguoi} người {PriorityCalculator.Level(t)} {t.DiemUuTien} điểm");
while(d.DieuPhoiTiepTheo(out var t,out var b,out var route))Console.WriteLine($"#{t.Id} -> Xuồng {b.Id}: {string.Join(" -> ",route.CacNut)}, {route.TongPhut} phút");
while(d.Missions.Count>0){var m=d.Missions[0];d.HoanThanh(m.Tin.Id,m.Boat.Id);}
foreach(var t in d.Waiting())Console.WriteLine($"Chờ #{t.Id}: {d.Reason(t.Id)}");foreach(var i in new MultiSourceBfs().TimNutCoLap(d.Graph,new Xuong{MucNuocToiThieuCm=30}))Console.WriteLine($"Cô lập theo 30cm: {i}");foreach(var h in new KnapsackSolver().ChonHang(s.Supplies,5))Console.WriteLine($"Hàng chọn: {h.Ten}");
foreach(var l in d.Journal.TraCuu(DateTime.MinValue,DateTime.MaxValue))Console.WriteLine(l);
