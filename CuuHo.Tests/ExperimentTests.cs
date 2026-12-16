using System;
using CuuHo.Core.Dispatch;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;
[TestClass] public class ExperimentTests
{
    [TestMethod] public void SameSeedSamePopulationAndConservation(){
        int total=-1;
        foreach(var p in Enum.GetValues<ExperimentLab.Policy>()){
            var r=ExperimentLab.Run(p,12,3,42,300);
            if(total<0)total=r.Total;
            Assert.AreEqual(total,r.Total);Assert.AreEqual(r.Total,r.Safe+r.AtSite+r.Onboard);Assert.IsTrue(r.Elapsed<=300);Assert.IsTrue(r.Safe>0);
        }
    }
    [TestMethod] public void DeterministicExceptRuntime(){
        var a=ExperimentLab.Run(ExperimentLab.Policy.Optimal,12,3,42,300);
        var b=ExperimentLab.Run(ExperimentLab.Policy.Optimal,12,3,42,300);
        Assert.AreEqual(a with {RuntimeMs=0},b with {RuntimeMs=0});
    }
    [TestMethod] public void ShortHorizonIncludesFuturePopulation(){
        var r=ExperimentLab.Run(ExperimentLab.Policy.FIFO,20,2,42,1);
        Assert.AreEqual("Horizon",r.Stop);Assert.AreEqual(r.Total,r.AtSite+r.Onboard+r.Safe);Assert.IsNull(r.MeanSafety);
    }
}
