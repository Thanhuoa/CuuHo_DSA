using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Algorithms;
/// <summary>AVL theo khóa (thời điểm, ID); mỗi khóa lưu nhiều sự kiện.</summary>
public sealed record AvlNodeView(string Path, DateTime Time, int Id, int Height, int Balance, int Events);
public sealed class AvlTree : INhatKy
{
    private sealed class Node
    {
        public DateTime Time; public int Id, Height=1; public List<string> Events=new(); public Node? Left,Right;
        public Node(DateTime t,int id,string e) { Time=t; Id=id; Events.Add(e); }
    }
    private Node? root;
    public int Height=>H(root);
    private static int H(Node? n)=>n?.Height??0;
    private static void Fix(Node n)=>n.Height=1+Math.Max(H(n.Left),H(n.Right));
    private static int Balance(Node n)=>H(n.Left)-H(n.Right);
    private static Node RotateRight(Node a) { var b=a.Left!; a.Left=b.Right; b.Right=a; Fix(a);Fix(b);return b; }
    private static Node RotateLeft(Node a) { var b=a.Right!; a.Right=b.Left; b.Left=a; Fix(a);Fix(b);return b; }
    private static Node Insert(Node? n,DateTime t,int id,string e,List<string>? rotations=null)
    {
        if(n==null) return new(t,id,e);
        int c=t.CompareTo(n.Time); if(c==0)c=id.CompareTo(n.Id);
        if(c==0){n.Events.Add(e);return n;}
        if(c<0)n.Left=Insert(n.Left,t,id,e,rotations);else n.Right=Insert(n.Right,t,id,e,rotations);
        Fix(n); int bal=Balance(n);
        if(bal>1){bool lr=Balance(n.Left!)<0;rotations?.Add($"{(lr?"LR":"LL")} tại #{n.Id}");if(lr)n.Left=RotateLeft(n.Left!);return RotateRight(n);}
        if(bal< -1){bool rl=Balance(n.Right!)>0;rotations?.Add($"{(rl?"RL":"RR")} tại #{n.Id}");if(rl)n.Right=RotateRight(n.Right!);return RotateLeft(n);}
        return n;
    }
    public void Ghi(DateTime thoiDiem,int tinId,string suKien)=>root=Insert(root,thoiDiem,tinId,suKien);
    /// <summary>Chèn thật, ghi loại xoay trong thao tác này.</summary>
    public string[] GhiWithTrace(DateTime time,int id,string e)
    {var rotations=new List<string>();root=Insert(root,time,id,e,rotations);return rotations.ToArray();}
    /// <summary>Ảnh chụp độc lập của cây hiện tại (đường dẫn L/R từ gốc).</summary>
    public AvlNodeView[] Snapshot()
    {var result=new List<AvlNodeView>();void Visit(Node? n,string path){if(n==null)return;result.Add(new(path,n.Time,n.Id,n.Height,Balance(n),n.Events.Count));Visit(n.Left,path+"L");Visit(n.Right,path+"R");}Visit(root,"");return result.ToArray();}
    public List<string> TraCuu(DateTime tu,DateTime den)
    {
        if(tu>den)throw new ArgumentException("Khoảng thời gian không hợp lệ"); var result=new List<string>();
        void Visit(Node? n){if(n==null)return; if(n.Time>=tu)Visit(n.Left); if(n.Time>=tu&&n.Time<=den)foreach(var e in n.Events)result.Add($"{n.Time:O} | #{n.Id} | {e}"); if(n.Time<=den)Visit(n.Right);}
        Visit(root);return result;
    }
    public bool IsBalanced(){ bool Check(Node? n)=>n==null || (Math.Abs(Balance(n))<=1&&n.Height==1+Math.Max(H(n.Left),H(n.Right))&&Check(n.Left)&&Check(n.Right));return Check(root); }
}
