using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CuuHo.Core.Data;
using CuuHo.Core.Graph;
using CuuHoLuLut.Contracts;
namespace CuuHo.Tests;
[TestClass] public class MapEditorTests
{
    private static Scenario Sample()=>Scenario.Load(Path.Combine(AppContext.BaseDirectory,"Data"));
    [TestMethod] public void ConnectIsolatedAreaAndDispatchAll()
    {
        var d=Sample().Dispatcher;
        Assert.IsTrue(new MultiSourceBfs().TimNutCoLap(d.Graph,new Xuong{MucNuocToiThieuCm=30}).Contains(5));
        d.ThemDuongBanDo(4,5,5,60,false);
        Assert.IsFalse(new MultiSourceBfs().TimNutCoLap(d.Graph,new Xuong{MucNuocToiThieuCm=30}).Contains(5));
        Assert.AreEqual(5d,new Dijkstra().TimDuong(d.Graph,5,4,new Xuong{MucNuocToiThieuCm=50}).TongPhut);
        int assigned=0;while(d.DieuPhoiTiepTheo(out _,out _,out _))assigned++;
        Assert.AreEqual(3,assigned);Assert.AreEqual(0,d.Waiting().Count);
    }
    [TestMethod] public void AddNodeAndMoveExistingReindexesSpatialGrid()
    {
        var d=Sample().Dispatcher;d.ThemNutBanDo("Khu G",500,200,false);Assert.AreEqual(7,d.Graph.SoNut);
        d.CapNhatNutBanDo(2,"Khu C mới",700,0,false);
        Assert.AreEqual(700d,d.Records[0].X);Assert.AreEqual(0,d.Grid.TimGan(200,0,0).Count);Assert.AreEqual(1,d.Grid.TimGan(700,0,0).Count);
        Assert.ThrowsException<ArgumentException>(()=>d.ThemDuongBanDo(6,6,2,50,false));
        Assert.ThrowsException<ArgumentException>(()=>d.ThemDuongBanDo(1,0,2,50,false));
    }
    [TestMethod] public void EditTimeFlagsMissionAndReviewFindsNewRoute()
    {
        var d=Sample().Dispatcher;Assert.IsTrue(d.DieuPhoiTiepTheo(out var t,out var b,out var path));Assert.AreEqual(10d,path.TongPhut);
        d.CapNhatThongTinDuongBanDo(2,20,50,false);Assert.IsTrue(d.Missions[0].NeedsReview);
        Assert.ThrowsException<InvalidOperationException>(()=>d.HoanThanh(t.Id,b.Id));d.Review(t.Id,b.Id);
        Assert.AreEqual(15d,d.Missions[0].Route.TongPhut);Assert.AreEqual(3,d.Records.Count);
    }
    [TestMethod] public void ExportRoundTripPreservesMap()
    {
        var d=Sample().Dispatcher;d.ThemNutBanDo("Khu G, \"mới\"",500.125,-20.5,false);d.ThemDuongBanDo(5,6,2.75,70,true);
        string folder=Path.Combine(Path.GetTempPath(),"cuuho-map-"+Guid.NewGuid().ToString("N"));
        try{MapCsvWriter.Write(d.Graph,folder);var reader=new CsvReader();var nodes=reader.DocNutGiao(Path.Combine(folder,"nodes.csv"));var roads=reader.DocDoanDuong(Path.Combine(folder,"roads.csv"));Assert.AreEqual(7,nodes.Count);Assert.AreEqual("Khu G, \"mới\"",nodes[6].Ten);Assert.AreEqual(500.125,nodes[6].X);Assert.AreEqual(6,roads.Count);Assert.AreEqual(2.75,roads[5].ThoiGianPhut);Assert.IsTrue(roads[5].BiChan);}
        finally{if(Directory.Exists(folder))Directory.Delete(folder,true);}
    }
}
