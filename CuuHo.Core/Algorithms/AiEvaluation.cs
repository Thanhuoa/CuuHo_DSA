using System.Collections.Generic;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Algorithms;
public static class AiEvaluation
{
    public static int[,] Confusion(IPhanLoaiKhanCap model,List<(string Text,MucKhanCap Label)> test)
    {var m=new int[3,3];foreach(var t in test)m[(int)t.Label,(int)model.DuDoan(t.Text)]++;return m;}
    public static (double Precision,double Recall,double F1) Metrics(int[,] m,int c)
    {int row=0,col=0;for(int j=0;j<3;j++){row+=m[c,j];col+=m[j,c];}double p=col==0?0:(double)m[c,c]/col,r=row==0?0:(double)m[c,c]/row;return(p,r,p+r==0?0:2*p*r/(p+r));}
}
