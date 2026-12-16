using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CuuHo.Core.Structures;
namespace CuuHo.Tests;
[TestClass] public class ChainedHashTableTests
{
    private sealed class Collision:IEqualityComparer<int>{public bool Equals(int x,int y)=>x==y;public int GetHashCode(int x)=>int.MinValue;}
    [TestMethod] public void CollisionOverwriteRehashDelete(){var h=new ChainedHashTable<int,int>(2,new Collision());var d=new Dictionary<int,int>();Assert.IsFalse(h.ThuTim(1,out _));Assert.IsFalse(h.Xoa(1));for(int i=0;i<100;i++){h.GanGiaTri(i,i*2);d[i]=i*2;}Assert.IsTrue(h.BucketCount>2);h.GanGiaTri(20,-1);d[20]=-1;for(int i=0;i<100;i+=3){Assert.AreEqual(d.Remove(i),h.Xoa(i));}Assert.AreEqual(d.Count,h.SoLuong);foreach(var kv in d){Assert.IsTrue(h.ThuTim(kv.Key,out int v));Assert.AreEqual(kv.Value,v);}}
}
