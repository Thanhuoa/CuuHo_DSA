using System;
using CuuHo.Core.Algorithms;
using CuuHo.Core.Graph;
using CuuHoLuLut.Contracts;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;
[TestClass] public class AdvancedLabTests
{
    [DataTestMethod]
    [DataRow(30,20,10,"LL")][DataRow(10,20,30,"RR")][DataRow(30,10,20,"LR")][DataRow(10,30,20,"RL")]
    public void AvlTraceRotation(int a,int b,int c,string expected)
    {var t=new AvlTree();var time=DateTime.UnixEpoch;t.GhiWithTrace(time,a,"a");t.GhiWithTrace(time,b,"b");var trace=t.GhiWithTrace(time,c,"c");Assert.AreEqual(1,trace.Length);StringAssert.StartsWith(trace[0],expected);var view=t.Snapshot();Assert.AreEqual(20,view[0].Id);Assert.AreEqual(0,view[0].Balance);Assert.IsTrue(t.IsBalanced());t.GhiWithTrace(time,20,"duplicate");Assert.AreEqual(2,t.Snapshot()[0].Events);Assert.AreEqual(3,view.Length);Assert.AreEqual(1,view[0].Events);}
    [TestMethod] public void BfsTraceMatchesNormalAndDepth()
    {var g=new RescueGraph();for(int i=0;i<6;i++)g.ThemNut(new(){Id=i,LaTramCuuHo=i==0||i==4});g.ThemDuong(new(){Id=1,TuNut=0,DenNut=1,MucNuocCm=60});g.ThemDuong(new(){Id=2,TuNut=1,DenNut=2,MucNuocCm=20});g.ThemDuong(new(){Id=3,TuNut=2,DenNut=3,MucNuocCm=60});g.ThemDuong(new(){Id=4,TuNut=4,DenNut=2,MucNuocCm=60,BiChan=true});var b=new Xuong{MucNuocToiThieuCm=30};var solver=new MultiSourceBfs();var trace=solver.Trace(g,b);CollectionAssert.AreEqual(new[]{2,3,5},trace.Isolated);CollectionAssert.AreEqual(solver.TimNutCoLap(g,b).ToArray(),trace.Isolated);CollectionAssert.AreEqual(new[]{0,4},trace.Sources);CollectionAssert.AreEqual(new[]{0,1,-1,-1,0,-1},trace.Steps[^1].Levels);g.CapNhatDuong(4,60,false);CollectionAssert.AreEqual(new[]{5},solver.Trace(g,b).Isolated);}
    [TestMethod] public void BfsTraceWithoutSources(){var g=new RescueGraph();g.ThemNut(new(){Id=0});var trace=new MultiSourceBfs().Trace(g,new());Assert.AreEqual(0,trace.Steps.Length);CollectionAssert.AreEqual(new[]{0},trace.Isolated);}
    [TestMethod] public void KnapsackTraceMatchesNormalIncludingZeroWeight()
    {var items=new HangCuuTro[]{new(){KhoiLuong=2,GiaTriUuTien=6},new(){KhoiLuong=3,GiaTriUuTien=10},new(){KhoiLuong=4,GiaTriUuTien=12},new(){KhoiLuong=0,GiaTriUuTien=1}};var s=new KnapsackSolver();for(int w=0;w<=9;w++){var trace=s.Trace(items,w);CollectionAssert.AreEqual(s.ChonHang(items,w),trace.Selected);long sum=0;foreach(var i in trace.SelectedIndices)sum+=items[i].GiaTriUuTien;Assert.AreEqual(sum,trace.Table[items.Length,w]);}Assert.AreEqual(17L,s.Trace(items,5).Table[4,5]);}
    [TestMethod] public void SpatialTraceMatchesNormalAndNegativeCell()
    {var g=new SpatialHashGrid(100);g.Them(new(){Id=1,X=-1,Y=0});g.Them(new(){Id=2,X=50,Y=50});g.Them(new(){Id=3,X=100,Y=100});var a=g.Trace(0,0,100);CollectionAssert.AreEqual(g.TimGan(0,0,100),a.Matches);Assert.AreEqual(2,a.Matches.Count);Assert.AreEqual(-1L,g.Snapshot()[0].X);Assert.AreEqual(2,g.Trace(0,0,100).Matches.Count);Assert.AreEqual(3,g.Trace(0,0,10000).Matches.Count);}
    [TestMethod] public void BayesTraceReconstructsScoresAndIgnoresUnknown()
    {var n=new NaiveBayesClassifier();n.HuanLuyen(new[]{"nước nước","sơ tán","thương thương"},new[]{MucKhanCap.Thap,MucKhanCap.TrungBinh,MucKhanCap.Cao});var t=n.Trace("thương thương zzz");Assert.AreEqual(n.DuDoan("thương thương zzz"),t.Label);Assert.AreEqual(MucKhanCap.Cao,t.Label);Assert.IsFalse(t.Words[2].Known);for(int c=0;c<3;c++){double sum=t.Priors[c];foreach(var w in t.Words)sum+=w.LogContribution[c];Assert.AreEqual(t.Scores[c],sum,1e-12);}t.Documents[2]=0;Assert.AreEqual(1,n.Trace("thương").Documents[2]);Assert.AreEqual(MucKhanCap.Cao,n.Trace("zzz").Label);}
}
