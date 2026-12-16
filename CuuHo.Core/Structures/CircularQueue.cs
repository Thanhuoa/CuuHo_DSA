using System;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Structures;

/// <summary>Hàng đợi FIFO dùng mảng vòng, tự tăng dung lượng.</summary>
public sealed class CircularQueue<T> : IHangDoi<T>
{
    private T[] items;
    private int head;
    public int SoLuong { get; private set; }
    public CircularQueue(int capacity = 4) { if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity)); items = new T[capacity]; }
    public T[] Snapshot() { var result=new T[SoLuong]; for(int i=0;i<SoLuong;i++)result[i]=items[(head+i)%items.Length]; return result; }
    public void Them(T item)
    {
        if (SoLuong == items.Length)
        {
            var next = new T[checked(items.Length * 2)];
            for (int i = 0; i < SoLuong; i++) next[i] = items[(head + i) % items.Length];
            items = next; head = 0;
        }
        items[(head + SoLuong) % items.Length] = item; SoLuong++;
    }
    public bool ThuLay(out T item)
    {
        if (SoLuong == 0) { item = default!; return false; }
        item = items[head]; items[head] = default!; head = (head + 1) % items.Length; SoLuong--; return true;
    }
}
