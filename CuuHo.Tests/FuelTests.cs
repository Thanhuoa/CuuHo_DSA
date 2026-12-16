using System;
using System.IO;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;
[TestClass] public class FuelTests
{
    private static MultiStopFleet Sample(){var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","Cooperative")).Dispatcher;var f=new MultiStopFleet(d){AllowPartialPickup=true,CooperativePickup=true,AllowDetour=false,PickOnReturn=false};f.Fuel.Enabled=true;return f;}
    [TestMethod] public void CostAndReserve(){var f=new FuelLedger{Enabled=true};f.Configure(1,100,39,15,false);Assert.IsTrue(f.CanPlan(1,24));Assert.IsFalse(f.CanPlan(1,24.01));f.Burn(1,10,8);Assert.AreEqual(25d,f.Get(1).Remaining,1e-8);}
    [TestMethod] public void RejectInvalidTank(){var f=new FuelLedger();Assert.ThrowsException<ArgumentException>(()=>f.Configure(1,100,101,15,false));}
    [TestMethod] public void MaintenanceAndLowFuelExcludeBoats(){var f=Sample();f.Fuel.Configure(1,100,100,15,true);f.Fuel.Configure(2,100,5,15,false);f.Fuel.Configure(3,100,5,15,false);Assert.AreEqual(0,f.Dispatch());}
    [TestMethod] public void FuelLimitsPartialPickup(){var f=Sample();f.Fuel.Configure(1,100,37,15,false);f.Fuel.Configure(2,100,100,15,true);f.Fuel.Configure(3,100,100,15,true);Assert.AreEqual(1,f.Dispatch());Assert.AreEqual(4,f.Trips[0].Target!.PickupCount);f.Advance(30);Assert.AreEqual(4,f.DeliveredPeople);Assert.AreEqual(15d,f.Fuel.Get(1).Remaining,1e-8);}
    [TestMethod] public void ParallelTripsConsumeByLoad(){var f=Sample();Assert.AreEqual(3,f.Dispatch());f.Advance(30);Assert.AreEqual(18,f.DeliveredPeople);Assert.AreEqual(69d,f.Fuel.Consumed,1e-8);Assert.AreEqual(76d,f.Fuel.Get(1).Remaining,1e-8);}
}
