using System;
using System.Collections.Generic;
using System.IO;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Algorithms;
using CuuHo.Core.Graph;
using CuuHo.Core.Dispatch;
namespace CuuHo.Core.Data;
public sealed class Scenario
{
    public RescueDispatcher Dispatcher {get;init;}=null!;
    public HangCuuTro[] Supplies {get;init;}=null!;
    public List<TinCauCuu> Events {get;init;}=null!;
    public List<(string Text,MucKhanCap Label)> TestData {get;init;}=null!;
    public static Scenario Load(string folder)
    {
        var reader=new CsvReader();string P(string f)=>Path.Combine(folder,f);var graph=new RescueGraph();
        foreach(var n in reader.DocNutGiao(P("nodes.csv")))graph.ThemNut(n);foreach(var r in reader.DocDoanDuong(P("roads.csv")))graph.ThemDuong(r);
        var boats=reader.DocXuong(P("boats.csv"));var events=reader.DocTin(P("requests.csv"));var ai=new NaiveBayesClassifier();var train=reader.DocAI(P("ai_train.csv"));var texts=new string[train.Count];var labels=new MucKhanCap[train.Count];for(int i=0;i<train.Count;i++){texts[i]=train[i].Text;labels[i]=train[i].Label;}ai.HuanLuyen(texts,labels);
        for(int i=1;i<events.Count;i++)if(events[i].ThoiDiem<events[i-1].ThoiDiem)throw new FormatException("requests.csv phải theo thời gian tăng dần");
        var dispatcher=new RescueDispatcher(graph,boats,ai,events.Count==0?DateTime.UnixEpoch:events[0].ThoiDiem);
        foreach(var t in events){dispatcher.AdvanceTo(t.ThoiDiem);dispatcher.TiepNhan(t);}
        var supplies=reader.DocHang(P("supplies.csv"));foreach(var h in supplies)if(h.KhoiLuong<0||h.GiaTriUuTien<0)throw new FormatException("Hàng cứu trợ không hợp lệ");
        return new(){Dispatcher=dispatcher,Supplies=supplies.ToArray(),Events=events,TestData=reader.DocAI(P("ai_test.csv"))};
    }
}
