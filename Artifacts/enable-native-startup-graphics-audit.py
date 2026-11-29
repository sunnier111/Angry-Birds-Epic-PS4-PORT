from pathlib import Path
p=Path('Tools/Build-Port.ps1');s=p.read_text();s=s.replace('    [string]$Report\n','    [string]$Report,\n    [switch]$GraphicsAudit\n');s=s.replace("        $start.Arguments = '-batchmode -nographics -quit -projectPath", "        $graphicsOptions = if ($GraphicsAudit) { '-force-d3d11' } else { '-nographics' }\n        $start.Arguments = '-batchmode ' + $graphicsOptions + ' -quit -projectPath")
with p.open('w',encoding='utf-8',newline='\r\n') as f:f.write(s)
p=Path('PortOverlay/Assets/EpicPort/Editor/PortBuild.cs');s=p.read_text().replace('            StartupLoadingAudit.Run();','            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) StartupLoadingAudit.Run();');p.write_text(s,encoding='utf-8')
