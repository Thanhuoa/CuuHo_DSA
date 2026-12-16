using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Algorithms;
public sealed record KnapsackTrace(long[,] Table, List<HangCuuTro> Selected, int[] SelectedIndices);
public sealed class KnapsackSolver : IXepHang
{
    public List<HangCuuTro> ChonHang(HangCuuTro[] danhSach,int taiTrongKg)
        => Solve(danhSach,taiTrongKg,null);
    public KnapsackTrace Trace(HangCuuTro[] items,int capacity)
    {long[,] table=null!;var indices=new List<int>();var selected=Solve(items,capacity,(dp,i)=>{table=dp;indices.AddRange(i);});return new(table,selected,indices.ToArray());}
    private static List<HangCuuTro> Solve(HangCuuTro[] danhSach,int taiTrongKg,Action<long[,],List<int>>? capture)
    {
        int n=danhSach.Length,w=taiTrongKg;
        if(w<0 || (n+1L)*(w+1L)>10_000_000)throw new ArgumentException("Tải trọng hoặc bảng DP vượt giới hạn mô phỏng");
        var dp=new long[n+1,w+1];
        for(int i=1;i<=n;i++)
        {
            var h=danhSach[i-1]; if(h.KhoiLuong<0||h.GiaTriUuTien<0)throw new ArgumentException("Hàng không hợp lệ");
            for(int j=0;j<=w;j++){dp[i,j]=dp[i-1,j];if(h.KhoiLuong<=j)dp[i,j]=Math.Max(dp[i,j],dp[i-1,j-h.KhoiLuong]+h.GiaTriUuTien);}
        }
        var result=new List<HangCuuTro>();var indices=capture==null?null:new List<int>();
        for(int i=n;i>0;i--)if(dp[i,w]!=dp[i-1,w]){var h=danhSach[i-1];result.Add(h);indices?.Add(i-1);w-=h.KhoiLuong;}
        for(int i=0,j=result.Count-1;i<j;i++,j--) (result[i],result[j])=(result[j],result[i]);
        if(indices!=null){indices.Reverse();capture!(dp,indices);}
        return result;
    }
}
