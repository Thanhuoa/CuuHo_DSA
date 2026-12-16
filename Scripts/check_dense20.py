"""Đối chiếu độc lập bộ dữ liệu 20 điểm bằng Floyd–Warshall; không chạy C#."""
from pathlib import Path
import csv, math
folder=Path(__file__).resolve().parents[1]/'Data'/'Dense20'
def read(name):
    with (folder/(name+'.csv')).open(encoding='utf-8',newline='') as f:
        rows=list(csv.DictReader(f)); assert all(None not in r and None not in r.values() for r in rows);return rows
nodes,roads,boats,events=[read(n) for n in ('nodes','roads','boats','requests')]
assert len(nodes)==20 and len(roads)==37 and len(boats)==6 and len(events)==13
assert [int(r['Id']) for r in nodes]==list(range(20))
assert len({int(r['Id']) for r in roads})==len({tuple(sorted((int(r['TuNut']),int(r['DenNut'])))) for r in roads})==37
assert all(0<=int(r['TuNut'])<20 and 0<=int(r['DenNut'])<20 and r['TuNut']!=r['DenNut'] and float(r['ThoiGianPhut'])>=0 and int(r['MucNuocCm'])>=0 for r in roads)
assert sum(r['BiChan']=='1' for r in roads)==5
stations=[int(r['Id']) for r in nodes if r['LaTramCuuHo']=='1'];assert stations==[0,4,15]
assert all(int(b['NutHienTai']) in stations and int(b['SucChua'])>0 for b in boats)
records={}
for e in events:
    n=nodes[int(e['NutGiaoId'])];assert (e['X'],e['Y'])==(n['X'],n['Y'])
    old=records.get(e['SoDienThoai'],e);records[e['SoDienThoai']]=dict(e,Id=old['Id'])
assert len(records)==12 and sum(int(e['SoNguoi']) for e in records.values())==41 and records['0000000001']['Id']=='1' and records['0000000001']['SoNguoi']=='4'
def dist(threshold,open_id=None):
    a=[[0 if i==j else math.inf for j in range(20)] for i in range(20)]
    for r in roads:
        if (r['BiChan']=='1' and int(r['Id'])!=open_id) or int(r['MucNuocCm'])<threshold:continue
        i,j=int(r['TuNut']),int(r['DenNut']);a[i][j]=a[j][i]=min(a[i][j],float(r['ThoiGianPhut']))
    for k in range(20):
        for i in range(20):
            for j in range(20):a[i][j]=min(a[i][j],a[i][k]+a[k][j])
    return a
def isolated(t,open_id=None):
    a=dist(t,open_id);return [i for i in range(20) if all(not math.isfinite(a[s][i]) for s in stations)]
for t,expected in [(15,[18,19]),(30,[14,18,19])]:
    actual=isolated(t);assert actual==expected,(t,actual);print('Cô lập',t,'cm:',actual)
assert isolated(15,26)==[] and isolated(30,26)==[14] # mở đường 13–18
print('Mở đường 26:',isolated(15,26),'(15cm);',isolated(30,26),'(30cm)')
a=dist(15);b=dist(30);assert math.isfinite(a[4][14]) and math.isinf(b[4][14]);print('4 → 14 (15cm):',a[4][14],'phút; 30cm: không có đường')
print('0 → 6 (30cm):',b[0][6],'phút')
assert math.isinf(a[0][18]);assert math.isfinite(dist(15,26)[0][18]);print('PASS dữ liệu, kết nối, hồ sơ trùng và tuyến tham chiếu 20 điểm; chưa chạy C#.')
