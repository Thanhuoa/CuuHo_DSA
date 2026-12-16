using System;
using System.IO;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
using CuuHo.Core.Graph;
using CuuHoLuLut.Contracts;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;
[TestClass] public class RegionalFloodTests
{
    [TestMethod] public void CurrentMakesDirectionalWeightsAndPreservesBase()
    {var g=new RescueGraph();g.ThemNut(new(){Id=0,X=0});g.ThemNut(new(){Id=1,X=100});var r=new DoanDuong{Id=1,TuNut=0,DenNut=1,ThoiGianPhut=10,MucNuocCm=60};g.ThemDuong(r);g.SetCurrent(.5,0);var d=new Dijkstra();Assert.AreEqual(10/1.5,d.TimDuong(g,0,1,new Xuong()).TongPhut,1e-8);Assert.AreEqual(20d,d.TimDuong(g,1,0,new Xuong()).TongPhut,1e-8);Assert.AreEqual(10d,r.ThoiGianPhut);g.SetCurrent(0,0);Assert.AreEqual(10d,g.TravelMinutes(r,0));}
    [TestMethod] public void InvalidCurrentRejected(){var g=new RescueGraph();Assert.ThrowsException<ArgumentException>(()=>g.SetCurrent(.8,.8));Assert.ThrowsException<ArgumentException>(()=>g.SetCurrent(double.NaN,0));}
    [TestMethod] public void RegionScheduledAndRestoresDepthWithoutOpeningBlockedRoad()
    {var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","LoadDepth")).Dispatcher;var f=new MultiStopFleet(d);var t=new FloodTimeline(d,f);var r=d.Graph.Roads[0];int initial=r.MucNuocCm;d.CapNhatDuong(r.Id,initial,true);var zone=new RegionalFlood(d,-10000,-10000,10000,10000,100);t.ScheduleRegion(5,zone,120);t.ScheduleRegion(10,zone,100);t.Advance(4);Assert.AreEqual(initial,r.MucNuocCm);t.Advance(1);Assert.AreEqual(initial+20,r.MucNuocCm);Assert.IsTrue(r.BiChan);t.Advance(5);Assert.AreEqual(initial,r.MucNuocCm);}
    [TestMethod] public void DepthClampsAtZero(){Assert.AreEqual(0,RegionalFlood.Depth(20,30));Assert.AreEqual(30,RegionalFlood.Depth(50,20));}
    [TestMethod] public void OutsideRegionUnchanged(){var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","LoadDepth")).Dispatcher;var r=d.Graph.Roads[0];int initial=r.MucNuocCm;var zone=new RegionalFlood(d,1e9,1e9,1e9+1,1e9+1,100);Assert.AreEqual(0,zone.RoadCount);zone.Apply(200);Assert.AreEqual(initial,r.MucNuocCm);}
}
