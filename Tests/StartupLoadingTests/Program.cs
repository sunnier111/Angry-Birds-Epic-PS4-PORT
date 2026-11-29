using EpicPort.Input;
using UnityEngine;

int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
var view=new ConsoleLoadingVisual();
Check(view.DrawStartup(),"edition screen is visible before the core exists");
ContentLoader.Instance=new(); DIContainerInfrastructure.Core=new();
Check(view.DrawStartup(),"original startup UI keeps the edition screen active while initialization runs");
DIContainerInfrastructure.Core.m_isInitialized=true;
Check(view.DrawStartup(),"core readiness alone does not hide a still-active startup");
ContentLoader.Instance.m_contentLoaderUI.activeSelf=false;
Event.current.type=EventType.Layout;
Check(view.DrawStartup(),"layout pass cannot consume the final completion render");
Event.current.type=EventType.Repaint;
Check(view.DrawStartup(),"completed startup is presented once at full progress");
int before=GUI.BackgroundDraws;
Check(!view.DrawStartup()&&GUI.BackgroundDraws==before,"gameplay no longer receives the edition background");
ContentLoader.Instance.m_contentLoaderUI.activeSelf=true;DIContainerInfrastructure.Core.m_isInitialized=false;
Check(!view.DrawStartup()&&GUI.BackgroundDraws==before,"later native loading cannot reactivate the edition background");
Console.WriteLine(checks+" startup lifecycle checks passed; actual view and progress state, controlled Unity and original UI boundaries.");
