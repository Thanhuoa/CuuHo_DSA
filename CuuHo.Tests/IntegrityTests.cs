using System;
using System.IO;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
using CuuHoLuLut.Contracts;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;

[TestClass] public class IntegrityTests
{
    private static (RescueDispatcher D,MultiStopFleet F) Sample(string folder="Cooperative",bool coop=true)
    {
        var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data",folder)).Dispatcher;
        return(d,new MultiStopFleet(d){AllowPartialPickup=true,CooperativePickup=coop,AllowDetour=false,PickOnReturn=false});
    }
    private static void Valid(MultiStopFleet f){var e=f.CheckIntegrity();Assert.AreEqual(0,e.Count,string.Join("; ",e));}
    [TestMethod] public void CooperativeWithShelterAndFuelEachMinute()
    {
        var(d,f)=Sample();f.Shelters.Configure(0,10,100,100,20);f.Fuel.Enabled=true;
        Valid(f);Assert.AreEqual(2,f.Dispatch());Valid(f);
        for(int i=0;i<30;i++){f.Advance(1);Valid(f);}
        Assert.AreEqual(10,f.DeliveredPeople);f.Shelters.Depart(0,8);Valid(f);
        Assert.AreEqual(1,f.Dispatch());for(int i=0;i<30;i++){f.Advance(1);Valid(f);}
        Assert.AreEqual(18,f.DeliveredPeople);Assert.AreEqual(8L,f.Shelters.DepartedPeople);
    }
    [TestMethod] public void ReducedRequestImmediatelyTrimsBothBookings()
    {
        var(d,f)=Sample("PartialPickup",false);f.Dispatch();var t=d.Records[0];
        d.TiepNhan(new(){Id=999,SoDienThoai=t.SoDienThoai,NutGiaoId=t.NutGiaoId,X=t.X,Y=t.Y,SoNguoi=3,MucNuocCm=t.MucNuocCm,ThoiDiem=d.Now});
        Assert.AreEqual(3,d.ReservedCount(t));Assert.AreEqual(3,f.Shelters.Reserved(0));Valid(f);
        f.Advance(30);Valid(f);Assert.AreEqual(3,f.DeliveredPeople);
    }
    [TestMethod] public void CannotRemoveStationWithBookingsOrResidents()
    {
        var(d,f)=Sample();f.Dispatch();var n=d.Graph.LayNut(0);
        Assert.ThrowsException<InvalidOperationException>(()=>d.CapNhatNutBanDo(0,n.Ten,n.X,n.Y,false));
        f.Advance(30);Assert.ThrowsException<InvalidOperationException>(()=>d.CapNhatNutBanDo(0,n.Ten,n.X,n.Y,false));Valid(f);
    }
    [TestMethod] public void DetectTamperedPassenger()
    {
        var(d,f)=Sample();f.Dispatch();f.Advance(20);Valid(f);
        f.Trips[0].Passengers.Clear();Assert.IsTrue(f.CheckIntegrity().Count>0);
    }
    [TestMethod] public void DetectOrphanBookingAndBusyFlag()
    {
        var(d,f)=Sample();f.Shelters.TryReserve(d.Boats[0].Id,0,1);Assert.IsTrue(f.CheckIntegrity().Count>0);
        f.Shelters.Release(d.Boats[0].Id);d.Boats[0].DangRanh=false;Assert.IsTrue(f.CheckIntegrity().Count>0);
    }
    [TestMethod] public void ZeroAcceptCannotErasePositiveBooking()
    {var s=new ShelterLedger();s.TryReserve(1,0,3);Assert.ThrowsException<InvalidOperationException>(()=>s.Accept(1,0,0));Assert.AreEqual(3,s.Reserved(0));}
    [TestMethod] public void InvalidFuelCannotIncreaseTank()
    {var f=new FuelLedger{Enabled=true};Assert.ThrowsException<InvalidOperationException>(()=>f.Burn(1,-1,0));Assert.ThrowsException<InvalidOperationException>(()=>f.Burn(1,double.NaN,0));Assert.AreEqual(100d,f.Get(1).Remaining);Assert.AreEqual(0d,f.Consumed);}
    [TestMethod] public void BlockedLoadedTripPreservesIntegrity()
    {
        var(d,f)=Sample("PartialPickup",false);f.Dispatch();f.Advance(21);d.CapNhatDuong(2,45,false);f.Advance(5);Valid(f);
        Assert.AreEqual(8,f.OnboardCount);d.CapNhatDuong(2,46,false);f.Advance(9);Valid(f);Assert.AreEqual(8,f.DeliveredPeople);
    }
    [TestMethod] public void DetectFalseCompletedStatus()
    {var(d,f)=Sample();d.Records[0].TrangThai=TrangThaiTin.DaCuu;Assert.IsTrue(f.CheckIntegrity().Count>0);}
}
