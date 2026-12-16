using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Graph;
using CuuHo.Core.Data;
namespace CuuHo.Tests;
[TestClass] public class VisualizationTests
{
    [TestMethod] public void TraceUsesSameRouteAndRecordsRelaxation()
    {
        var g=GraphTests.Sample();var d=new Dijkstra();var x=new Xuong{MucNuocToiThieuCm=30};var a=d.TimDuong(g,0,2,x);var b=d.Trace(g,0,2,x);
        Assert.AreEqual(a.TongPhut,b.Route.TongPhut);CollectionAssert.AreEqual(a.CacNut,b.Route.CacNut);
        Assert.AreEqual(0,b.Steps[0].Node);Assert.AreEqual(15d,b.Steps[0].Distances[2]);Assert.AreEqual(10d,b.Steps[1].Distances[2]);Assert.AreEqual(2,b.Steps[^1].Node);
    }
    [TestMethod] public void TraceUnreachableAndZeroRoute()
    {
        var g=GraphTests.Sample();var d=new Dijkstra();var x=new Xuong{MucNuocToiThieuCm=30};var a=d.Trace(g,0,3,x);
        Assert.IsFalse(a.Route.TimThay);Assert.IsTrue(double.IsPositiveInfinity(a.Steps[^1].Distances[3]));Assert.IsTrue(a.Steps.Exists(s=>s.RejectedEdges>0));
        var b=d.Trace(g,0,0,x);Assert.AreEqual(1,b.Steps.Count);Assert.AreEqual(0d,b.Route.TongPhut);
    }
    [TestMethod] public void SeedRepeatsAndCountsMatch()
    {
        var template=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data"));var a=InteractiveScenarioGenerator.Create(template,50,10,100,20,42);var b=InteractiveScenarioGenerator.Create(template,50,10,100,20,42);
        Assert.AreEqual(50,a.Dispatcher.Graph.SoNut);Assert.AreEqual(10,a.Dispatcher.Boats.Count);Assert.AreEqual(100,a.Dispatcher.Records.Count);
        int stations=0;for(int i=0;i<50;i++){var x=a.Dispatcher.Graph.LayNut(i);var y=b.Dispatcher.Graph.LayNut(i);Assert.AreEqual(x.X,y.X);Assert.AreEqual(x.Y,y.Y);if(x.LaTramCuuHo)stations++;}Assert.AreEqual(3,stations);
        var r=a.Dispatcher.Graph.Roads;var s=b.Dispatcher.Graph.Roads;Assert.AreEqual(r.Count,s.Count);for(int i=0;i<r.Count;i++){Assert.AreEqual(r[i].TuNut,s[i].TuNut);Assert.AreEqual(r[i].DenNut,s[i].DenNut);Assert.AreEqual(r[i].MucNuocCm,s[i].MucNuocCm);Assert.AreEqual(r[i].BiChan,s[i].BiChan);Assert.AreEqual(r[i].ThoiGianPhut,s[i].ThoiGianPhut);}
        for(int i=0;i<100;i++){Assert.AreEqual(a.Events[i].NutGiaoId,b.Events[i].NutGiaoId);Assert.AreEqual(a.Events[i].SoNguoi,b.Events[i].SoNguoi);Assert.IsFalse(a.Dispatcher.Graph.LayNut(a.Events[i].NutGiaoId).LaTramCuuHo);}
        Assert.ThrowsException<ArgumentOutOfRangeException>(()=>InteractiveScenarioGenerator.Create(template,101,10,100,20,42));
    }
}
