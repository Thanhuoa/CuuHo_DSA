using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CuuHo.Core.Structures;
namespace CuuHo.Tests;
[TestClass] public class MaxHeapTests
{
    [TestMethod] public void UpdateBothDirectionsNoStale(){var h=new MaxHeap<(int Id,string Text)>(x=>x.Id,(a,b)=>a.Id.CompareTo(b.Id));Assert.IsFalse(h.ThuLay(out _,out _));h.Them((1,"old"),5);h.Them((2,"b"),8);h.Them((1,"new"),10);h.Them((2,"newer"),1);Assert.AreEqual(2,h.SoLuong);Assert.IsTrue(h.ThuLay(out var a,out double p));Assert.AreEqual((1,"new"),a);Assert.AreEqual(10d,p);Assert.IsTrue(h.ThuLay(out a,out p));Assert.AreEqual((2,"newer"),a);Assert.IsFalse(h.ThuLay(out _,out _));Assert.ThrowsException<ArgumentOutOfRangeException>(()=>h.Them((3,"x"),double.NaN));}
    [TestMethod] public void BuildAndUpdateMatchesSorted(){var h=new MaxHeap<int>(x=>x,(a,b)=>a.CompareTo(b));var source=new List<(int,double)>();for(int i=0;i<300;i++)source.Add((i,i%17));h.Build(source);h.Them(20,999);source[20]=(20,999);source.Sort((a,b)=>{int c=b.Item2.CompareTo(a.Item2);return c==0?a.Item1.CompareTo(b.Item1):c;});foreach(var x in source){Assert.IsTrue(h.ThuLay(out int v,out double p));Assert.AreEqual(x,(v,p));}Assert.IsFalse(h.ThuLay(out _,out _));}
}
