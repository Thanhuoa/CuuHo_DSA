"""Đối chiếu dữ liệu theo ngưỡng tải, không thực thi mã C#."""
from pathlib import Path
import csv, math
root=Path(__file__).resolve().parents[1]/'Data'/'LoadDepth'
def read(n):
    with (root/n).open(encoding='utf-8-sig',newline='') as f:return list(csv.DictReader(f))
nodes,roads,boats,requests=map(read,['nodes.csv','roads.csv','boats.csv','requests.csv'])
assert len(nodes)==4 and len(roads)==4 and len(boats)==1 and len(requests)==2
assert [int(t['SoNguoi']) for t in requests]==[4,2]
b=boats[0];base=int(b['MucNuocToiThieuCm']);capacity=int(b['SucChua']);home=int(b['NutHienTai'])
assert (base,capacity,home)==(30,8,0)
def dist(load,changed=None):
    threshold=base+2*load;changed=changed or {};n=len(nodes)
    a=[[0 if i==j else math.inf for j in range(n)] for i in range(n)]
    for e in roads:
        depth=changed.get(int(e['Id']),int(e['MucNuocCm']))
        if e['BiChan']=='1' or depth<threshold:continue
        i,j=int(e['TuNut']),int(e['DenNut']);a[i][j]=a[j][i]=min(a[i][j],float(e['ThoiGianPhut']))
    for k in range(n):
        for i in range(n):
            for j in range(n):a[i][j]=min(a[i][j],a[i][k]+a[k][j])
    return a
assert dist(0)[0][2]==10 and dist(4)[2][0]==15
assert dist(0)[0][3]==13 and math.isinf(dist(2)[3][0])
assert dist(4,{4:40})[2][3]==3 and math.isinf(dist(6,{4:40})[3][0])
assert dist(6,{4:42})[3][0]==18
assert math.isinf(dist(4,{3:37})[2][0]) and dist(4,{3:38})[2][0]==15
assert dist(2,{4:34})[3][0]==18
assert 10+10+15==35 and 10+10+3+10+18==51
assert 13+10+18==41
print('PASS oracle: 30 cm khi rỗng, 38 cm với 4 người, 42 cm với 6 người, 46 cm khi đầy.')
print('Đi A-B-C: 10p; về C-A: 15p. Cứu 4 người: 35p.')
print('C-D 40 cm: đi với 4 người được, về với 6 người không được. 42 cm: cứu đa điểm 51p.')
print('C-A 37 cm: không có đường về với 4 người; 38 cm: đi được. C-D 34 cm: cứu riêng 2 người trong 41p.')
print('Chỉ đối chiếu CSV bằng Floyd–Warshall; chưa chạy C#.')
