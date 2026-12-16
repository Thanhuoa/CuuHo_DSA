using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using CuuHo.Core.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace CuuHo.Tests;

[TestClass] public class ReplayImportTests
{
    private static ReplayFrame Frame(int load=8,int aboard=8,int capacity=8)=>new(
        DateTime.UnixEpoch,100,100,18,18-aboard,aboard,0,
        [new(0,"Trạm A",10,10,true,18-aboard,0,60)],[],
        [new(1,10,10,load,capacity,100,"Quay về"),new(2,10,10,0,4,100,"Rảnh")],[]);

    private static MemoryStream Json(params ReplayFrame[] frames)=>new(JsonSerializer.SerializeToUtf8Bytes(frames));

    [TestMethod] public async Task ValidJsonAcceptsEmptyAndFullBoats()
    {
        using var input=Json(Frame(0,0),Frame());
        var frames=await ReplayHistory.ReadAsync(input);
        Assert.AreEqual(2,frames.Length);
        Assert.AreEqual(0,frames[0].Boats[0].Load);
        Assert.AreEqual(8,frames[1].Boats[0].Load);
        Assert.AreEqual(8,frames[1].Aboard);
    }
    [DataTestMethod]
    [DataRow(9,8,8)] // sửa đúng trường Load như báo lỗi RC1
    [DataRow(9,9,8)] // kể cả khi Aboard cũng bị sửa cho khớp
    [DataRow(-1,0,8)]
    [DataRow(0,0,-1)]
    public async Task RejectInvalidBoatLoad(int load,int aboard,int capacity)
    {
        using var input=Json(Frame(load,aboard,capacity));
        var ex=await Assert.ThrowsExceptionAsync<ArgumentException>(async()=>{await ReplayHistory.ReadAsync(input);});
        StringAssert.Contains(ex.Message,"Khung 1: Xuồng X1");
    }
    [TestMethod] public async Task RejectMismatchedAboardEvenWhenEveryBoatFits()
    {
        var frame=Frame(4,8);frame.Boats[1]=frame.Boats[1] with {Load=3};
        using var input=Json(frame);
        var ex=await Assert.ThrowsExceptionAsync<ArgumentException>(async()=>{await ReplayHistory.ReadAsync(input);});
        StringAssert.Contains(ex.Message,"Tổng tải xuồng 7 không khớp Aboard 8");
    }
    [TestMethod] public async Task InvalidLaterFrameRejectsWholeImport()
    {
        using var valid=Json(Frame());var previous=await ReplayHistory.ReadAsync(valid);
        using var invalid=Json(Frame(),Frame(9,9));
        var ex=await Assert.ThrowsExceptionAsync<ArgumentException>(async()=>{previous=await ReplayHistory.ReadAsync(invalid);});
        StringAssert.Contains(ex.Message,"Khung 2: Xuồng X1");
        Assert.AreEqual(1,previous.Length);Assert.AreEqual(8,previous[0].Boats[0].Load);
    }

    private static ReplayFrame StationFrame(int capacity,int occupied,int reserved)=>
        Frame() with {Stations=[new(0,capacity,occupied,reserved,100,100,20)]};

    [TestMethod] public async Task AcceptStationAtExactCapacity()
    {
        using var input=Json(StationFrame(20,12,8));
        var frames=await ReplayHistory.ReadAsync(input);
        Assert.AreEqual(new ReplayStation(0,20,12,8,100,100,20),frames[0].Stations[0]);
    }

    [DataTestMethod]
    [DataRow(20,12,9)]
    [DataRow(20,0,21)] // lỗi tái hiện trên Chromium
    [DataRow(-1,0,0)]
    [DataRow(20,-1,0)]
    [DataRow(20,0,-1)]
    [DataRow(int.MaxValue,int.MaxValue,1)] // không được tràn int khi cộng
    public async Task RejectInvalidStationCapacity(int capacity,int occupied,int reserved)
    {
        using var input=Json(StationFrame(capacity,occupied,reserved));
        var ex=await Assert.ThrowsExceptionAsync<ArgumentException>(async()=>{await ReplayHistory.ReadAsync(input);});
        StringAssert.Contains(ex.Message,$"Khung 1: Trạm ID 0: đang ở {occupied}, đặt trước {reserved}, sức chứa {capacity}");
    }

    [TestMethod] public async Task InvalidStationInLastFramePreservesPreviousReplay()
    {
        using var valid=Json(StationFrame(20,12,8));
        var previous=await ReplayHistory.ReadAsync(valid);
        var original=previous;
        using var invalid=Json(StationFrame(20,0,8),StationFrame(20,12,9));
        var ex=await Assert.ThrowsExceptionAsync<ArgumentException>(async()=>{previous=await ReplayHistory.ReadAsync(invalid);});
        StringAssert.Contains(ex.Message,"Khung 2: Trạm ID 0: đang ở 12, đặt trước 9, sức chứa 20");
        Assert.AreSame(original,previous);
        Assert.AreEqual(1,previous.Length);
        Assert.AreEqual(12,previous[0].Stations[0].Occupied);
        Assert.AreEqual(8,previous[0].Stations[0].Reserved);
    }

}
