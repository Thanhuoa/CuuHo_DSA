using System;
using System.IO;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
using CuuHoLuLut.Contracts;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;

[TestClass] public class LoadDepthTests
{
    private static (RescueDispatcher D,MultiStopFleet F) Sample(int factor=2)
    {
        var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","LoadDepth")).Dispatcher;
        return(d,new MultiStopFleet(d,factor){MaxExtraMinutes=25});
    }
    [TestMethod] public void FormulaAndNoMutation()
    {
        var b=new Xuong{SucChua=8,MucNuocToiThieuCm=30};
        Assert.AreEqual(30,LoadDepthPolicy.RequiredDepth(b,0));
        Assert.AreEqual(38,LoadDepthPolicy.RequiredDepth(b,4));
        Assert.AreEqual(46,LoadDepthPolicy.RequiredDepth(b,8));
        Assert.AreEqual(38,LoadDepthPolicy.ForLoad(b,4).MucNuocToiThieuCm);
        Assert.AreEqual(30,b.MucNuocToiThieuCm);
        Assert.ThrowsException<ArgumentException>(()=>LoadDepthPolicy.RequiredDepth(b,9));
        Assert.ThrowsException<ArgumentException>(()=>LoadDepthPolicy.RequiredDepth(b,-1));
    }
    [TestMethod] public void DifferentShortestPathAfterPickup()
    {
        var(d,f)=Sample();var b=d.Boats[0];var p=f.Preview(b,0,2,0,4);
        CollectionAssert.AreEqual(new[]{0,1,2},p.Outbound.CacNut);Assert.AreEqual(10d,p.Outbound.TongPhut);
        CollectionAssert.AreEqual(new[]{2,0},p.Return.CacNut);Assert.AreEqual(15d,p.Return.TongPhut);
        Assert.AreEqual(38,p.LoadedDepth);Assert.AreEqual(0,f.Trips.Count);
        f.Dispatch();f.Advance(20);Assert.AreEqual(4,f.OnboardCount);Assert.AreEqual(0,f.DeliveredPeople);
        f.Advance(15);Assert.AreEqual(4,f.DeliveredPeople);Assert.AreEqual(0,f.OnboardCount);
    }
    [TestMethod] public void OutboundPossibleButLoadedReturnImpossible()
    {
        var(d,f)=Sample();f.Dispatch();f.Advance(35);var p=f.Preview(d.Boats[0],0,3,0,2);
        Assert.IsTrue(p.Outbound.TimThay);Assert.IsFalse(p.Return.TimThay);
        Assert.AreEqual(0,f.Dispatch());Assert.AreEqual(1,d.Waiting().Count);Assert.AreEqual(2,d.Waiting()[0].Id);
        var explanation=f.Explain(d.Waiting()[0],d.Boats[0]);
        Assert.AreEqual("RETURN",explanation.Code);
        StringAssert.Contains(d.Reason(2),"[RETURN]");
        StringAssert.Contains(d.Reason(2),explanation.Detail);
        StringAssert.Contains(d.Reason(2).ToLowerInvariant(),"không có đường về");
    }
    [TestMethod] public void FreeSeatsAndOutboundNotEnoughForExtraPickup()
    {
        var(d,f)=Sample();d.CapNhatDuong(4,40,false);f.Dispatch();f.Advance(20);
        var t=f.Trips[0];var p=f.Preview(t.Boat,2,3,4,2);
        Assert.AreEqual(4,t.FreeSeats);Assert.IsTrue(p.Outbound.TimThay);Assert.IsFalse(p.Return.TimThay);
        Assert.IsNull(t.Target);Assert.AreEqual(4,t.Load);Assert.AreEqual(1,d.Waiting().Count);
    }
    [TestMethod] public void ExactLoadedThresholdAllowsMultiStop()
    {
        var(d,f)=Sample();d.CapNhatDuong(4,42,false);f.Dispatch();f.Advance(20);
        Assert.AreEqual(2,f.Trips[0].Target!.Tin.Id);f.Advance(13);Assert.AreEqual(6,f.OnboardCount);
        f.Advance(18);Assert.AreEqual(6,f.DeliveredPeople);Assert.AreEqual(1,f.DeliveredTrips);
        Assert.AreEqual(30,f.RequiredDepth(d.Boats[0],0));
    }
    [TestMethod] public void WaterDropsMidReturnAndRecoversWithoutLosingLoad()
    {
        var(d,f)=Sample();f.Dispatch();f.Advance(21);var t=f.Trips[0];
        Assert.AreEqual(3,t.Edge!.Id);Assert.AreEqual(1d,t.EdgeElapsed,1e-7);
        d.CapNhatDuong(3,37,false);f.Advance(5);
        Assert.AreEqual(MultiStopFleet.Phase.Blocked,t.State);Assert.AreEqual(4,t.Load);Assert.AreEqual(0,f.DeliveredPeople);
        Assert.AreEqual(1d,t.EdgeElapsed,1e-7);Assert.IsFalse(t.Boat.DangRanh);
        d.CapNhatDuong(3,38,false);f.Advance(14);Assert.AreEqual(4,f.DeliveredPeople);Assert.IsTrue(t.Boat.DangRanh);
    }
    [TestMethod] public void WaterDropsWhilePickupPreventsBoarding()
    {
        var(d,f)=Sample();f.Dispatch();f.Advance(15);Assert.AreEqual(MultiStopFleet.Phase.Pickup,f.Trips[0].State);
        d.CapNhatDuong(3,35,false);f.Advance(10);
        Assert.AreEqual(0,f.OnboardCount);Assert.AreEqual(0,f.DeliveredPeople);Assert.AreEqual(2,d.Waiting().Count);
        Assert.IsTrue(d.Boats[0].DangRanh);
    }
    [TestMethod] public void ZeroFactorAllowsLegacyDepth()
    {
        var(d,f)=Sample(0);var p=f.Preview(d.Boats[0],0,2,0,4);
        Assert.AreEqual(30,p.LoadedDepth);Assert.AreEqual(10d,p.Return.TongPhut);
    }
    [TestMethod] public void ReopeningShallowRoadMakesRemainingGroupFeasible()
    {
        var(d,f)=Sample();f.Dispatch();f.Advance(35);d.CapNhatDuong(4,34,false);Assert.AreEqual(1,f.Dispatch());
        f.Advance(41);Assert.AreEqual(6,f.DeliveredPeople);Assert.AreEqual(0,d.Waiting().Count);
    }
}
