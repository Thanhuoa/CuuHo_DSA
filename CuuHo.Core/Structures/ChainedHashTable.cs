using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Structures;

/// <summary>Bảng băm móc xích; tăng số bucket khi hệ số tải vượt 0,75.</summary>
public sealed class ChainedHashTable<TKey,TValue> : IBangBam<TKey,TValue> where TKey : notnull
{
    private sealed class Node
    {
        public TKey Key; public TValue Value; public Node? Next;
        public Node(TKey key, TValue value, Node? next) { Key = key; Value = value; Next = next; }
    }
    private Node?[] buckets;
    private readonly IEqualityComparer<TKey> comparer;
    public int SoLuong { get; private set; }
    public int BucketCount => buckets.Length;
    public ChainedHashTable(int capacity = 8, IEqualityComparer<TKey>? comparer = null)
    { if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity)); buckets = new Node?[capacity]; this.comparer = comparer ?? EqualityComparer<TKey>.Default; }
    public (TKey Key,TValue Value)[][] Snapshot()
    { var result=new (TKey Key,TValue Value)[buckets.Length][]; for(int i=0;i<buckets.Length;i++){var row=new List<(TKey Key,TValue Value)>();for(var p=buckets[i];p!=null;p=p.Next)row.Add((p.Key,p.Value));result[i]=row.ToArray();}return result; }
    private int Index(TKey key) { ArgumentNullException.ThrowIfNull(key); return (int)((uint)comparer.GetHashCode(key) % (uint)buckets.Length); }
    public void GanGiaTri(TKey khoa, TValue giaTri)
    {
        int i = Index(khoa);
        for (Node? p = buckets[i]; p != null; p = p.Next)
            if (comparer.Equals(p.Key, khoa)) { p.Value = giaTri; return; }
        if ((SoLuong + 1L) * 4 > buckets.Length * 3L) { Rehash(); i = Index(khoa); }
        buckets[i] = new Node(khoa, giaTri, buckets[i]); SoLuong++;
    }
    public bool ThuTim(TKey khoa, out TValue giaTri)
    {
        for (Node? p = buckets[Index(khoa)]; p != null; p = p.Next)
            if (comparer.Equals(p.Key, khoa)) { giaTri = p.Value; return true; }
        giaTri = default!; return false;
    }
    public bool Xoa(TKey khoa)
    {
        int i = Index(khoa); Node? prev = null;
        for (Node? p = buckets[i]; p != null; p = p.Next)
        {
            if (comparer.Equals(p.Key, khoa)) { if (prev == null) buckets[i] = p.Next; else prev.Next = p.Next; SoLuong--; return true; }
            prev = p;
        }
        return false;
    }
    private void Rehash()
    {
        var old = buckets; buckets = new Node?[checked(old.Length * 2)];
        foreach (var first in old)
        {
            Node? p = first;
            while (p != null) { var next = p.Next; int i = Index(p.Key); p.Next = buckets[i]; buckets[i] = p; p = next; }
        }
    }
}
