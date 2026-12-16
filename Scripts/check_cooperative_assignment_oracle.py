"""Đối chiếu độc lập dữ liệu và mục tiêu DP bằng Python; không chạy C#."""
from pathlib import Path
import csv,random,itertools
root=Path(__file__).resolve().parents[1]/'Data'
def rows(folder,name):
    with (root/folder/(name+'.csv')).open(encoding='utf-8-sig') as f:return list(csv.DictReader(f))
def paths(folder,depth):
    n=len(rows(folder,'nodes'));d=[[float('inf')]*n for _ in range(n)]
    for i in range(n):d[i][i]=0
    for r in rows(folder,'roads'):
        if int(r['BiChan']) or int(r['MucNuocCm'])<depth:continue
        a,b,w=int(r['TuNut']),int(r['DenNut']),float(r['ThoiGianPhut']);d[a][b]=d[b][a]=min(d[a][b],w)
    for k in range(n):
        for i in range(n):
            for j in range(n):d[i][j]=min(d[i][j],d[i][k]+d[k][j])
    return d
bs=rows('Cooperative','boats');r=rows('Cooperative','requests')[0];assert int(r['SoNguoi'])==18
counts=[int(b['SucChua']) for b in bs];assert counts==[8,6,4]
for b,c in zip(bs,counts):
    h=int(b['MucNuocToiThieuCm']);a=int(b['NutHienTai']);z=int(r['NutGiaoId']);assert paths('Cooperative',h)[a][z]==10 and paths('Cooperative',h+2*c)[z][a]==10
assert sum(counts)==18
at=18;reserved=18;aboard=safe=0
for n in counts:at-=n;reserved-=n;aboard+=n;assert at+aboard+safe==18 and 0<=reserved<=at
for n in counts:aboard-=n;safe+=n;assert at+aboard+safe==18
assert safe==18
p=paths('Assignment',15);matrix=[[p[0][2],p[1][2]],[p[0][3],p[1][3]]];assert matrix==[[3,4],[5,12]]
assert matrix[0][0]+matrix[1][1]==15 and matrix[0][1]+matrix[1][0]==9
# Objective (rank mask, people, negative ETA); compare DP to enumeration on random matrices.
def dp(m):
    r,b=len(m),len(m[0]);states={0:(0,0,0)}
    for i,row in enumerate(m):
        nxt=states.copy()
        for mask,s in states.items():
            for j,c in enumerate(row):
                if c is None or mask>>j&1:continue
                n,eta=c;k=mask|1<<j;v=(s[0]|1<<(r-1-i),s[1]+n,s[2]-eta)
                if v>nxt.get(k,(-1,0,0)):nxt[k]=v
        states=nxt
    return max(states.values())
def exhaustive(m):
    r,b=len(m),len(m[0]);best=(0,0,0)
    for picks in itertools.product(range(-1,b),repeat=r):
        used=[x for x in picks if x>=0]
        if len(used)!=len(set(used)):continue
        if any(j>=0 and m[i][j] is None for i,j in enumerate(picks)):continue
        v=(sum(1<<(r-1-i) for i,j in enumerate(picks) if j>=0),sum(m[i][j][0] for i,j in enumerate(picks) if j>=0),-sum(m[i][j][1] for i,j in enumerate(picks) if j>=0))
        best=max(best,v)
    return best
rng=random.Random(42)
for _ in range(300):
    r,b=rng.randint(1,5),rng.randint(1,5);m=[[None if rng.random()<.3 else (rng.randint(1,8),rng.randint(0,30)) for _ in range(b)] for _ in range(r)]
    assert dp(m)==exhaustive(m)
print('PASS: 18 người bảo toàn, ETA phối hợp 30 phút; phân công 15 vs 9 phút; 300 ma trận DP Python đối chiếu vét cạn. Không xác nhận C#.')
