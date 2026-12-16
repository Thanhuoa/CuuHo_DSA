using System;
using System.Globalization;
using System.IO;
using System.Text;
using CuuHo.Core.Graph;
namespace CuuHo.Core.Data;
/// <summary>Xuất riêng bản đồ, đúng schema của CsvReader. Không lưu trạng thái nhiệm vụ.</summary>
public static class MapCsvWriter
{
    private static string Q(string s)=>"\""+s.Replace("\"","\"\"")+"\"";
    private static string N(double n)=>n.ToString("R",CultureInfo.InvariantCulture);
    public static void Write(RescueGraph graph,string folder)
    {
        Directory.CreateDirectory(folder);
        using(var w=new StreamWriter(Path.Combine(folder,"nodes.csv"),false,new UTF8Encoding(true)))
        {
            w.WriteLine("Id,Ten,X,Y,LaTramCuuHo");
            for(int i=0;i<graph.SoNut;i++) {var n=graph.LayNut(i);w.WriteLine(FormattableString.Invariant($"{n.Id},{Q(n.Ten)},{N(n.X)},{N(n.Y)},{(n.LaTramCuuHo?1:0)}"));}
        }
        using(var w=new StreamWriter(Path.Combine(folder,"roads.csv"),false,new UTF8Encoding(true)))
        {
            w.WriteLine("Id,TuNut,DenNut,ThoiGianPhut,MucNuocCm,BiChan");
            foreach(var r in graph.Roads)w.WriteLine(FormattableString.Invariant($"{r.Id},{r.TuNut},{r.DenNut},{N(r.ThoiGianPhut)},{r.MucNuocCm},{(r.BiChan?1:0)}"));
        }
    }
}
