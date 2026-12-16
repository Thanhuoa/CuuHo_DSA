using System;
namespace CuuHo.Core.Structures;
public sealed class MinHeap<T> : BinaryHeap<T>
{
    public MinHeap(Comparison<T>? tie = null) : base(false,null,tie) { }
}
