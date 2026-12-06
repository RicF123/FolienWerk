using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Collections.Generic;
using Folienwerk;
class NavigationDragRegression {
 static BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Get(object o,string field){return o.GetType().GetField(field,flags).GetValue(o);}
 static void Set(object o,string field,object value){o.GetType().GetField(field,flags).SetValue(o,value);}
 static void Call(object o,string method,params object[] args){o.GetType().GetMethod(method,flags).Invoke(o,args);}
 static bool Key(Form f,Keys key){return (bool)f.GetType().GetMethod("ProcessCmdKey",flags).Invoke(f,new object[]{new Message(),key});}
 static void Check(bool ok,string msg){if(!ok)throw new Exception(msg);Console.WriteLine("PASS "+msg);}
 static IEnumerable<Button> Buttons(Control c){foreach(Control child in c.Controls){if(child is Button)yield return (Button)child;foreach(var b in Buttons(child))yield return b;}}
 static double Linear(double c){c/=255;return c<=.04045?c/12.92:Math.Pow((c+.055)/1.055,2.4);}
 static double L(Color c){return .2126*Linear(c.R)+.7152*Linear(c.G)+.0722*Linear(c.B);}
 [STAThread] static void Main(string[] args){try{Run(args[0]);}catch(Exception ex){Console.WriteLine(ex);Environment.ExitCode=1;}}
 static void Run(string dir){Directory.CreateDirectory(dir);var d=new Deck();for(int n=0;n<3;n++){var slide=new Slide{Notes="Notiz "+n,NotesDirty=true};var item=new Item{Text="Folie "+n};slide.Items.Add(item);slide.Animations.Add(new ObjectAnimation{TargetKey=item.Key,Effect=AnimationEffect.Erscheinen});d.Slides.Add(slide);}
  using(var w=new PresentationWindow(d,0)){w.RestartSlide();Check(Key(w,Keys.Right)&&w.CurrentIndex==1,"Rechts wechselt direkt eine Folie trotz offener Animation");Check(Key(w,Keys.Left)&&w.CurrentIndex==0,"Links wechselt eine Folie zurück");Check(Key(w,Keys.Space)&&w.CurrentIndex==1,"Leertaste wechselt eine Folie weiter");Key(w,Keys.Down);Check(w.CurrentIndex==1&&w.CurrentPlayer.Step==1,"Pfeil unten steuert separat den nächsten Effekt");Key(w,Keys.Right);Key(w,Keys.Right);Check(w.CurrentIndex==2,"Rechts bleibt am Präsentationsende auf letzter Folie");}
  var a=new DisplayChoice{Name="a",Bounds=new Rectangle(1920,0,1920,1080),WorkingArea=new Rectangle(1920,0,1920,1040)};var b=new DisplayChoice{Name="b",Bounds=new Rectangle(0,0,1920,1080),WorkingArea=new Rectangle(0,0,1920,1040)};
  using(var w=new PresenterWindow(d,0,a,b)){var audience=(PresentationWindow)Get(w,"audience");audience.RestartSlide();Key(w,Keys.Right);Check(audience.CurrentIndex==1,"Referentenansicht: Rechts wechselt auch Publikumsfolie");Key(w,Keys.Left);Check(audience.CurrentIndex==0,"Referentenansicht: Links geht zurück");Key(w,Keys.Space);Check(audience.CurrentIndex==1,"Referentenansicht: Leertaste geht weiter");Check(Buttons(w).All(button=>(Math.Max(L(button.ForeColor),L(button.BackColor))+.05)/(Math.Min(L(button.ForeColor),L(button.BackColor))+.05)>=4.5&&button.Font.Size>=11),"Referentenbuttons besitzen kontrastreiche Farben und größere Schrift");}
  Check(SlideReorder.Destination(0,3,3)==2&&SlideReorder.Destination(2,0,3)==0&&SlideReorder.Destination(1,2,3)==1,"Einfügeposition vor/hinter Folien korrekt berechnet");
  using(var editor=new Editor()){Set(editor,"deck",d.Copy());Call(editor,"RefreshThumbs");var data=(Deck)Get(editor,"deck");var first=data.Slides[0];Call(editor,"ReorderSlide",0,2);Check(ReferenceEquals(data.Slides[2],first)&&(int)Get(editor,"current")==2,"Verschieben ans Ende erhält Folie, Notizen, Effekte und Auswahl");Call(editor,"Undo",false);data=(Deck)Get(editor,"deck");Check(data.Slides[0].Notes=="Notiz 0","Folienverschieben rückgängig machen");Call(editor,"Undo",true);data=(Deck)Get(editor,"deck");Check(data.Slides[2].Notes=="Notiz 0","Folienverschieben wiederholen");string path=Path.Combine(dir,"reordered.pptx");data.Save(path);var reread=Deck.Open(path);Check(reread.Slides[2].Notes=="Notiz 0"&&reread.Slides[2].Animations.Count==1,"Neue Reihenfolge mit Notizen und Animationen bleibt gespeichert");Set(editor,"dirty",false);}
  using(var list=new ListBox{Width=200,Height=400,ItemHeight=100,DrawMode=DrawMode.OwnerDrawFixed}){list.Items.AddRange(new object[]{"1","2","3"});int from=-1,to=-1;var handler=new SlideReorder(list,()=>d,(f,t)=>{from=f;to=t;},files=>{});Set(handler,"activeSlide",d.Slides[0]);Set(handler,"activeDeck",d);var payload=new DataObject();payload.SetData("Folienwerk.SlideReorder",Get(handler,"dragToken"));Point drop=list.PointToScreen(new Point(40,280));typeof(Control).GetMethod("OnDragDrop",flags).Invoke(list,new object[]{new DragEventArgs(payload,0,drop.X,drop.Y,DragDropEffects.Move,DragDropEffects.Move)});Check(from==0&&to==2,"Dateiformat und Drop-Ereignis lösen tatsächlichen Verschiebebefehl aus");}
 }
}
