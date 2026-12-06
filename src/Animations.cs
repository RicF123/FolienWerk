using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace Folienwerk {
public enum AnimationEffect { Erscheinen,Verschwinden,Einblenden,Ausblenden,Einfliegen,Ausfliegen,Zoom_ein,Zoom_aus,Wischen_ein,Wischen_aus,Pulsieren,Drehen,Hüpfen }
public enum AnimationStart { Beim_Klicken,Mit_Vorheriger,Nach_Vorheriger }
public enum AnimationDirection { Links,Rechts,Oben,Unten }
class ObjectAnimation {
 public string TargetKey;public AnimationEffect Effect;public AnimationStart Start=AnimationStart.Beim_Klicken;
 public AnimationDirection Direction=AnimationDirection.Links;public double Duration=.6,Delay;
 public ObjectAnimation Copy(){return (ObjectAnimation)MemberwiseClone();}
 public bool Entrance {get{return Effect==AnimationEffect.Erscheinen||Effect==AnimationEffect.Einblenden||Effect==AnimationEffect.Einfliegen||Effect==AnimationEffect.Zoom_ein||Effect==AnimationEffect.Wischen_ein;}}
 public bool Exit {get{return Effect==AnimationEffect.Verschwinden||Effect==AnimationEffect.Ausblenden||Effect==AnimationEffect.Ausfliegen||Effect==AnimationEffect.Zoom_aus||Effect==AnimationEffect.Wischen_aus;}}
 public double Seconds {get{return Effect==AnimationEffect.Erscheinen||Effect==AnimationEffect.Verschwinden?.001:Math.Max(.05,Math.Min(30,Duration));}}
}
class AnimationVisual {
 public bool Visible=true;public double Opacity=1,X,Y,Scale=1,Rotation,Reveal=1;public AnimationDirection Direction;
}
class AnimationPlayer {
 readonly Slide slide;readonly double width,height;readonly double[] starts;int next;double end,offset;
 public AnimationPlayer(Slide s,double w,double h){slide=s;width=w;height=h;starts=Enumerable.Repeat(double.NaN,s.Animations.Count).ToArray();Schedule(0,false);}
 void Schedule(double now,bool clicked){double previousStart=now,previousEnd=now;bool first=true;
  while(next<starts.Length){var a=slide.Animations[next];if(a.Start==AnimationStart.Beim_Klicken&&(!clicked||!first))break;
   double start=(first?now:a.Start==AnimationStart.Mit_Vorheriger?previousStart:previousEnd)+Math.Max(0,Math.Min(30,a.Delay));
   starts[next++]=start;previousStart=start;previousEnd=start+a.Seconds;end=Math.Max(end,previousEnd);first=false;
  }
 }
 public bool Advance(double elapsed){double now=elapsed+offset;if(now+0.00001<end){offset+=end-now;return true;}if(next>=starts.Length)return false;Schedule(now,true);return true;}
 public bool Finished(double elapsed){return next>=starts.Length&&elapsed+offset>=end;}
 public int Step {get{return next;}}
 public AnimationVisual Visual(Item item,double elapsed){double now=elapsed+offset;var v=new AnimationVisual();var first=slide.Animations.FirstOrDefault(a=>a.TargetKey==item.Key);if(first!=null&&first.Entrance)v.Visible=false;
  for(int n=0;n<slide.Animations.Count;n++){var a=slide.Animations[n];if(a.TargetKey!=item.Key||double.IsNaN(starts[n])||now<starts[n])continue;
   double p=Math.Max(0,Math.Min(1,(now-starts[n])/a.Seconds)),smooth=p*p*(3-2*p);
   if(a.Entrance){v.Visible=true;v.Opacity=1;v.Scale=1;v.X=0;v.Y=0;v.Reveal=1;}
   if(a.Exit&&p>=1){v.Visible=false;continue;}
   switch(a.Effect){
    case AnimationEffect.Verschwinden:v.Visible=false;break;
    case AnimationEffect.Einblenden:v.Opacity=p;break;
    case AnimationEffect.Ausblenden:v.Opacity=1-p;break;
    case AnimationEffect.Einfliegen:case AnimationEffect.Ausfliegen:
     double distance=a.Entrance?1-smooth:smooth;
     if(a.Direction==AnimationDirection.Links)v.X=-(item.X+item.Width+10)*distance;
     if(a.Direction==AnimationDirection.Rechts)v.X=(width-item.X+10)*distance;
     if(a.Direction==AnimationDirection.Oben)v.Y=-(item.Y+item.Height+10)*distance;
     if(a.Direction==AnimationDirection.Unten)v.Y=(height-item.Y+10)*distance;break;
    case AnimationEffect.Zoom_ein:v.Scale=.08+.92*smooth;v.Opacity=p;break;
    case AnimationEffect.Zoom_aus:v.Scale=1-.92*smooth;v.Opacity=1-p;break;
    case AnimationEffect.Wischen_ein:case AnimationEffect.Wischen_aus:v.Reveal=a.Entrance?p:1-p;v.Direction=a.Direction;break;
    case AnimationEffect.Pulsieren:v.Scale=1+.15*Math.Sin(Math.PI*p);break;
    case AnimationEffect.Drehen:v.Rotation=360*smooth;break;
    case AnimationEffect.Hüpfen:v.Y=-Math.Min(45,item.Height*.3)*Math.Sin(Math.PI*p);break;
   }
  }return v;
 }
}
static class AnimationStorage {
 static readonly XNamespace ns="urn:folienwerk:animations:v1";const string uri="{51429028-9960-4672-890B-F30CEEE56B41}";
 public static void Read(Slide s){var data=s.Xml.Descendants(ns+"animations").FirstOrDefault();if(data==null)return;
  foreach(var el in data.Elements(ns+"effect")){var item=s.Items.FirstOrDefault(i=>i.Id==O.Attr(el,"target"));AnimationEffect effect;AnimationStart start;AnimationDirection direction;
   if(item==null||!Enum.TryParse(O.Attr(el,"type"),out effect)||!Enum.IsDefined(typeof(AnimationEffect),effect))continue;
   if(!Enum.TryParse(O.Attr(el,"start"),out start)||!Enum.IsDefined(typeof(AnimationStart),start))start=AnimationStart.Beim_Klicken;
   if(!Enum.TryParse(O.Attr(el,"direction"),out direction)||!Enum.IsDefined(typeof(AnimationDirection),direction))direction=AnimationDirection.Links;
   s.Animations.Add(new ObjectAnimation{TargetKey=item.Key,Effect=effect,Start=start,Direction=direction,Duration=Math.Max(.05,Math.Min(30,O.Num(el,"duration",.6))),Delay=Math.Max(0,Math.Min(30,O.Num(el,"delay")))});
  }
 }
 public static void Write(Slide s,XElement root,Dictionary<string,string> ids){var list=root.Element(O.p+"extLst");if(list!=null)list.Elements(O.p+"ext").Where(e=>O.Attr(e,"uri")==uri).Remove();
  var data=new XElement(ns+"animations",new XAttribute("version",1));foreach(var a in s.Animations){string id;if(!ids.TryGetValue(a.TargetKey,out id))continue;data.Add(new XElement(ns+"effect",new XAttribute("target",id),new XAttribute("type",a.Effect),new XAttribute("start",a.Start),new XAttribute("direction",a.Direction),new XAttribute("duration",a.Duration),new XAttribute("delay",a.Delay)));}
  if(!data.HasElements)return;if(list==null){list=new XElement(O.p+"extLst");root.Add(list);}list.Add(new XElement(O.p+"ext",new XAttribute("uri",uri),data));
 }
}
class AnimationDialog:Form {
 readonly Slide slide;readonly ListBox list=new ListBox();readonly ComboBox target=new ComboBox(),effect=new ComboBox(),trigger=new ComboBox(),direction=new ComboBox();readonly NumericUpDown duration=new NumericUpDown(),delay=new NumericUpDown();bool loading;
 public List<ObjectAnimation> Result {get{return slide.Animations.Select(a=>a.Copy()).ToList();}}
 public AnimationDialog(Slide source,Item selected,Action<Slide> preview){slide=source.Copy();Text="Animationen – Reihenfolge auf dieser Folie";Width=990;Height=660;MinimumSize=new Size(850,560);StartPosition=FormStartPosition.CenterParent;AutoScaleMode=AutoScaleMode.Dpi;Font=new Font("Segoe UI",10);
  var help=new Label{Text="Objekt wählen → Effekt hinzufügen. Ein Objekt kann mehrere Effekte haben, z. B. erst erscheinen und später verschwinden.",Dock=DockStyle.Top,Height=60,Padding=new Padding(15)};
  list.Dock=DockStyle.Fill;list.IntegralHeight=false;list.HorizontalScrollbar=true;list.SelectedIndexChanged+=(s,e)=>LoadEffect();
  var right=new TableLayoutPanel{Dock=DockStyle.Right,Width=340,ColumnCount=1,RowCount=14,Padding=new Padding(12)};
  target.DropDownStyle=effect.DropDownStyle=trigger.DropDownStyle=direction.DropDownStyle=ComboBoxStyle.DropDownList;foreach(var i in slide.Items.Where(i=>i.Kind!="unsupported"))target.Items.Add(i);target.DisplayMember="";if(target.Items.Count>0)target.SelectedIndex=0;if(selected!=null){for(int n=0;n<target.Items.Count;n++)if(((Item)target.Items[n]).Key==selected.Key)target.SelectedIndex=n;}
  effect.DataSource=Enum.GetValues(typeof(AnimationEffect));trigger.DataSource=Enum.GetValues(typeof(AnimationStart));direction.DataSource=Enum.GetValues(typeof(AnimationDirection));duration.Minimum=.05m;duration.Maximum=30;duration.DecimalPlaces=2;duration.Increment=.1m;duration.Value=.6m;delay.Maximum=30;delay.DecimalPlaces=2;delay.Increment=.1m;
  Control[] controls={new Label{Text="Objekt"},target,new Label{Text="Effekt"},effect,new Label{Text="Start"},trigger,new Label{Text="Richtung (Flug / Wischen)"},direction,new Label{Text="Dauer in Sekunden"},duration,new Label{Text="Verzögerung in Sekunden"},delay};foreach(var c in controls){c.Dock=DockStyle.Top;right.Controls.Add(c);}
  effect.SelectedIndexChanged+=(s,e)=>UpdateEffect();trigger.SelectedIndexChanged+=(s,e)=>UpdateEffect();direction.SelectedIndexChanged+=(s,e)=>UpdateEffect();duration.ValueChanged+=(s,e)=>UpdateEffect();delay.ValueChanged+=(s,e)=>UpdateEffect();
  target.SelectedIndexChanged+=(s,e)=>{if(loading||list.SelectedIndex<0||target.SelectedItem==null)return;int n=list.SelectedIndex;slide.Animations[n].TargetKey=((Item)target.SelectedItem).Key;RefreshList(n);};
  var prepare=new Button{Text="Neuen Effekt vorbereiten",Height=34,Dock=DockStyle.Top};prepare.Click+=(s,e)=>{list.SelectedIndex=-1;};right.Controls.Add(prepare);
  var add=new Button{Text="Effekt hinzufügen",Height=36,Dock=DockStyle.Top};add.Click+=(s,e)=>{if(target.SelectedItem==null)return;var a=new ObjectAnimation{TargetKey=((Item)target.SelectedItem).Key,Effect=(AnimationEffect)effect.SelectedItem,Start=(AnimationStart)trigger.SelectedItem,Direction=(AnimationDirection)direction.SelectedItem,Duration=(double)duration.Value,Delay=(double)delay.Value};slide.Animations.Add(a);RefreshList(slide.Animations.Count-1);};right.Controls.Add(add);
  var bottom=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=100,Padding=new Padding(12)};Action<string,Action> button=(label,action)=>{var b=new Button{Text=label,AutoSize=true,Height=34};b.Click+=(s,e)=>action();bottom.Controls.Add(b);};
  button("↑ Nach oben",()=>MoveEffect(-1));button("↓ Nach unten",()=>MoveEffect(1));button("Effekt entfernen",()=>{int n=list.SelectedIndex;if(n<0)return;slide.Animations.RemoveAt(n);RefreshList(Math.Min(n,slide.Animations.Count-1));});button("Vorschau",()=>preview(slide));button("Übernehmen",()=>{DialogResult=DialogResult.OK;Close();});button("Abbrechen",()=>{DialogResult=DialogResult.Cancel;Close();});
  Controls.Add(list);Controls.Add(right);Controls.Add(bottom);Controls.Add(help);ButtonStyle.Apply(this);RefreshList(-1);
 }
 void RefreshList(int selection){loading=true;list.BeginUpdate();list.Items.Clear();int n=0;foreach(var a in slide.Animations){var item=slide.Items.FirstOrDefault(i=>i.Key==a.TargetKey);list.Items.Add((++n)+". "+a.Effect+" · "+(item==null?"Entferntes Objekt":item.ToString())+" · "+a.Start+" · "+a.Duration.ToString("0.##")+" s");}list.SelectedIndex=selection;list.EndUpdate();loading=false;LoadEffect();}
 void LoadEffect(){if(loading||list.SelectedIndex<0)return;loading=true;var a=slide.Animations[list.SelectedIndex];effect.SelectedItem=a.Effect;trigger.SelectedItem=a.Start;direction.SelectedItem=a.Direction;duration.Value=(decimal)a.Duration;delay.Value=(decimal)a.Delay;foreach(Item i in target.Items)if(i.Key==a.TargetKey){target.SelectedItem=i;break;}loading=false;}
 void UpdateEffect(){if(loading||list.SelectedIndex<0)return;int n=list.SelectedIndex;var a=slide.Animations[n];a.Effect=(AnimationEffect)effect.SelectedItem;a.Start=(AnimationStart)trigger.SelectedItem;a.Direction=(AnimationDirection)direction.SelectedItem;a.Duration=(double)duration.Value;a.Delay=(double)delay.Value;RefreshList(n);}
 void MoveEffect(int by){int n=list.SelectedIndex,t=n+by;if(n<0||t<0||t>=slide.Animations.Count)return;var a=slide.Animations[n];slide.Animations.RemoveAt(n);slide.Animations.Insert(t,a);RefreshList(t);}
}
class PresentationWindow:Form {
 readonly Deck deck;readonly Canvas canvas=new Canvas();readonly Label hint=new Label();readonly Timer timer=new Timer{Interval=16};readonly System.Diagnostics.Stopwatch watch=new System.Diagnostics.Stopwatch();int current;
 public event Action StateChanged,FrameChanged;
 public int CurrentIndex {get{return current;}}public Slide CurrentSlide {get{return deck.Slides[current];}}public AnimationPlayer CurrentPlayer {get{return canvas.Animation;}}public double CurrentTime {get{return canvas.AnimationTime;}}
 Rectangle? audienceBounds;
 public void PrepareAudience(Rectangle bounds){audienceBounds=bounds;hint.Visible=false;WindowState=FormWindowState.Normal;StartPosition=FormStartPosition.Manual;Bounds=bounds;}
 public void SetAudienceBounds(Rectangle bounds){audienceBounds=bounds;WindowState=FormWindowState.Normal;Bounds=bounds;}
 public void AdvancePresentation(){Next();}public void PreviousSlide(){current=Math.Max(0,current-1);Reset();}public void RestartSlide(){Reset();}public void SkipToNextSlide(){if(current+1<deck.Slides.Count){current++;Reset();}}
 public PresentationWindow(Deck d,int start){deck=d;current=start;FormBorderStyle=FormBorderStyle.None;WindowState=FormWindowState.Maximized;BackColor=Color.Black;KeyPreview=true;canvas.Dock=DockStyle.Fill;canvas.Presenting=true;canvas.BackColor=Color.Black;canvas.Deck=deck;hint.Dock=DockStyle.Bottom;hint.Height=30;hint.ForeColor=Color.LightGray;hint.BackColor=Color.Black;hint.TextAlign=ContentAlignment.MiddleCenter;hint.Text="←: vorherige Folie · → / Leertaste: nächste Folie · Klick / ↓: nächster Effekt · R: Neustart · Esc: Ende";Controls.Add(canvas);Controls.Add(hint);canvas.Click+=(s,e)=>Next();timer.Tick+=(s,e)=>{canvas.AnimationTime=watch.Elapsed.TotalSeconds;canvas.Invalidate();if(FrameChanged!=null)FrameChanged();};Shown+=(s,e)=>{if(audienceBounds.HasValue)Bounds=audienceBounds.Value;Reset();timer.Start();canvas.Focus();};}
protected override bool ProcessCmdKey(ref Message msg,Keys key){if(key==Keys.Escape){Close();return true;}if(key==Keys.Right||key==Keys.Space||key==Keys.PageDown){SkipToNextSlide();return true;}if(key==Keys.Down){Next();return true;}if(key==Keys.Left||key==Keys.PageUp){current=Math.Max(0,current-1);Reset();return true;}if(key==Keys.R){Reset();return true;}if(key==Keys.Home){current=0;Reset();return true;}if(key==Keys.End){current=deck.Slides.Count-1;Reset();return true;}return base.ProcessCmdKey(ref msg,key);}
 void Reset(){canvas.Slide=deck.Slides[current];canvas.Animation=new AnimationPlayer(canvas.Slide,deck.Width,deck.Height);watch.Restart();canvas.AnimationTime=0;canvas.Invalidate();if(StateChanged!=null)StateChanged();}
 void Next(){if(canvas.Animation==null)return;double now=watch.Elapsed.TotalSeconds;if(canvas.Animation.Advance(now)){canvas.AnimationTime=now;canvas.Invalidate();if(StateChanged!=null)StateChanged();return;}if(current+1<deck.Slides.Count){current++;Reset();}}
 protected override void Dispose(bool disposing){if(disposing){timer.Stop();timer.Dispose();watch.Stop();}base.Dispose(disposing);}
}
}
