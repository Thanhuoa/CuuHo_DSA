"""Kiểm tra tính toàn vẹn source/fixture. Không thay thế compiler hoặc MSTest."""
from pathlib import Path
import csv, hashlib, re, xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
sha=hashlib.sha256((root/'CuuHo.Contracts/Contracts.cs').read_bytes()).hexdigest()
assert sha=='e8d9d33102f5f94d603061b8d1a6960b832b5bf014b1ed792581d8f661d45730', sha
projects=list(root.rglob('*.csproj'))
for p in projects:
    tree=ET.parse(p)
    for ref in tree.findall('.//ProjectReference'):
        assert (p.parent/ref.attrib['Include']).exists(), (p,ref.attrib)
assert len(re.findall(r'^Project\(', (root/'CuuHo.sln').read_text(),re.M))==4
ET.parse(root/'Directory.Build.props')
files=list((root/'CuuHo.Core').rglob('*.cs'))
for p in files:
    s=p.read_text(encoding='utf-8-sig')
    # Kiểm tra từ khóa dạng collection generic hoặc using LINQ; không phải kiểm tra semantic hoàn chỉnh.
    assert not re.search(r'\b(?:Dictionary|HashSet|Queue|Stack|PriorityQueue|SortedSet|SortedDictionary)\s*<|\busing\s+System\.Linq\b',s),p

def read(name):
    with (root/'Data'/name).open(encoding='utf-8-sig',newline='') as f:
        r=list(csv.DictReader(f));assert all(None not in row and None not in row.values() for row in r);return r
nodes=read('nodes.csv'); roads=read('roads.csv'); boats=read('boats.csv'); requests=read('requests.csv');goods=read('supplies.csv')
ids=[int(n['Id']) for n in nodes];assert ids==list(range(len(nodes)))
assert all(int(r['TuNut']) in ids and int(r['DenNut']) in ids for r in roads)
assert all(int(b['NutHienTai']) in ids for b in boats)
assert all(int(r['NutGiaoId']) in ids for r in requests)
for name,count in [('nodes.csv',6),('roads.csv',5),('boats.csv',3),('requests.csv',4),('supplies.csv',3),('ai_train.csv',6),('ai_test.csv',3),('AI_Expanded/ai_train.csv',36),('AI_Expanded/ai_test.csv',18)]:assert len(read(name))==count,name
for prefix in ('','AI_Expanded/'):
    train=read(prefix+'ai_train.csv');test=read(prefix+'ai_test.csv')
    assert {r['MaMau'] for r in train}.isdisjoint(r['MaMau'] for r in test)
    assert {r['NoiDung'].strip().casefold() for r in train}.isdisjoint(r['NoiDung'].strip().casefold() for r in test)
    assert {r['Nhan'] for r in train}=={'Cao','TrungBinh','Thap'}=={r['Nhan'] for r in test}
print('PASS kiểm tra tĩnh: Contracts SHA-256, XML, project references, 4 project trong Solution, mẫu collection cấm, schema/fixture cơ bản và tách train/test.')
print(f'{len(files)} file Core; {len(projects)} csproj (4 chính + 1 tiện ích). Không xác nhận build/test C#.')
