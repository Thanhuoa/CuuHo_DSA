using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Algorithms;
namespace CuuHo.Tests;
[TestClass] public class AlgorithmTests
{
    [DataTestMethod][DataRow(3,2,1)][DataRow(1,2,3)][DataRow(3,1,2)][DataRow(1,3,2)] public void AvlRotationsAndDuplicate(int a,int b,int c){var tree=new AvlTree();var t=DateTime.UnixEpoch;Assert.AreEqual(0,tree.TraCuu(t,t).Count);tree.Ghi(t,a,"a");tree.Ghi(t,b,"b");tree.Ghi(t,c,"c");tree.Ghi(t,b,"duplicate");Assert.AreEqual(2,tree.Height);Assert.IsTrue(tree.IsBalanced());var result=tree.TraCuu(t,t);Assert.AreEqual(4,result.Count);Assert.IsTrue(result[0].Contains("#1"));Assert.IsTrue(result[3].Contains("#3"));}
    [TestMethod] public void KnapsackMatchesExhaustive(){var solver=new KnapsackSolver();var items=new[]{new HangCuuTro{KhoiLuong=2,GiaTriUuTien=6},new HangCuuTro{KhoiLuong=3,GiaTriUuTien=10},new HangCuuTro{KhoiLuong=4,GiaTriUuTien=12},new HangCuuTro{KhoiLuong=0,GiaTriUuTien=1}};for(int cap=0;cap<10;cap++){int best=0;for(int mask=0;mask<(1<<items.Length);mask++){int w=0,v=0;for(int i=0;i<items.Length;i++)if((mask&(1<<i))!=0){w+=items[i].KhoiLuong;v+=items[i].GiaTriUuTien;}if(w<=cap)best=Math.Max(best,v);}var got=solver.ChonHang(items,cap);int gw=0,gv=0;foreach(var h in got){gw+=h.KhoiLuong;gv+=h.GiaTriUuTien;}Assert.IsTrue(gw<=cap);Assert.AreEqual(best,gv);}Assert.AreEqual(0,solver.ChonHang(Array.Empty<HangCuuTro>(),0).Count);}
    [TestMethod] public void NaiveBayesLaplaceUnknownAndRetrain(){var model=new NaiveBayesClassifier();Assert.AreEqual(MucKhanCap.Thap,model.DuDoan(""));model.HuanLuyen(new[]{"nước nước","sơ tán sơ tán","thương thương"},new[]{MucKhanCap.Thap,MucKhanCap.TrungBinh,MucKhanCap.Cao});Assert.AreEqual(MucKhanCap.Cao,model.DuDoan("thương"));Assert.AreEqual(MucKhanCap.Thap,model.DuDoan("nước nước zzz"));Assert.AreEqual(MucKhanCap.Cao,model.DuDoan("zzz"));model.HuanLuyen(new[]{"thương thương","sơ tán sơ tán","nước nước"},new[]{MucKhanCap.Thap,MucKhanCap.TrungBinh,MucKhanCap.Cao});Assert.AreEqual(MucKhanCap.Thap,model.DuDoan("thương"));}
}
