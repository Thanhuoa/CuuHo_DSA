using System;
using System.IO;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;
[TestClass] public class ExplanationTests
{
    [TestMethod] public void ExplainFuelAndPartialWithoutDispatch(){
        var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","Cooperative")).Dispatcher;
        var f=new MultiStopFleet(d){AllowPartialPickup=true};f.Fuel.Enabled=true;
        var b=d.Boats[0];var t=d.Records[0];
        f.Fuel.Configure(b.Id,100,37,15,false);
        var a=f.Explain(t,b);Assert.AreEqual("READY",a.Code);Assert.AreEqual(4,a.FeasiblePeople);
        Assert.AreEqual(0,d.ReservedCount(t));Assert.IsTrue(b.DangRanh);
        f.Fuel.Configure(b.Id,100,5,15,false);Assert.AreEqual("FUEL",f.Explain(t,b).Code);
        f.Fuel.Configure(b.Id,100,100,15,true);Assert.AreEqual("MAINTENANCE",f.Explain(t,b).Code);
    }
    [TestMethod] public void ExplainFullShelter(){
        var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","Cooperative")).Dispatcher;
        var f=new MultiStopFleet(d){AllowPartialPickup=true};f.Shelters.Configure(0,0,0,0,0);
        Assert.AreEqual("SHELTER",f.Explain(d.Records[0],d.Boats[0]).Code);
    }
    [DataTestMethod]
    [DataRow("RETURN",false)][DataRow("SHELTER",false)][DataRow("FUEL",false)]
    [DataRow("RETURN",true)][DataRow("SHELTER",true)][DataRow("FUEL",true)]
    public void WaitingReasonMatchesDiagnosis(string code,bool optimal)
    {
        var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","LoadDepth")).Dispatcher;
        var f=new MultiStopFleet(d){MaxExtraMinutes=25,OptimizeFleet=optimal};
        Assert.AreEqual(1,f.Dispatch());f.Advance(35);
        var tin=d.Waiting()[0];var boat=d.Boats[0];
        Assert.AreEqual(2,tin.Id);
        if(code!="RETURN")d.CapNhatDuong(4,34,false);
        if(code=="SHELTER")f.Shelters.Configure(0,4,0,0,0); // 4 người đã ở trạm
        if(code=="FUEL")
        {
            f.Fuel.Enabled=true;f.Fuel.Configure(boat.Id,100,5,15,false);
        }
        var explain=f.Explain(tin,boat);
        Assert.AreEqual(code,explain.Code);
        Assert.AreEqual(0,f.Dispatch());
        Assert.AreEqual($"[{code}] Xuồng X{boat.Id}: {explain.Detail}",d.Reason(tin.Id));
        Assert.AreEqual(1,d.Waiting().Count);Assert.AreEqual(tin.Id,d.Waiting()[0].Id);
        Assert.AreEqual(0,d.ReservedCount(tin));Assert.AreEqual(0,f.Trips.Count);
        Assert.IsTrue(boat.DangRanh);Assert.AreEqual(4,f.DeliveredPeople);
        Assert.AreEqual(0,f.CheckIntegrity().Count);
    }
}
