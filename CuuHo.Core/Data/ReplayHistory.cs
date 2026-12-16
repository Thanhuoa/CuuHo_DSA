using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
namespace CuuHo.Core.Data;
public sealed record ReplayNode(int Id,string Name,double X,double Y,bool Station,int Waiting,int Saved,int Water);
public sealed record ReplayRoad(int From,int To,int Depth,bool Blocked);
public sealed record ReplayBoat(int Id,double X,double Y,int Load,int Capacity,double Fuel,string Phase);
public sealed record ReplayStation(int Id,int Capacity,int Occupied,int Reserved,int Water,int Food,int Medical);
public sealed record ReplayFrame(DateTime Time,double Width,double Height,int Total,int Waiting,int Aboard,int Safe,ReplayNode[] Nodes,ReplayRoad[] Roads,ReplayBoat[] Boats,ReplayStation[] Stations);
/// <summary>Ảnh chụp chỉ đọc, không phải checkpoint khôi phục bộ điều phối.</summary>
public sealed class ReplayHistory
{
    public const int Limit=300;
    private readonly CuuHo.Core.Structures.CircularQueue<ReplayFrame> frames=new();
    public int Count=>frames.SoLuong;
    public void Add(ReplayFrame frame){if(Count==Limit)frames.ThuLay(out _);frames.Them(frame);}
    public ReplayFrame[] Snapshot()=>frames.Snapshot();

    /// <summary>Đọc và kiểm tra toàn bộ lịch sử trước khi trả kết quả. Không sửa phiên sống.</summary>
    public static async Task<ReplayFrame[]> ReadAsync(Stream stream)
    {
        var imported=await JsonSerializer.DeserializeAsync<ReplayFrame[]>(stream);
        if(imported==null||imported.Length==0||imported.Length>Limit)
            throw new ArgumentException("Số khung không hợp lệ");
        for(int index=0;index<imported.Length;index++)
        {
            var f=imported[index];
            string prefix=$"Khung {index+1}: ";
            if(f==null||f.Nodes==null||f.Roads==null||f.Boats==null||f.Stations==null||
                f.Nodes.Length>1000||f.Roads.Length>10000||f.Boats.Length>1000||f.Stations.Length>1000||
                !double.IsFinite(f.Width)||!double.IsFinite(f.Height)||f.Width<=0||f.Height<=0||
                f.Total<0||f.Waiting<0||f.Aboard<0||f.Safe<0||(long)f.Waiting+f.Aboard+f.Safe!=f.Total)
                throw new ArgumentException(prefix+"Khung không hợp lệ");
            for(int i=0;i<f.Nodes.Length;i++)
                if(f.Nodes[i]==null||f.Nodes[i].Id!=i||!double.IsFinite(f.Nodes[i].X)||!double.IsFinite(f.Nodes[i].Y))
                    throw new ArgumentException(prefix+"Nút không hợp lệ");
            foreach(var r in f.Roads)
                if(r==null||r.From<0||r.To<0||r.From>=f.Nodes.Length||r.To>=f.Nodes.Length)
                    throw new ArgumentException(prefix+"Cạnh không hợp lệ");
            long totalLoad=0;
            foreach(var b in f.Boats)
            {
                if(b==null||!double.IsFinite(b.X)||!double.IsFinite(b.Y))
                    throw new ArgumentException(prefix+"Xuồng không hợp lệ");
                if(b.Load<0||b.Load>b.Capacity)
                    throw new ArgumentException(prefix+$"Xuồng X{b.Id}: tải {b.Load} vượt giới hạn 0..{b.Capacity}");
                totalLoad+=b.Load;
            }
            if(totalLoad!=f.Aboard)
                throw new ArgumentException(prefix+$"Tổng tải xuồng {totalLoad} không khớp Aboard {f.Aboard}");
            foreach(var station in f.Stations)
            {
                if(station==null)throw new ArgumentException(prefix+"Trạm không hợp lệ");
                if(station.Capacity<0||station.Occupied<0||station.Reserved<0||
                    (long)station.Occupied+station.Reserved>station.Capacity)
                    throw new ArgumentException(prefix+$"Trạm ID {station.Id}: đang ở {station.Occupied}, "+
                        $"đặt trước {station.Reserved}, sức chứa {station.Capacity} không hợp lệ");
            }
        }
        return imported;
    }
}
