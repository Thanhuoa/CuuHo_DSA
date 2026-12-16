using System;
using System.IO;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
using CuuHoLuLut.Contracts;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;

[TestClass] public class FloodTimelineTests
{
    private static (RescueDispatcher D,MultiStopFleet F,FloodTimeline T) Sample(string name="LoadDepth")
    {var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data",name)).Dispatcher;var f=new MultiStopFleet(d){AllowDetour=false,PickOnReturn=false};return(d,f,new FloodTimeline(d,f));}
    [TestMethod] public void EventsUseTimeThenInsertionOrder()
    {
        var(d,f,t)=Sample();t.ScheduleRoad(10,3,60,false);t.ScheduleRoad(5,3,40,true);t.ScheduleRoad(5,3,45,false);
        t.Advance(5);Assert.AreEqual(45,d.Graph.Roads[2].MucNuocCm);Assert.IsFalse(d.Graph.Roads[2].BiChan);Assert.AreEqual(1,t.Pending);
        t.Advance(5);Assert.AreEqual(60,d.Graph.Roads[2].MucNuocCm);Assert.AreEqual(0,t.Pending);
    }
    [TestMethod] public void FutureRequestNotVisibleBeforeArrivalAndUsesSnapshot()
    {
        var(d,f,t)=Sample();var start=d.Now;var r=new TinCauCuu{Id=90,SoDienThoai="0000000900",NutGiaoId=1,SoNguoi=2,MucNuocCm=100,CoNguoiBiThuong=true};
        t.ScheduleRequest(5,r);r.SoNguoi=99;t.Advance(4);Assert.AreEqual(2,d.Records.Count);t.Advance(1);
        Assert.AreEqual(3,d.Records.Count);Assert.AreEqual(2,d.Records[2].SoNguoi);Assert.AreEqual(start.AddMinutes(5),d.Records[2].ThoiDiem);Assert.AreEqual(90,d.Waiting()[0].Id);
    }
    [TestMethod] public void WaterAtRequestRefreshesPriority()
    {var(d,f,t)=Sample();double old=d.Records[1].DiemUuTien;t.ScheduleWater(0,2,300);t.Advance(0);Assert.IsTrue(d.Records[1].DiemUuTien>old);Assert.AreEqual(0,t.Pending);}
    [TestMethod] public void MidReturnEventStopsAndResumesWithoutTeleporting()
    {
        var(d,f,t)=Sample();t.ScheduleRoad(21,3,37,false);t.ScheduleRoad(28,3,50,false);f.Dispatch();t.Advance(25);
        Assert.AreEqual(4,f.OnboardCount);Assert.AreEqual(1d,f.Trips[0].EdgeElapsed,1e-6);Assert.AreEqual(MultiStopFleet.Phase.Blocked,f.Trips[0].State);
        t.Advance(3);Assert.AreEqual(1d,f.Trips[0].EdgeElapsed,1e-6);t.Advance(14);Assert.AreEqual(4,f.DeliveredPeople);Assert.AreEqual(0,f.OnboardCount);
    }
    [TestMethod] public void AdvanceAcrossMultipleEventsMatchesSmallSteps()
    {
        var(a,fa,ta)=Sample();var(b,fb,tb)=Sample();foreach(var t in new[]{ta,tb}){t.ScheduleRoad(21,3,37,false);t.ScheduleRoad(28,3,50,false);}
        fa.Dispatch();fb.Dispatch();ta.Advance(42);for(int i=0;i<42;i++)tb.Advance(1);
        Assert.AreEqual(a.Now,b.Now);Assert.AreEqual(4,fa.DeliveredPeople);Assert.AreEqual(fa.DeliveredPeople,fb.DeliveredPeople);Assert.AreEqual(0,fa.OnboardCount);Assert.AreEqual(0,fb.OnboardCount);
    }
    [TestMethod] public void AutoDispatchCadenceCompletesTwoPartialTripsEvenInLargeStep()
    {var(d,f,t)=Sample("PartialPickup");f.AllowPartialPickup=true;t.Advance(60,true,true);Assert.AreEqual(13,f.DeliveredPeople);Assert.AreEqual(2,f.DeliveredTrips);Assert.AreEqual(0,t.Pending);}
    [TestMethod] public void InvalidFutureChangeIsReportedWithoutDroppingOtherEvents()
    {var(d,f,t)=Sample();t.ScheduleWater(40,1,200);t.ScheduleRoad(40,3,65,false);f.Dispatch();t.Advance(40);StringAssert.Contains(t.Entries[0].Result,"Không áp dụng");Assert.AreEqual("Đã áp dụng",t.Entries[1].Result);Assert.AreEqual(65,d.Graph.Roads[2].MucNuocCm);}
    [TestMethod] public void RejectInvalidDelayOrRoad()
    {var(d,f,t)=Sample();Assert.ThrowsException<ArgumentException>(()=>t.ScheduleRoad(-1,3,40,false));Assert.ThrowsException<ArgumentException>(()=>t.ScheduleRoad(1,99,40,false));Assert.AreEqual(0,t.Pending);}
}
