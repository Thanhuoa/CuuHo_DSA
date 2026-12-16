using Microsoft.JSInterop;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Forms;
using CuuHo.Core.Data;
namespace CuuHo.Web.Components.Pages;
public partial class Home
{
    private ReplayHistory history=new();
    private ReplayFrame[]? importedReplay;
    private ReplayFrame[] ReplayFrames=>importedReplay??history.Snapshot();
    private void CaptureReplay()
    {
        var nodes=Enumerable.Range(0,D.Graph.SoNut).Select(i=>{var n=D.Graph.LayNut(i);var p=P(i);return new ReplayNode(i,n.Ten,p.X,p.Y,n.LaTramCuuHo,pendingAt[i],savedAt[i],waterAt[i]);}).ToArray();
        var roads=D.Graph.Roads.Select(r=>new ReplayRoad(r.TuNut,r.DenNut,r.MucNuocCm,r.BiChan)).ToArray();
        var boats=D.Boats.Select(b=>{var p=BoatPosition(b);var t=fleet.FindTrip(b.Id);return new ReplayBoat(b.Id,p.X,p.Y,LoadOf(b),b.SucChua,fleet.Fuel.Get(b.Id).Remaining,t==null?"Rảnh":Phase(t));}).ToArray();
        var stations=StationNodes.Select(n=>{var s=fleet.Shelters.Get(n.Id);return new ReplayStation(n.Id,s.Capacity,s.Occupied,fleet.Shelters.Reserved(n.Id),s.Water,s.Food,s.Medical);}).ToArray();
        history.Add(new(D.Now,MapWidth,MapHeight,D.Records.Sum(t=>t.SoNguoi),pendingAt.Sum(),fleet.OnboardCount,savedAt.Sum(),nodes,roads,boats,stations));
    }
    private async Task ExportReplay(){try{await JS.InvokeVoidAsync("cuuhoDownload","cuuho-replay.json",JsonSerializer.SerializeToUtf8Bytes(ReplayFrames));}catch(Exception ex){error=true;message=ex.Message;}}
    private async Task ImportReplay(InputFileChangeEventArgs e)
    {
        running=false;
        try
        {
            using var stream=e.File.OpenReadStream(16*1024*1024);
            // Chỉ thay lịch sử đang xem sau khi mọi khung đều vượt kiểm tra Core.
            var frames=await ReplayHistory.ReadAsync(stream);
            importedReplay=frames;
            error=false;message="Đã nạp lịch sử chỉ đọc; phiên điều phối không đổi.";
        }
        catch(Exception ex){error=true;message=ex.Message;}
    }
}
