using System;
using System.IO;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
using CuuHoLuLut.Contracts;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;

[TestClass] public class PartialPickupTests
{
    private static (RescueDispatcher D,MultiStopFleet F) Sample()
    {
        var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","PartialPickup")).Dispatcher;
        return(d,new MultiStopFleet(d){AllowPartialPickup=true,AllowDetour=false,PickOnReturn=false});
    }
    private static void Conservation(RescueDispatcher d,MultiStopFleet f,int atSite,int aboard,int safe)
    {
        var t=d.Records[0];Assert.AreEqual(atSite,d.AtSiteCount(t));Assert.AreEqual(aboard,d.CarriedCount(t));Assert.AreEqual(safe,d.DeliveredCount(t));
        Assert.AreEqual(t.SoNguoi,atSite+aboard+safe);Assert.AreEqual(aboard,f.OnboardCount);Assert.AreEqual(safe,f.DeliveredPeople);
        Assert.AreEqual(1,d.Records.Count);
    }
    [TestMethod] public void ThirteenPeopleTwoTripsWithOneRecord()
    {
        var(d,f)=Sample();Conservation(d,f,13,0,0);Assert.AreEqual(1,f.Dispatch());Assert.AreEqual(8,f.Trips[0].Target!.PickupCount);
        f.Advance(20);Conservation(d,f,5,8,0);Assert.AreEqual(0,d.Waiting().Count);
        Assert.AreEqual(1,d.Grid.TimGan(200,0,0).Count); // còn năm người tại điểm
        f.Advance(10);Conservation(d,f,5,0,8);Assert.AreEqual(1,d.Waiting().Count);Assert.AreEqual(0,f.DeliveredGroups);
        f.Dispatch();Assert.AreEqual(5,f.Trips[0].Target!.PickupCount);f.Advance(20);Conservation(d,f,0,5,8);
        f.Advance(10);Conservation(d,f,0,0,13);Assert.AreEqual(2,f.DeliveredTrips);Assert.AreEqual(1,f.DeliveredGroups);Assert.AreEqual(2,f.DeliveredBatches);Assert.AreEqual(TrangThaiTin.DaCuu,d.Records[0].TrangThai);
    }
    [TestMethod] public void DisabledPartialKeepsOversizeWaiting()
    {var(d,f)=Sample();f.AllowPartialPickup=false;Assert.AreEqual(0,f.Dispatch());Conservation(d,f,13,0,0);Assert.AreEqual(1,d.Waiting().Count);}
    [TestMethod] public void ShallowerWaterRestrictsPickupBelowSeatCapacity()
    {
        var(d,f)=Sample();d.CapNhatDuong(2,40,false);f.Dispatch();Assert.AreEqual(5,f.Trips[0].Target!.PickupCount);
        f.Advance(20);Conservation(d,f,8,5,0);f.Advance(10);Conservation(d,f,8,0,5);
    }
    [TestMethod] public void NoLoadedReturnEvenForOneKeepsWaiting()
    {var(d,f)=Sample();d.CapNhatDuong(2,31,false);Assert.AreEqual(0,f.Dispatch());Conservation(d,f,13,0,0);Assert.AreEqual(1,d.Waiting().Count);}
    [TestMethod] public void PartialBoardedCannotBeReservedByAnotherBoat()
    {
        var scenario=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","PartialPickup"));var source=scenario.Dispatcher;
        var boats=new System.Collections.Generic.List<Xuong>{new(){Id=1,NutHienTai=0,SucChua=8,MucNuocToiThieuCm=30},new(){Id=2,NutHienTai=0,SucChua=8,MucNuocToiThieuCm=30}};
        var d=new RescueDispatcher(source.Graph,boats,source.AI,source.Now);foreach(var e in scenario.Events)d.TiepNhan(e);
        var f=new MultiStopFleet(d){AllowPartialPickup=true};Assert.AreEqual(1,f.Dispatch());f.Advance(20);Assert.AreEqual(0,f.Dispatch());Conservation(d,f,5,8,0);
    }
    [TestMethod] public void DuplicateCannotChangeTotalAfterPartialDelivery()
    {
        var(d,f)=Sample();f.Dispatch();f.Advance(30);var t=d.Records[0];
        Assert.ThrowsException<InvalidOperationException>(()=>d.TiepNhan(new(){Id=99,SoDienThoai=t.SoDienThoai,NutGiaoId=t.NutGiaoId,SoNguoi=15,ThoiDiem=d.Now}));
        d.TiepNhan(new(){Id=99,SoDienThoai=t.SoDienThoai,NutGiaoId=t.NutGiaoId,X=t.X,Y=t.Y,SoNguoi=13,CoNguoiBiThuong=true,ThoiDiem=d.Now});
        Conservation(d,f,5,0,8);Assert.IsTrue(t.CoNguoiBiThuong);Assert.AreEqual(MucKhanCap.Cao,PriorityCalculator.Level(t));
    }
    [TestMethod] public void RoadChangeBeforePickupReducesReservation()
    {var(d,f)=Sample();f.Dispatch();f.Advance(10);d.CapNhatDuong(2,40,false);f.Advance(10);Conservation(d,f,8,5,0);}
    [TestMethod] public void BlockedReturnPreservesPartialLoadAndRemaining()
    {
        var(d,f)=Sample();f.Dispatch();f.Advance(21);d.CapNhatDuong(2,45,false);f.Advance(5);Conservation(d,f,5,8,0);
        Assert.AreEqual(MultiStopFleet.Phase.Blocked,f.Trips[0].State);d.CapNhatDuong(2,46,false);f.Advance(9);Conservation(d,f,5,0,8);
    }
}
