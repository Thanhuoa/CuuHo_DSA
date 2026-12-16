using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.VisualBasic.FileIO;
using CuuHoLuLut.Contracts;
namespace CuuHo.Core.Data;
public sealed class CsvReader : INguonDuLieu
{
    private static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
    private static List<T> Read<T>(string path,string header,Func<string[],T> map)
    {
        using var p=new TextFieldParser(path,System.Text.Encoding.UTF8);p.SetDelimiters(",");p.HasFieldsEnclosedInQuotes=true;p.TrimWhiteSpace=false;
        var h=p.ReadFields();if(h==null||string.Join(",",h)!=header)throw new FormatException($"Sai tiêu đề CSV: {path}");
        var rows=new List<T>();while(!p.EndOfData){long line=p.LineNumber;try{var f=p.ReadFields()!;if(f.Length!=h.Length)throw new FormatException("Sai số cột");rows.Add(map(f));}catch(Exception ex){throw new FormatException($"{Path.GetFileName(path)} dòng {line}: {ex.Message}",ex);}}
        return rows;
    }
    private static int I(string s)=>int.Parse(s,NumberStyles.Integer,Inv);
    private static double D(string s){double d=double.Parse(s,NumberStyles.Float,Inv);if(!double.IsFinite(d))throw new FormatException("Số phải hữu hạn");return d;}
    private static bool B(string s)=>s switch{"1"=>true,"0"=>false,_=>throw new FormatException("Boolean phải là 0/1")};
    public List<NutGiao> DocNutGiao(string p)=>Read(p,"Id,Ten,X,Y,LaTramCuuHo",f=>new NutGiao{Id=I(f[0]),Ten=f[1],X=D(f[2]),Y=D(f[3]),LaTramCuuHo=B(f[4])});
    public List<DoanDuong> DocDoanDuong(string p)=>Read(p,"Id,TuNut,DenNut,ThoiGianPhut,MucNuocCm,BiChan",f=>new DoanDuong{Id=I(f[0]),TuNut=I(f[1]),DenNut=I(f[2]),ThoiGianPhut=D(f[3]),MucNuocCm=I(f[4]),BiChan=B(f[5])});
    public List<Xuong> DocXuong(string p)=>Read(p,"Id,NutHienTai,SucChua,MucNuocToiThieuCm,DangRanh",f=>new Xuong{Id=I(f[0]),NutHienTai=I(f[1]),SucChua=I(f[2]),MucNuocToiThieuCm=I(f[3]),DangRanh=B(f[4])});
    public List<TinCauCuu> DocTin(string p)=>Read(p,"Id,SoDienThoai,NutGiaoId,X,Y,SoNguoi,CoTreEm,CoNguoiGia,CoNguoiBiThuong,MucNuocCm,ThoiDiem,NoiDung",f=>new TinCauCuu{Id=I(f[0]),SoDienThoai=f[1],NutGiaoId=I(f[2]),X=D(f[3]),Y=D(f[4]),SoNguoi=I(f[5]),CoTreEm=B(f[6]),CoNguoiGia=B(f[7]),CoNguoiBiThuong=B(f[8]),MucNuocCm=I(f[9]),ThoiDiem=DateTimeOffset.ParseExact(f[10],"yyyy-MM-dd'T'HH:mm:sszzz",Inv,DateTimeStyles.None).UtcDateTime,NoiDung=f[11]});
    public List<HangCuuTro> DocHang(string p)=>Read(p,"Ten,KhoiLuong,GiaTriUuTien",f=>new HangCuuTro{Ten=f[0],KhoiLuong=I(f[1]),GiaTriUuTien=I(f[2])});
    public List<(string Text,MucKhanCap Label)> DocAI(string p)=>Read(p,"MaMau,Nhan,NoiDung",f=>{if(!Enum.TryParse<MucKhanCap>(f[1],out var label)||!Enum.IsDefined(label)||f[1]!=label.ToString())throw new FormatException("Nhãn sai");return(f[2],label);});
}
