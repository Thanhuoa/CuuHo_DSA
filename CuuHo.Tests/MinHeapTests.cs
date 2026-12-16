using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CuuHo.Core.Structures;
namespace CuuHo.Tests;
[TestClass] public class MinHeapTests
{
    [TestMethod] public void MatchesPriorityQueueIncludingDuplicates(){var h=new MinHeap<int>();var q=new PriorityQueue<int,int>();Assert.IsFalse(h.ThuLay(out _,out _));var rnd=new Random(1);for(int i=0;i<300;i++){int p=rnd.Next(30);h.Them(i%12,p);q.Enqueue(i%12,p);}while(q.TryDequeue(out _,out int expected)){Assert.IsTrue(h.ThuLay(out _,out double p));Assert.AreEqual((double)expected,p);}Assert.IsFalse(h.ThuLay(out _,out _));}
}
