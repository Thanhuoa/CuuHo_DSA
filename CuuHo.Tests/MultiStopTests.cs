using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
using CuuHoLuLut.Contracts;
namespace CuuHo.Tests;
[TestClass] public class MultiStopTests
{
    private static (RescueDispatcher D,MultiStopFleet F) Sample()
    {var d=Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","MultiStop")).Dispatcher;return(d,new MultiStopFleet(d){MaxExtraMinutes=25});}
    [TestMethod] public void ThreePickupsAndReturnKeepCapacity()
    {
        var(d,f)=Sample();Assert.AreEqual(1,f.Dispatch());f.Advance(20);
        Assert.AreEqual(4,f.OnboardCount);Assert.IsTrue(d.IsOnboard(1));Assert.IsFalse(d.Boats[0].DangRanh);Assert.AreEqual(TrangThaiTin.DaDieuPhoi,d.Records[0].TrangThai);
        // C -> D: 2 phút đi, 10 phút đón. D -> B: 7 phút, 10 phút đón.
        f.Advance(12);Assert.AreEqual(6,f.OnboardCount);f.Advance(17);Assert.AreEqual(8,f.OnboardCount);
        f.Advance(5);Assert.AreEqual(0,f.OnboardCount);Assert.IsTrue(d.Boats[0].DangRanh);Assert.AreEqual(0,d.Boats[0].NutHienTai);Assert.AreEqual(1,f.DeliveredTrips);
        foreach(var t in d.Records)Assert.AreEqual(TrangThaiTin.DaCuu,t.TrangThai);
    }
    [TestMethod] public void ReturnOnlyPicksAtNodeOnRoute()
    {var(d,f)=Sample();f.AllowDetour=false;f.Dispatch();f.Advance(20);Assert.AreEqual(4,f.OnboardCount);f.Advance(15);Assert.AreEqual(6,f.OnboardCount);f.Advance(5);Assert.AreEqual(1,d.Waiting().Count);Assert.AreEqual(2,d.Waiting()[0].Id);Assert.AreEqual(1,f.DeliveredTrips);}
    [TestMethod] public void SingleModeMustReturnBeforeNextDispatch()
    {var(d,f)=Sample();f.AllowDetour=false;f.PickOnReturn=false;f.Dispatch();f.Advance(20);Assert.AreEqual(4,f.OnboardCount);Assert.AreEqual(0,f.Dispatch());f.Advance(10);Assert.AreEqual(0,f.OnboardCount);Assert.IsTrue(d.Boats[0].DangRanh);Assert.AreEqual(2,d.Waiting().Count);Assert.AreEqual(1,f.Dispatch());}
    [TestMethod] public void InjuredPassengerPreventsExtraPickup()
    {var(d,f)=Sample();d.Records[0].CoNguoiBiThuong=true;f.Dispatch();f.Advance(20);Assert.AreEqual(4,f.OnboardCount);Assert.IsNull(f.Trips[0].Target);f.Advance(10);Assert.AreEqual(2,d.Waiting().Count);Assert.AreEqual(1,f.DeliveredTrips);}
    [TestMethod] public void CumulativeDelayLimitNotResetAfterEachPickup()
    {var(d,f)=Sample();f.MaxExtraMinutes=15;f.Dispatch();f.Advance(44);Assert.AreEqual(1,f.DeliveredTrips);Assert.AreEqual(1,d.Waiting().Count);Assert.AreEqual(3,d.Waiting()[0].Id);}
    [TestMethod] public void MidEdgeClosurePreservesPositionAndPeople()
    {var(d,f)=Sample();f.AllowDetour=false;f.PickOnReturn=false;f.Dispatch();f.Advance(21);var t=f.Trips[0];Assert.AreEqual(1d,t.EdgeElapsed,1e-7);Assert.AreEqual(4,t.Load);d.CapNhatDuong(2,60,true);f.Advance(10);Assert.AreEqual(MultiStopFleet.Phase.Blocked,t.State);Assert.AreEqual(1d,t.EdgeElapsed,1e-7);Assert.AreEqual(4,t.Load);Assert.IsFalse(t.Boat.DangRanh);d.CapNhatDuong(2,60,false);f.Advance(9);Assert.AreEqual(0,f.OnboardCount);Assert.IsTrue(d.Boats[0].DangRanh);}
    [TestMethod] public void AlternateStationIfHomeUnreachable()
    {var(d,f)=Sample();f.AllowDetour=false;f.PickOnReturn=false;f.Dispatch();f.Advance(20);d.CapNhatDuong(2,60,true);d.CapNhatNutBanDo(3,"Trạm D",300,100,true);f.Advance(2);Assert.AreEqual(0,f.OnboardCount);Assert.AreEqual(3,d.Boats[0].NutHienTai);Assert.AreEqual(0,f.HomeOf(d.Boats[0]));}
    [TestMethod] public void NoStationReachableKeepsPassengersUntilReopened()
    {var(d,f)=Sample();f.AllowDetour=false;f.PickOnReturn=false;f.Dispatch();f.Advance(20);d.CapNhatDuong(2,60,true);f.Advance(1);Assert.AreEqual(4,f.OnboardCount);Assert.AreEqual(MultiStopFleet.Phase.Blocked,f.Trips[0].State);d.CapNhatDuong(2,60,false);f.Advance(10);Assert.AreEqual(0,f.OnboardCount);}
    [TestMethod] public void CannotChangePassengerCountOnboardOrUnloadMidRoute()
    {var(d,f)=Sample();f.Dispatch();f.Advance(20);var t=f.Trips[0];Assert.ThrowsException<InvalidOperationException>(()=>f.Unload(t));Assert.ThrowsException<InvalidOperationException>(()=>d.TiepNhan(new(){Id=90,SoDienThoai=d.Records[0].SoDienThoai,NutGiaoId=2,SoNguoi=8,ThoiDiem=d.Now}));Assert.AreEqual(4,f.OnboardCount);Assert.AreEqual(3,d.Records.Count);}
    [TestMethod] public void ManualUnloadOnlyAtStation()
    {var(d,f)=Sample();f.AllowDetour=false;f.PickOnReturn=false;f.Dispatch();f.Advance(30,false);var t=f.Trips[0];Assert.AreEqual(MultiStopFleet.Phase.AwaitUnload,t.State);Assert.AreEqual(4,f.OnboardCount);Assert.IsFalse(t.Boat.DangRanh);f.Unload(t);Assert.AreEqual(0,f.OnboardCount);Assert.IsTrue(t.Boat.DangRanh);}
    [TestMethod] public void OversizeGroupStaysWaiting()
    {var(d,f)=Sample();d.Records[0].SoNguoi=9;f.Dispatch();Assert.AreEqual(TrangThaiTin.ChoXuLy,d.Records[0].TrangThai);Assert.IsTrue(d.Reason(1).Length>0);}
    [TestMethod] public void FairComparisonConservesAllGroups()
    {var a=MultiStopBenchmark.Run(20,3,42,false);var b=MultiStopBenchmark.Run(20,3,42,true);Assert.IsFalse(a.HitLimit);Assert.IsFalse(b.HitLimit);Assert.AreEqual(20,a.CompletedGroups);Assert.AreEqual(20,b.CompletedGroups);Assert.AreEqual(a.CompletedPeople,b.CompletedPeople);Assert.AreEqual(0,a.Onboard);Assert.AreEqual(0,b.Onboard);}
    [TestMethod] public void LegacyCompletionCannotBypassFleet()
    {var(d,f)=Sample();f.Dispatch();Assert.ThrowsException<InvalidOperationException>(()=>d.HoanThanh(1,1));Assert.AreEqual(TrangThaiTin.DaDieuPhoi,d.Records[0].TrangThai);}
}
