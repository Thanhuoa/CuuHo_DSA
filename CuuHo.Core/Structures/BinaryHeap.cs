using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Structures;

/// <summary>Heap nhị phân dùng List làm mảng; có tùy chọn chỉ mục ID.</summary>
public class BinaryHeap<T> : IHangUuTien<T>
{
    private readonly List<(T Item, double Priority)> items = new();
    private readonly bool max;
    private readonly Func<T,int>? key;
    private readonly Comparison<T>? tie;
    private ChainedHashTable<int,int> positions = new();
    protected BinaryHeap(bool max, Func<T,int>? key = null, Comparison<T>? tie = null) { this.max = max; this.key = key; this.tie = tie; }
    public int SoLuong => items.Count;
    public (T Item,double Priority)[] Snapshot()=>items.ToArray();
    private bool Better(int a, int b)
    {
        int c = items[a].Priority.CompareTo(items[b].Priority);
        if (c != 0) return max ? c > 0 : c < 0;
        return tie != null && tie(items[a].Item, items[b].Item) < 0;
    }
    private void Record(int i) { if (key != null) positions.GanGiaTri(key(items[i].Item), i); }
    private void Swap(int a, int b) { (items[a], items[b]) = (items[b], items[a]); Record(a); Record(b); }
    private void Up(int i) { while (i > 0) { int p = (i - 1) / 2; if (!Better(i,p)) break; Swap(i,p); i=p; } }
    private void Down(int i)
    {
        while (i < items.Count / 2) { int a=2*i+1,b=a+1; if (b<items.Count && Better(b,a)) a=b; if (!Better(a,i)) break; Swap(a,i); i=a; }
    }
    private static void Validate(double p) { if (!double.IsFinite(p)) throw new ArgumentOutOfRangeException(nameof(p)); }
    public void Them(T item, double doUuTien)
    {
        Validate(doUuTien);
        // Cùng ID: ghi đè tại chỗ, không giữ bản cũ.
        if (key != null && positions.ThuTim(key(item), out int i)) { items[i]=(item,doUuTien); if(i>0 && Better(i,(i-1)/2)) Up(i); else Down(i); return; }
        items.Add((item,doUuTien)); Record(items.Count-1); Up(items.Count-1);
    }
    // Xem đầu heap mà không xóa, dùng cho lịch sự kiện.
    public bool TryPeek(out T item, out double doUuTien)
    {
        if(items.Count==0){item=default!;doUuTien=0;return false;}
        (item,doUuTien)=items[0];return true;
    }
    public bool ThuLay(out T item, out double doUuTien)
    {
        if(items.Count==0) { item=default!; doUuTien=0; return false; }
        (item,doUuTien)=items[0]; if(key!=null) positions.Xoa(key(item));
        int last=items.Count-1;
        if(last==0) { items.RemoveAt(0); return true; }
        items[0]=items[last]; items.RemoveAt(last); Record(0); Down(0); return true;
    }
    /// <summary>Xây lại heap từ danh sách có ID duy nhất; O(n) kỳ vọng.</summary>
    public void Build(List<(T Item,double Priority)> source)
    {
        var newPositions = new ChainedHashTable<int,int>();
        for(int i=0;i<source.Count;i++) { Validate(source[i].Priority); if(key!=null) { int id=key(source[i].Item); if(newPositions.ThuTim(id,out _)) throw new ArgumentException("ID trùng"); newPositions.GanGiaTri(id,i); } }
        items.Clear(); items.AddRange(source); positions=newPositions;
        for(int i=items.Count/2-1;i>=0;i--) Down(i);
    }
}
