using System;
using CuuHo.Core.Data;
using CuuHo.Core.Structures;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;
[TestClass] public class ReplayLabTests
{
 [TestMethod] public void ReplayKeepsLatest300(){var h=new ReplayHistory();for(int i=0;i<305;i++)h.Add(new(DateTime.UnixEpoch.AddMinutes(i),100,100,0,0,0,0,[],[],[],[]));var a=h.Snapshot();Assert.AreEqual(300,a.Length);Assert.AreEqual(DateTime.UnixEpoch.AddMinutes(5),a[0].Time);Assert.AreEqual(DateTime.UnixEpoch.AddMinutes(304),a[^1].Time);}
 [TestMethod] public void QueueSnapshotWrapsAndDoesNotRemove(){var q=new CircularQueue<int>(3);q.Them(1);q.Them(2);q.Them(3);q.ThuLay(out _);q.Them(4);CollectionAssert.AreEqual(new[]{2,3,4},q.Snapshot());Assert.AreEqual(3,q.SoLuong);}
 [TestMethod] public void HeapSnapshotPreservesRoot(){var h=new MaxHeap<int>();h.Them(1,2);h.Them(2,9);Assert.AreEqual(2,h.Snapshot()[0].Item);Assert.AreEqual(2,h.SoLuong);}
 [TestMethod] public void HashSnapshotShowsCollision(){var h=new ChainedHashTable<int,int>(4);h.GanGiaTri(1,10);h.GanGiaTri(5,20);Assert.AreEqual(2,h.Snapshot()[1].Length);Assert.AreEqual(2,h.SoLuong);}
}
