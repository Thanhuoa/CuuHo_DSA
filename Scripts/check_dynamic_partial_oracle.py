"""Đối chiếu độc lập dữ liệu bằng Floyd–Warshall và tính tay; không chạy C#."""
from pathlib import Path
import csv, math
root=Path(__file__).resolve().parents[1]/'Data'
def read(folder,file):
    with (root/folder/file).open(encoding='utf-8-sig',newline='') as f:return list(csv.DictReader(f))
def route(folder,depth,updates=None):
    n=len(read(folder,'nodes.csv')); d=[[0 if i==j else math.inf for j in range(n)] for i in range(n)]
    for r in read(folder,'roads.csv'):
        a,b=int(r['TuNut']),int(r['DenNut']);w=float(r['ThoiGianPhut']);h=int(r['MucNuocCm']);blocked=r['BiChan']=='1'
        if updates and int(r['Id']) in updates:h,blocked=updates[int(r['Id'])]
        if not blocked and h>=depth:d[a][b]=d[b][a]=min(d[a][b],w)
    for k in range(n):
        for i in range(n):
            for j in range(n):d[i][j]=min(d[i][j],d[i][k]+d[k][j])
    return d
folder='PartialPickup'; b=read(folder,'boats.csv')[0]; t=read(folder,'requests.csv')[0];cap=int(b['SucChua']);base=int(b['MucNuocToiThieuCm']);total=int(t['SoNguoi']);a=int(b['NutHienTai']);c=int(t['NutGiaoId'])
assert (cap,total,base)==(8,13,30)
remaining=total;safe=0;clock=0;rows=[(0,remaining,0,safe)]
while remaining:
    count=max(n for n in range(1,min(cap,remaining)+1) if math.isfinite(route(folder,base+2*n)[c][a]))
    clock+=route(folder,base)[a][c]+10;remaining-=count;rows.append((clock,remaining,count,safe));clock+=route(folder,base+2*count)[c][a];safe+=count;rows.append((clock,remaining,0,safe))
assert rows==[(0,13,0,0),(20,5,8,0),(30,5,0,8),(50,0,5,8),(60,0,0,13)]
for _,waiting,aboard,saved in rows:assert waiting+aboard+saved==13
print('PASS oracle cứu từng phần:',rows)
for h,expected in [(31,0),(32,1),(40,5),(46,8)]:
    possible=max([0]+[n for n in range(1,cap+1) if math.isfinite(route(folder,base+2*n,{2:(h,False)})[c][a])]);assert possible==expected,(h,possible)
print('PASS oracle độ sâu 31/32/40/46 cm => 0/1/5/8 người tối đa.')
folder='LoadDepth';assert route(folder,30)[0][2]==10;assert route(folder,38)[2][0]==15
assert math.isinf(route(folder,38,{3:(37,False)})[2][0]);assert route(folder,38,{3:(50,False)})[2][0]==15
# t=20 đón xong, t=21 tiến 1 phút trên cạnh 15p; dừng 7p; đi 14p còn lại.
assert 28+14==42
print('PASS oracle lũ động: đón 4 phút 20, dừng phút 21–28, về trạm phút 42 (tính tay).')
print('Chỉ đối chiếu dữ liệu và quy tắc mô phỏng; chưa biên dịch/chạy C#.')
