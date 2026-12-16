"""Đối chiếu độc lập dữ liệu demo; không chạy C# hoặc khẳng định MSTest PASS."""
from pathlib import Path
import csv, math
root=Path(__file__).resolve().parents[1]/'Data'/'MultiStop'
def rows(n):
    with (root/n).open(encoding='utf-8-sig',newline='') as f:return list(csv.DictReader(f))
nodes=rows('nodes.csv'); roads=rows('roads.csv'); boats=rows('boats.csv'); requests=rows('requests.csv')
assert len(nodes)==4 and len(roads)==3 and len(boats)==1 and len(requests)==3
boat=boats[0]; capacity=int(boat['SucChua']); home=int(boat['NutHienTai']); water=int(boat['MucNuocToiThieuCm']);n=len(nodes)
assert home==0 and nodes[home]['LaTramCuuHo']=='1'
dist=[[0 if i==j else math.inf for j in range(n)] for i in range(n)]
for r in roads:
    if r['BiChan']=='0' and int(r['MucNuocCm'])>=water:
        i,j=int(r['TuNut']),int(r['DenNut']);dist[i][j]=dist[j][i]=float(r['ThoiGianPhut'])
for k in range(n):
    for i in range(n):
        for j in range(n):dist[i][j]=min(dist[i][j],dist[i][k]+dist[k][j])
# Điểm cơ sở chưa cộng AI. Nhãn AI tối đa 10, không thể đảo thứ tự C,D,B.
base=[]
for t in requests:
    score=100*int(t['CoNguoiBiThuong'])+20*int(t['CoTreEm'])+20*int(t['CoNguoiGia'])+2*min(int(t['SoNguoi']),10)+min(int(t['MucNuocCm'])//10,30)
    base.append(score)
assert base[0]>base[1]+10 and base[1]>base[2]+10
at=home;time=load=0; trace=[];first_deadline=None
for r in requests:
    target=int(r['NutGiaoId']);time+=dist[at][target]+10;at=target;load+=int(r['SoNguoi']);assert load<=capacity
    if first_deadline is None:first_deadline=time+min(60,dist[at][home]+25)
    assert time+dist[at][home]<=first_deadline
    trace.append((time,load))
time+=dist[at][home]
assert trace==[(20,4),(32,6),(49,8)] and time==54
single=sum(2*dist[home][int(r['NutGiaoId'])]+10 for r in requests)
return_only=dist[0][2]+10+dist[2][1]+10+dist[1][0]
assert single==84 and return_only==40
assert (trace[1][0]+dist[3][0])==44 and trace[2][0]+dist[1][0]>trace[0][0]+dist[2][0]+15
print('PASS oracle: tải tại các mốc',trace,'về trạm',time,'phút; từng điểm',single,'phút; chỉ đón trên đường về',return_only,'phút.')
print('Kết quả đối chiếu CSV bằng Floyd–Warshall và tính tay, không xác nhận chương trình C# chạy đúng.')
