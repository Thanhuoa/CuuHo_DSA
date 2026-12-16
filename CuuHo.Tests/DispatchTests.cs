using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Data;
using CuuHo.Core.Dispatch;
namespace CuuHo.Tests;
[TestClass] public class DispatchTests
{
    private static Scenario Sample()=>Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data"));
    [TestMethod] public void FullScenarioKeepsUnreachableAndNoStale(){var d=Sample().Dispatcher;Assert.AreEqual(3,d.Records.Count);d.AdvanceTo(d.Now.AddMinutes(17));Assert.AreEqual(1,d.Waiting()[0].Id);Assert.AreEqual(4,d.Waiting()[0].SoNguoi);Assert.AreEqual(MucKhanCap.Cao,PriorityCalculator.Level(d.Waiting()[0]));Assert.IsTrue(d.DieuPhoiTiepTheo(out var t,out var b,out var r));Assert.AreEqual(1,t.Id);Assert.AreEqual(1,b.Id);Assert.AreEqual(10d,r.TongPhut);d.HoanThanh(t.Id,b.Id);Assert.IsTrue(d.DieuPhoiTiepTheo(out t,out b,out r));Assert.AreEqual(2,t.Id);Assert.AreEqual(3,b.Id);Assert.AreEqual(13d,r.TongPhut);d.HoanThanh(t.Id,b.Id);Assert.IsFalse(d.DieuPhoiTiepTheo(out _,out _,out _));Assert.AreEqual(1,d.Waiting().Count);Assert.AreEqual(4,d.Waiting()[0].Id);Assert.IsTrue(d.Reason(4).Length>0);}
    [TestMethod] public void UnreachableHighDoesNotBlockAndReview(){var d=Sample().Dispatcher;d.TiepNhan(new(){Id=100,SoDienThoai="0000000003",NutGiaoId=5,X=400,Y=100,SoNguoi=50,CoNguoiBiThuong=true,CoTreEm=true,CoNguoiGia=true,MucNuocCm=500,ThoiDiem=d.Now,NoiDung="thương"});Assert.AreEqual(4,d.Waiting()[0].Id);Assert.IsTrue(d.DieuPhoiTiepTheo(out var t,out var b,out _));Assert.AreEqual(1,t.Id);d.CapNhatDuong(2,0,true);Assert.ThrowsException<InvalidOperationException>(()=>d.HoanThanh(t.Id,b.Id));d.Review(t.Id,b.Id);d.HoanThanh(t.Id,b.Id);Assert.AreEqual(2,d.Waiting().Count);}
    [TestMethod] public void DuplicateAfterCompletionCreatesNewRecord(){var d=Sample().Dispatcher;Assert.IsTrue(d.DieuPhoiTiepTheo(out var t,out var b,out _));d.HoanThanh(t.Id,b.Id);d.TiepNhan(new(){Id=9,SoDienThoai=t.SoDienThoai,NutGiaoId=2,X=200,SoNguoi=1,ThoiDiem=d.Now});Assert.AreEqual(4,d.Records.Count);Assert.AreEqual(TrangThaiTin.DaCuu,t.TrangThai);}
    [TestMethod] public void InjuredAlwaysHighEvenWhenAiLow(){var t=new TinCauCuu{CoNguoiBiThuong=true,NhanAI=MucKhanCap.Thap,SoNguoi=1,ThoiDiem=DateTime.UnixEpoch};t.DiemUuTien=new PriorityCalculator().TinhDiem(t,t.ThoiDiem);Assert.AreEqual(MucKhanCap.Cao,PriorityCalculator.Level(t));}
    [TestMethod] public void CancelAndReplayPreserveRecord(){var d=Sample().Dispatcher;Assert.IsTrue(d.DieuPhoiTiepTheo(out var t,out var b,out _));d.Cancel(t.Id,b.Id);Assert.AreEqual(TrangThaiTin.ChoXuLy,t.TrangThai);Assert.IsTrue(b.DangRanh);d.TiepNhan(new(){Id=1,SoDienThoai="999",SoNguoi=8,ThoiDiem=d.Now});Assert.AreEqual(3,d.Records.Count);Assert.AreEqual(1,d.Waiting()[0].Id);}
    [TestMethod] public void FifoAndHeapUseIdenticalDataset(){var a=SimulationEngine.Run(25,3,42);var b=SimulationEngine.Run(25,3,42,true);Assert.AreEqual(25,a.Completed);Assert.AreEqual(25,b.Completed);Assert.AreEqual(0,a.Waiting);Assert.AreEqual(0,b.Waiting);}
}
