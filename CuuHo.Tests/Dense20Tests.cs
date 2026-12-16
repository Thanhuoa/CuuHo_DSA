using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CuuHo.Core.Data;
using CuuHo.Core.Graph;
using CuuHoLuLut.Contracts;
namespace CuuHo.Tests;

[TestClass]
public class Dense20Tests
{
    private static Scenario Sample()=>Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data","Dense20"));
    [TestMethod]
    public void LoadDenseFixtureAndMergeDuplicate()
    {
        var s=Sample();var d=s.Dispatcher;
        Assert.AreEqual(20,d.Graph.SoNut);Assert.AreEqual(37,d.Graph.Roads.Count);
        Assert.AreEqual(6,d.Boats.Count);Assert.AreEqual(13,s.Events.Count);Assert.AreEqual(12,d.Records.Count);
        int people=0;foreach(var t in d.Records)people+=t.SoNguoi;
        Assert.AreEqual(41,people);Assert.AreEqual(1,d.Records[0].Id);Assert.AreEqual(4,d.Records[0].SoNguoi);
    }
    [TestMethod]
    public void IsolationChangesWithDepthAndOpeningRoad()
    {
        var d=Sample().Dispatcher;var bfs=new MultiSourceBfs();
        var small=new Xuong{MucNuocToiThieuCm=15};var large=new Xuong{MucNuocToiThieuCm=30};
        CollectionAssert.AreEqual(new[]{18,19},bfs.TimNutCoLap(d.Graph,small));
        CollectionAssert.AreEqual(new[]{14,18,19},bfs.TimNutCoLap(d.Graph,large));
        d.CapNhatThongTinDuongBanDo(26,10,50,false);
        Assert.AreEqual(0,bfs.TimNutCoLap(d.Graph,small).Count);
        CollectionAssert.AreEqual(new[]{14},bfs.TimNutCoLap(d.Graph,large));
    }
    [TestMethod]
    public void DijkstraMatchesFloydWarshallForAllPairs()
    {
        var g=Sample().Dispatcher.Graph;int n=g.SoNut;var solver=new Dijkstra();
        foreach(int depth in new[]{15,30,50,90})
        {
            var boat=new Xuong{MucNuocToiThieuCm=depth};var dist=new double[n,n];
            for(int i=0;i<n;i++)for(int j=0;j<n;j++)dist[i,j]=i==j?0:double.PositiveInfinity;
            foreach(var r in g.Roads)if(!r.BiChan&&r.MucNuocCm>=depth)
                dist[r.TuNut,r.DenNut]=dist[r.DenNut,r.TuNut]=Math.Min(dist[r.TuNut,r.DenNut],r.ThoiGianPhut);
            for(int k=0;k<n;k++)for(int i=0;i<n;i++)for(int j=0;j<n;j++)dist[i,j]=Math.Min(dist[i,j],dist[i,k]+dist[k,j]);
            for(int i=0;i<n;i++)for(int j=0;j<n;j++)
            {
                var route=solver.TimDuong(g,i,j,boat);
                Assert.AreEqual(double.IsFinite(dist[i,j]),route.TimThay,$"{depth}cm: {i}->{j}");
                if(route.TimThay)Assert.AreEqual(dist[i,j],route.TongPhut,1e-9);
            }
        }
    }
    [TestMethod]
    public void UnreachableAndOversizedRequestsRemainWaiting()
    {
        var d=Sample().Dispatcher;int assigned=0;
        while(d.DieuPhoiTiepTheo(out var t,out var b,out var route))
        {
            Assert.IsTrue(route.TimThay);Assert.IsTrue(b.SucChua>=t.SoNguoi);
            Assert.IsFalse(t.NutGiaoId==18||t.NutGiaoId==19||t.SoNguoi==9);
            d.HoanThanh(t.Id,b.Id);assigned++;Assert.IsTrue(assigned<=12);
        }
        Assert.IsTrue(assigned>0);int count=0;foreach(var t in d.Waiting())if(t.NutGiaoId==18||t.NutGiaoId==19||t.SoNguoi==9)count++;
        Assert.AreEqual(3,count);
    }
}
