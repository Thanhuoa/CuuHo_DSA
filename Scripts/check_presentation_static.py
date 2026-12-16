"""Kiểm tra cấu trúc UI V3.7; không thay thế Razor compiler hoặc browser test."""
from pathlib import Path
import re,json
r=Path(__file__).resolve().parents[1]
base=r/'CuuHo.Web/Components/Pages'
code=(base/'Home.Presentation.cs').read_text()
view=(base/'Home.razor').read_text()
old=(base/'Home.razor.cs').read_text()
css=(r/'CuuHo.Web/wwwroot/app.css').read_text()
nav=code.split('navGroups =',1)[1].split('private readonly bool[]',1)[0]
ids=[int(n) for group in re.findall(r'\((?:"[^"]+"), \[([\d, ]+)\]\)',nav) for n in group.split(',')]
assert sorted(ids)==list(range(17)),ids
assert sorted(map(int,re.findall(r'case (\d+):',view)))==list(range(17))
for token in ['ToggleTheme','ToggleNavigation','TogglePresentation','StartDefenseDemo','SelectMapNode','ToggleGroup']:
    assert token in view and token in code,token
assert view.index('class="actions simcontrols"')<view.index('class="mapscroll"')
assert 'demoConfirm' in view and 'Xác nhận thay phiên' in view
assert 'sampleChoice = "dynamic"' in code and 'LoadSample();' in code and 'running = true;' in code
assert 'defenseDemo=false;demoConfirm=false;history=new();' in old
assert '.presentation .operations' in css and '.presentation .sidebar' in css
assert not re.search(r'\.presentation[^{}]*\.simcontrols[^{}]*\{[^}]*display\s*:\s*none',css)
assert json.loads((r/'CuuHo.Web/Properties/launchSettings.json').read_text())['profiles']['CuuHo.Web']['applicationUrl']=='http://localhost:5203'
assert 'http://localhost:5203' in (r/'README.md').read_text()
print('PASS V3.7: 17 ID trang đủ và không trùng, các nút có phương thức, xác nhận demo, điều khiển trước bản đồ, cổng nhất quán. Chưa xác nhận Razor/browser.')
