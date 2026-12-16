using System;
namespace CuuHo.Core.Structures;
public sealed class MaxHeap<T> : BinaryHeap<T>
{
    public MaxHeap(Func<T,int>? key = null, Comparison<T>? tie = null) : base(true,key,tie) { }
}
