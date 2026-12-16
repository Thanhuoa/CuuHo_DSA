using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CuuHo.Core.Structures;
namespace CuuHo.Tests;
[TestClass] public class CircularQueueTests
{
    [TestMethod] public void EmptyWrapGrowMatchesStandard(){var q=new CircularQueue<int>(3);var oracle=new Queue<int>();Assert.IsFalse(q.ThuLay(out _));for(int i=0;i<100;i++){q.Them(i);oracle.Enqueue(i);if(i%3==0){Assert.IsTrue(q.ThuLay(out int v));Assert.AreEqual(oracle.Dequeue(),v);}}while(oracle.Count>0){Assert.IsTrue(q.ThuLay(out int v));Assert.AreEqual(oracle.Dequeue(),v);}Assert.IsFalse(q.ThuLay(out _));Assert.AreEqual(0,q.SoLuong);}
}
