from pathlib import Path
p=Path('PortOverlay/Assets/EpicPort/Resources/EpicConsole/PlayStationStartup1080.png.meta')
s=Path('PortOverlay/Assets/EpicPort/Resources/EpicConsole/HotspotsSelected.png.meta').read_text()
s=s.replace('c5a145d845694872846b64267bca7812','9f6e5b40dcb4438e916fc9b5039beb16')
import re
s=re.sub(r'npotScale: \d+', 'npotScale: 0',s)
s=re.sub(r'textureCompression: \d+', 'textureCompression: 0',s)
p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlsTests/ConsoleControlsTests.csproj');s=p.read_text().replace('</ItemGroup>', '<Compile Include="../../PortOverlay/Assets/EpicPort/Runtime/StartupProgressState.cs" Link="StartupProgressState.cs" /></ItemGroup>');p.write_text(s,encoding='utf-8')
p=Path('Tests/ConsoleControlsTests/Program.cs');s=p.read_text();i=s.index('if (args.Length == 1)');s=s[:i]+'''var startup=new StartupProgressState();var milestones=new Dictionary<string,float>();
startup.Observe(milestones,0,false,true);Check(startup.Value==0&&!startup.Finished,"startup waits at zero when no work has completed");
milestones["06_BalancingLoaded"]=999;startup.Observe(milestones,0,false,true);Check(startup.Value==.25f,"real balancing completion advances the startup bar");
startup.Observe(milestones,0,false,true);Check(startup.Value==.25f,"elapsed time without new work never advances the bar");
milestones["13_LocaInitialized"]=123;startup.Observe(milestones,.5f,false,true);Check(Math.Abs(startup.Value-.775f)<.0001,"completed scene fraction advances the current startup phase");
startup.Observe(milestones,.2f,false,true);Check(Math.Abs(startup.Value-.775f)<.0001,"registering more pending scenes does not move the bar backward");
milestones["15_RootDone"]=0;startup.Observe(milestones,1,true,true);Check(startup.Value==.95f&&!startup.Finished,"bar does not claim full readiness while original startup is still visible");
startup.Observe(milestones,1,true,false);Check(startup.Value==1&&startup.Finished,"completion requires initialized game and original startup dismissal");
startup.Observe(new Dictionary<string,float>(),0,false,true);Check(startup.Value==1&&startup.Finished,"later scene loads cannot restart the edition startup screen");
'''+s[i:];p.write_text(s,encoding='utf-8')
