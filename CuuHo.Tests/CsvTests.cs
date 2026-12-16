using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CuuHo.Core.Data;
using CuuHo.Core.Algorithms;
namespace CuuHo.Tests;
[TestClass] public class CsvTests
{
    [TestMethod] public void QuotePhoneTimeAndAiEvaluation(){string folder=Path.Combine(AppContext.BaseDirectory,"Data");var s=Scenario.Load(folder);Assert.AreEqual("0000000001",s.Events[0].SoDienThoai);Assert.IsTrue(s.Events[0].NoiDung.Contains(','));Assert.AreEqual(DateTimeKind.Utc,s.Events[0].ThoiDiem.Kind);Assert.AreEqual(1,s.Events[0].ThoiDiem.Hour);var m=AiEvaluation.Confusion(s.Dispatcher.AI,s.TestData);int count=0;for(int i=0;i<3;i++)for(int j=0;j<3;j++)count+=m[i,j];Assert.AreEqual(s.TestData.Count,count);}
    [TestMethod] public void BadHeaderRejected(){string path=Path.GetTempFileName();try{File.WriteAllText(path,"a,b\n1,2\n");Assert.ThrowsException<FormatException>(()=>new CsvReader().DocNutGiao(path));}finally{File.Delete(path);}}
}
