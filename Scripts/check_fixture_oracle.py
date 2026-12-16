"""Đối chiếu CSV bằng vét cạn/Floyd-Warshall độc lập. Không chạy hoặc đo mã C#."""
import csv, math, itertools
from pathlib import Path
folder=Path(__file__).resolve().parents[1]/'Data'
def read(name):
    with (folder/name).open(encoding='utf-8-sig',newline='') as f:return list(csv.DictReader(f))
nodes,roads,boats,events,goods=(read(f+'.csv') for f in ('nodes','roads','boats','requests','supplies'))
n=len(nodes)
def distances(threshold):
    a=[[0 if i==j else math.inf for j in range(n)] for i in range(n)]
    for e in roads:
        if e['BiChan']=='1' or int(e['MucNuocCm'])<threshold:continue
        i,j=int(e['TuNut']),int(e['DenNut']);a[i][j]=a[j][i]=min(a[i][j],float(e['ThoiGianPhut']))
    for k in range(n):
        for i in range(n):
            for j in range(n):a[i][j]=min(a[i][j],a[i][k]+a[k][j])
    return a
records={}
for row in events:
    key=row['SoDienThoai'];first=records.get(key,row);records[key]=dict(row,Id=first['Id'],ThoiDiem=first['ThoiDiem'])
assert len(records)==3 and sum(int(r['SoNguoi']) for r in records.values())==7
free=boats[:];out=[]
for r in sorted(records.values(), key=lambda r:(-int(r['CoNguoiBiThuong']),-int(r['CoNguoiGia']),int(r['Id']))):
    possible=[]
    for b in free:
        if int(b['SucChua'])<int(r['SoNguoi']):continue
        t=distances(int(b['MucNuocToiThieuCm']))[int(b['NutHienTai'])][int(r['NutGiaoId'])]
        if math.isfinite(t):possible.append((t,int(b['Id']),b))
    if possible:
        t,id,b=min(possible);free.remove(b);out.append((int(r['Id']),id,t))
    else:out.append((int(r['Id']),None,None))
assert out==[(1,1,10.0),(2,3,13.0),(4,None,None)],out
for h,expected in [(30,[3,5]),(15,[5])]:
    dist=distances(h);actual=[i for i in range(n) if all(not math.isfinite(dist[int(s['Id'])][i]) for s in nodes if s['LaTramCuuHo']=='1')];assert actual==expected,(h,actual)
    print('Cô lập theo ngưỡng',h,':',actual)
choices=[]
for mask in itertools.product((0,1),repeat=len(goods)):
    selected=[h for i,h in enumerate(goods) if mask[i]];w=sum(int(h['KhoiLuong']) for h in selected);v=sum(int(h['GiaTriUuTien']) for h in selected)
    if w<=5:choices.append((v,w,[h['Ten'] for h in selected]))
best=max(choices);assert best[:2]==(16,5)
print('Hồ sơ -> xuồng -> phút:',out)
print('Túi 5kg:',best)
print('PASS oracle CSV; không xác nhận chương trình C# chạy đúng.')
