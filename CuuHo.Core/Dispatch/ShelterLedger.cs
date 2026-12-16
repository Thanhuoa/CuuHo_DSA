using System;
using System.Collections.Generic;
using CuuHoLuLut.Contracts;

namespace CuuHo.Core.Dispatch;
/// <summary>Quản lý chỗ tiếp nhận theo trạm và xuồng. Không giới hạn nếu chưa cấu hình.</summary>
public sealed class ShelterLedger
{
    public sealed class Shelter
    {
        public int Node {get;init;}
        public int Capacity {get;internal set;}=int.MaxValue;
        public int Occupied {get;internal set;}
        public int Water {get;internal set;}
        public int Food {get;internal set;}
        public int Medical {get;internal set;}
    }
    private sealed record Booking(int Boat,int Node,int Count);
    private readonly List<Shelter> stations=new();
    private readonly List<Booking> bookings=new();
    internal IReadOnlyList<Shelter> Stations=>stations;
    internal (int Boat,int Node,int Count)[] BookingSnapshot(){var a=new (int,int,int)[bookings.Count];for(int i=0;i<a.Length;i++){var b=bookings[i];a[i]=(b.Boat,b.Node,b.Count);}return a;}
    public long DepartedPeople {get;private set;}
    public Shelter Get(int node){foreach(var s in stations)if(s.Node==node)return s;var n=new Shelter{Node=node};stations.Add(n);return n;}
    public int Reserved(int node,int? exceptBoat=null){int n=0;foreach(var b in bookings)if(b.Node==node&&b.Boat!=exceptBoat)n=checked(n+b.Count);return n;}
    public int Available(int node,int? boat=null){var s=Get(node);return s.Capacity-s.Occupied-Reserved(node,boat);}
    public void Configure(int node,int capacity,int water,int food,int medical)
    {var s=Get(node);if(capacity<0||capacity-s.Occupied<Reserved(node)||water<0||food<0||medical<0)throw new ArgumentException("Sức chứa nhỏ hơn số người đã tiếp nhận/đặt chỗ hoặc tồn kho âm");s.Capacity=capacity;s.Water=water;s.Food=food;s.Medical=medical;}
    public void Release(int boat){bookings.RemoveAll(b=>b.Boat==boat);}
    public bool TryReserve(int boat,int node,int count)
    {if(count<0||count>Available(node,boat))return false;Release(boat);if(count>0)bookings.Add(new(boat,node,count));return true;}
    public bool HasBooking(int boat,int node,int count){foreach(var b in bookings)if(b.Boat==boat)return b.Node==node&&b.Count==count;return count==0;}
    public void Accept(int boat,int node,int count)
    {if(count<0||!HasBooking(boat,node,count))throw new InvalidOperationException("Thiếu chỗ tiếp nhận đã đặt");var s=Get(node);s.Occupied=checked(s.Occupied+count);Release(boat);}
    public void Depart(int node,int count){var s=Get(node);if(count<0||count>s.Occupied)throw new ArgumentException("Số người rời trạm không hợp lệ");s.Occupied-=count;DepartedPeople=checked(DepartedPeople+count);}
    public void Issue(int node,int water,int food,int medical)
    {var s=Get(node);if(water<0||food<0||medical<0||water>s.Water||food>s.Food||medical>s.Medical)throw new ArgumentException("Tài nguyên không đủ hoặc số lượng âm");s.Water-=water;s.Food-=food;s.Medical-=medical;}
}
