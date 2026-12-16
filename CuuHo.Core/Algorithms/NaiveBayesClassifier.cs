using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CuuHoLuLut.Contracts;
using CuuHo.Core.Structures;
namespace CuuHo.Core.Algorithms;
public sealed record BayesWordTrace(string Word,bool Known,int[] Counts,double[] LogContribution);
public sealed record BayesTrace(MucKhanCap Label,int Vocabulary,int[] Documents,int[] Totals,double[] Priors,double[] Scores,BayesWordTrace[] Words);
public sealed class NaiveBayesClassifier : IPhanLoaiKhanCap
{
    private ChainedHashTable<string,int[]> vocab=new();
    private int[] docs=new int[3], totals=new int[3];
    public bool Trained {get;private set;}
    private static IEnumerable<string> Tokens(string s){foreach(Match m in Regex.Matches(s.ToLowerInvariant().Normalize(),@"[\p{L}\p{M}\p{N}]+"))yield return m.Value;}
    public void HuanLuyen(string[] noiDung,MucKhanCap[] nhan)
    {
        if(noiDung.Length!=nhan.Length||noiDung.Length==0)throw new ArgumentException("Dữ liệu AI không hợp lệ");
        var v=new ChainedHashTable<string,int[]>();var d=new int[3];var t=new int[3];
        for(int i=0;i<noiDung.Length;i++){int c=(int)nhan[i];if(c<0||c>2)throw new ArgumentException("Nhãn sai");d[c]++;foreach(var word in Tokens(noiDung[i])){if(!v.ThuTim(word,out var counts)){counts=new int[3];v.GanGiaTri(word,counts);}counts[c]++;t[c]++;}}
        if(d[0]==0||d[1]==0||d[2]==0||v.SoLuong==0)throw new ArgumentException("Train cần đủ 3 nhãn và từ vựng");
        vocab=v;docs=d;totals=t;Trained=true;
    }
    public MucKhanCap DuDoan(string noiDung)=>Score(noiDung,null,null);
    public BayesTrace Trace(string text)
    {if(!Trained)throw new InvalidOperationException("Cần huấn luyện trước");var words=new List<BayesWordTrace>();var priors=new double[3];var scores=new double[3];var label=Score(text,words,(p,s)=>{priors=p;scores=s;});return new(label,vocab.SoLuong,(int[])docs.Clone(),(int[])totals.Clone(),priors,scores,words.ToArray());}
    private MucKhanCap Score(string noiDung,List<BayesWordTrace>? trace,Action<double[],double[]>? capture)
    {
        if(!Trained)return MucKhanCap.Thap;
        var scores=new double[3]; int n=docs[0]+docs[1]+docs[2];
        for(int c=0;c<3;c++)scores[c]=Math.Log((double)docs[c]/n);
        var priors=capture==null?null:(double[])scores.Clone();
        foreach(var word in Tokens(noiDung))
        {
            bool known=vocab.ThuTim(word,out var counts);var contribution=trace==null?null:new double[3];
            if(known)for(int c=0;c<3;c++){double value=Math.Log((counts[c]+1.0)/(totals[c]+(double)vocab.SoLuong));scores[c]+=value;if(contribution!=null)contribution[c]=value;}
            if(trace!=null)trace.Add(new(word,known,known?(int[])counts.Clone():new int[3],contribution!));
        }
        int best=2;for(int c=1;c>=0;c--)if(scores[c]>scores[best])best=c;
        capture?.Invoke(priors!,scores);return (MucKhanCap)best;
    }
}
