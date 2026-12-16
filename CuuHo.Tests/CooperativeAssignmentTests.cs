using System;
using System.IO;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
using CuuHo.Core.Graph;
using CuuHoLuLut.Contracts;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;

[TestClass] public class CooperativeAssignmentTests
{
    private static (RescueDispatcher D,MultiStopFleet F) Sample(bool optimal=false)
    {
        var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","Cooperative")).Dispatcher;
        return(d,new MultiStopFleet(d){AllowPartialPickup=true,CooperativePickup=true,OptimizeFleet=optimal,AllowDetour=false,PickOnReturn=false});
    }
    private static void Check(RescueDispatcher d,MultiStopFleet f,int at,int reserved,int aboard,int safe)
    {
        var t=d.Records[0];Assert.AreEqual(18,t.SoNguoi);Assert.AreEqual(at,d.AtSiteCount(t));Assert.AreEqual(reserved,d.ReservedCount(t));Assert.AreEqual(at-reserved,d.AvailableCount(t));Assert.AreEqual(aboard,d.CarriedCount(t));Assert.AreEqual(safe,d.DeliveredCount(t));Assert.AreEqual(aboard,f.OnboardCount);Assert.AreEqual(18,at+aboard+safe);
    }
    [TestMethod] public void ThreeBoatsOneRecordGreedy(){var(d,f)=Sample();Assert.AreEqual(3,f.Dispatch());Check(d,f,18,18,0,0);Assert.AreEqual(0,f.Dispatch());f.Advance(20);Check(d,f,0,0,18,0);f.Advance(10);Check(d,f,0,0,0,18);Assert.AreEqual(1,f.DeliveredGroups);Assert.AreEqual(3,f.DeliveredTrips);Assert.AreEqual(TrangThaiTin.DaCuu,d.Records[0].TrangThai);}
    [TestMethod] public void ThreeBoatsOneRecordOptimal(){var(d,f)=Sample(true);Assert.AreEqual(3,f.Dispatch());Check(d,f,18,18,0,0);f.Advance(30);Check(d,f,0,0,0,18);Assert.AreEqual(1,f.DeliveredGroups);}
    [TestMethod] public void CancelOnlyOwnReservation(){var(d,f)=Sample();f.Dispatch();f.CancelPickup(f.Trips[0]);Check(d,f,18,10,0,0);f.Advance(0);Assert.AreEqual(1,f.Dispatch());Check(d,f,18,18,0,0);}
    [TestMethod] public void PartialDeliveryDoesNotFinishOtherBoat(){var(d,f)=Sample();f.Dispatch();f.Advance(30,false);var a=f.Trips[0];int n=a.Load;f.Unload(a);Check(d,f,0,0,18-n,n);Assert.AreEqual(0,f.DeliveredGroups);Assert.AreNotEqual(TrangThaiTin.DaCuu,d.Records[0].TrangThai);f.Advance(0);Check(d,f,0,0,0,18);}
    [TestMethod] public void RoadChangeShrinksReservationsWithoutOverbooking(){var(d,f)=Sample();f.Dispatch();f.Advance(10);d.CapNhatDuong(2,40,false);f.Advance(0);Check(d,f,18,14,0,0);f.Advance(20);Check(d,f,4,0,0,14);Assert.AreEqual(0,f.DeliveredGroups);}
    [TestMethod] public void DuplicateCannotChangeReservedGroupSize(){var(d,f)=Sample();f.Dispatch();var t=d.Records[0];Assert.ThrowsException<InvalidOperationException>(()=>d.TiepNhan(new TinCauCuu{Id=99,SoDienThoai=t.SoDienThoai,NutGiaoId=t.NutGiaoId,SoNguoi=17,ThoiDiem=d.Now}));Check(d,f,18,18,0,0);}
    [TestMethod] public void CannotToggleCooperationWhileReserved(){var(d,f)=Sample();f.Dispatch();Assert.ThrowsException<InvalidOperationException>(()=>f.CooperativePickup=false);Check(d,f,18,18,0,0);}
    private static FleetAssignment.Candidate C(double eta,int n=1)=>new(n,new TuyenDuong{TimThay=true,TongPhut=eta});
    [TestMethod] public void OptimalSwapsBoatsToReduceEta(){var c=new FleetAssignment.Candidate?[,]{{C(3),C(4),C(9)},{C(5),C(20),C(6)},{C(12),C(8),C(4)}};var result=FleetAssignment.Solve(c);Assert.AreEqual(3,result.Count);double sum=0;foreach(var p in result)sum+=c[p.Request,p.Boat]!.Route.TongPhut;Assert.AreEqual(13d,sum);}
    [TestMethod] public void PriorityDominatesEtaAndCount(){var c=new FleetAssignment.Candidate?[,]{{C(20,1)},{C(1,8)}};var result=FleetAssignment.Solve(c);Assert.AreEqual(1,result.Count);Assert.AreEqual(0,result[0].Request);}
    [TestMethod] public void ImpossibleEdgesNeverAssigned(){var c=new FleetAssignment.Candidate?[,]{{null,C(5)},{null,null}};var result=FleetAssignment.Solve(c);Assert.AreEqual(1,result.Count);Assert.AreEqual(1,result[0].Boat);}
    [TestMethod] public void OptimizedDispatchUsesRealGraph(){var(d0,_)=Sample();var g=new RescueGraph();for(int i=0;i<4;i++)g.ThemNut(new NutGiao{Id=i,Ten=$"N{i}",LaTramCuuHo=i<2});int id=1;void Edge(int a,int b,int minutes)=>g.ThemDuong(new DoanDuong{Id=id++,TuNut=a,DenNut=b,ThoiGianPhut=minutes,MucNuocCm=100});Edge(0,2,3);Edge(0,3,5);Edge(1,2,4);Edge(1,3,12);var d=new RescueDispatcher(g,new(){new(){Id=1,NutHienTai=0,SucChua=2,MucNuocToiThieuCm=15},new(){Id=2,NutHienTai=1,SucChua=2,MucNuocToiThieuCm=15}},d0.AI,d0.Now);for(int i=0;i<2;i++)d.TiepNhan(new TinCauCuu{Id=i+1,SoDienThoai=$"000{i}",NutGiaoId=i+2,SoNguoi=1,ThoiDiem=d.Now,NoiDung="Cần cứu"});var f=new MultiStopFleet(d){OptimizeFleet=true};Assert.AreEqual(2,f.Dispatch());Assert.AreEqual(2,f.FindTrip(2)!.Target!.Tin.NutGiaoId);Assert.AreEqual(3,f.FindTrip(1)!.Target!.Tin.NutGiaoId);}
}
