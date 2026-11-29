from pathlib import Path
p=Path('Tests/ConsoleControlFlowTests/Program.cs');s=p.read_text(encoding='utf-8');s=s.replace('Environment.ExitCode=failures==0?0:1;', '''Check("stick moves from a camp bird to a prop before X opens it",()=>{
    var bird=new CharacterControllerCamp();var a=new Collider{gameObject=bird.gameObject};a.bounds.center=new(900,540,1);bird.gameObject.Components.Add(bird);bird.gameObject.Components.Add(a);Object.Objects.Add(bird);Object.Objects.Add(a);
    var prop=new CampProp();var b=new Collider{gameObject=prop.gameObject};b.bounds.center=new(1200,540,1);prop.gameObject.Components.Add(prop);prop.gameObject.Components.Add(b);Object.Objects.Add(prop);Object.Objects.Add(b);
    var driver=new ConsoleControls();Input.Next();driver.Tick();Input.Next(KeyCode.RightArrow);driver.Tick();Expect(bird.gameObject.TouchClicks==0&&prop.gameObject.TouchClicks==0);
    Input.Next(KeyCode.Return);driver.Tick();Expect(bird.gameObject.TouchClicks==0&&prop.gameObject.TouchClicks==1);
});
Environment.ExitCode=failures==0?0:1;''');p.write_text(s,encoding='utf-8')
