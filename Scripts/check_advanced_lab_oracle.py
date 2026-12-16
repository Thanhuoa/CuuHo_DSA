"""Oracle độc lập cho dữ liệu phòng V3.6; không chạy mã C#."""
from collections import deque, Counter
from itertools import combinations
from math import hypot, floor, log

def bfs(blocked):
    edges=[(0,1,60,False),(1,2,20,False),(2,3,60,False),(4,2,60,blocked)]
    q=deque([0,4]); seen={0,4}; order=[]
    while q:
        u=q.popleft();order.append(u)
        for a,b,d,closed in edges:
            if u not in (a,b) or d<30 or closed:continue
            v=b if a==u else a
            if v not in seen:seen.add(v);q.append(v)
    return order,sorted(set(range(6))-seen)
assert bfs(True)==([0,4,1],[2,3,5])
assert bfs(False)==([0,4,1,2,3],[5])
goods=[(2,6),(3,10),(4,12),(5,13)]
for w in range(21):
    dp=[0]*(w+1)
    for kg,value in goods:
        dp=[max(dp[j],dp[j-kg]+value) if j>=kg else dp[j] for j in range(w+1)]
    best=max(sum(goods[i][1] for i in s) for n in range(5) for s in combinations(range(4),n) if sum(goods[i][0] for i in s)<=w)
    assert dp[w]==best
    if w==5:assert best==16
pts=[(-20,30),(40,30),(90,90),(150,40),(210,180),(20,-20)]
assert [i+1 for i,(x,y) in enumerate(pts) if hypot(x-50,y-50)<=80]==[1,2,3,6]
assert floor(pts[0][0]/100)==-1
train=['nước thấp an toàn','nhà cao an toàn','nước dâng cần sơ tán','cần sơ tán trẻ em','bị thương cần cứu ngay','người bị thương nguy hiểm']
counts=[Counter(' '.join(train[i:i+2]).split()) for i in range(0,6,2)]
v=set().union(*(set(c) for c in counts))
def scores(text):return [log(1/3)+sum(log((c[w]+1)/(sum(c.values())+len(v))) for w in text.split() if w in v) for c in counts]
s=scores('bị thương cần cứu ngay');assert max(range(3),key=lambda i:(s[i],i))==2
assert scores('zzz')==[log(1/3)]*3
print('PASS oracle V3.6: 2 BFS, 21 tải Knapsack so vét cạn, Spatial Hash, Naive Bayes. Không xác nhận C#.')
