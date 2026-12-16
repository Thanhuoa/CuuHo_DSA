using System;
using System.IO;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;
[TestClass] public class ShelterTests
{
    private static (RescueDispatcher D,MultiStopFleet F) Sample(bool optimal=false)
    {
        var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","Cooperative")).Dispatcher;
        return(d,new MultiStopFleet(d){AllowPartialPickup=true,CooperativePickup=true,OptimizeFleet=optimal,AllowDetour=false,PickOnReturn=false});
    }
    [TestMethod] public void BookingExcludesOwnAndCannotOverbook(){var s=new ShelterLedger();s.Configure(0,10,100,100,20);Assert.IsTrue(s.TryReserve(1,0,8));Assert.IsFalse(s.TryReserve(2,0,3));Assert.IsTrue(s.TryReserve(2,0,2));Assert.AreEqual(0,s.Available(0));Assert.AreEqual(8,s.Available(0,1));Assert.ThrowsException<ArgumentException>(()=>s.Configure(0,9,0,0,0));}
    [TestMethod] public void BookingTransferIsAtomic(){var s=new ShelterLedger();s.Configure(0,10,0,0,0);s.Configure(1,4,0,0,0);s.TryReserve(1,0,8);Assert.IsFalse(s.TryReserve(1,1,8));Assert.AreEqual(8,s.Reserved(0));Assert.IsTrue(s.TryReserve(1,1,4));Assert.AreEqual(0,s.Reserved(0));Assert.AreEqual(4,s.Reserved(1));}
    [TestMethod] public void AcceptAndDepartConserveCapacity(){var s=new ShelterLedger();s.Configure(0,10,0,0,0);s.TryReserve(1,0,8);s.Accept(1,0,8);Assert.AreEqual(8,s.Get(0).Occupied);Assert.AreEqual(0,s.Reserved(0));Assert.AreEqual(2,s.Available(0));s.Depart(0,5);Assert.AreEqual(7,s.Available(0));Assert.ThrowsException<ArgumentException>(()=>s.Depart(0,4));}
    [TestMethod] public void IssueDoesNotPartiallyDeduct(){var s=new ShelterLedger();s.Configure(0,10,5,3,2);Assert.ThrowsException<ArgumentException>(()=>s.Issue(0,2,4,1));Assert.AreEqual(5,s.Get(0).Water);s.Issue(0,2,3,1);Assert.AreEqual(3,s.Get(0).Water);Assert.AreEqual(0,s.Get(0).Food);Assert.AreEqual(1,s.Get(0).Medical);}
    [TestMethod] public void GreedyRespectsCapacity(){var(d,f)=Sample();f.Shelters.Configure(0,10,0,0,0);Assert.AreEqual(2,f.Dispatch());Assert.AreEqual(10,f.Shelters.Reserved(0));f.Advance(30);Assert.AreEqual(10,f.DeliveredPeople);Assert.AreEqual(8,d.AtSiteCount(d.Records[0]));Assert.AreEqual(10,f.Shelters.Get(0).Occupied);Assert.AreEqual(0,f.Dispatch());f.Shelters.Depart(0,8);Assert.AreEqual(1,f.Dispatch());f.Advance(30);Assert.AreEqual(18,f.DeliveredPeople);Assert.AreEqual(10,f.Shelters.Get(0).Occupied);}
    [TestMethod] public void OptimalRevalidatesStationCapacity(){var(d,f)=Sample(true);f.Shelters.Configure(0,10,0,0,0);f.Dispatch();Assert.AreEqual(10,f.Shelters.Reserved(0));f.Advance(30);Assert.AreEqual(10,f.DeliveredPeople);Assert.AreEqual(8,d.AtSiteCount(d.Records[0]));}
    [TestMethod] public void CancelReleasesOwnShelterBooking(){var(d,f)=Sample();f.Shelters.Configure(0,10,0,0,0);f.Dispatch();var t=f.Trips[0];int n=t.Target!.PickupCount;f.CancelPickup(t);Assert.AreEqual(10-n,f.Shelters.Reserved(0));}
    [TestMethod] public void FullHomeUsesAlternativeStation(){var(d,f)=Sample();d.Graph.LayNut(3).LaTramCuuHo=true;f.Shelters.Configure(0,0,0,0,0);f.Shelters.Configure(3,18,0,0,0);f.Dispatch();Assert.AreEqual(18,f.Shelters.Reserved(3));f.Advance(22);Assert.AreEqual(18,f.Shelters.Get(3).Occupied);Assert.AreEqual(18,f.DeliveredPeople);}
}
