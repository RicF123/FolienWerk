using System;
using System.Drawing;
using System.Windows.Forms;
namespace Folienwerk {
static class ButtonStyle {
 public static void Apply(Control parent){foreach(Control control in parent.Controls){var button=control as Button;if(button!=null){button.UseVisualStyleBackColor=false;button.BackColor=SystemInformation.HighContrast?SystemColors.Control:Color.FromArgb(248,250,255);button.ForeColor=SystemInformation.HighContrast?SystemColors.ControlText:Color.FromArgb(20,30,50);button.FlatStyle=FlatStyle.Flat;button.FlatAppearance.BorderColor=Color.FromArgb(120,135,160);button.FlatAppearance.BorderSize=1;button.FlatAppearance.MouseOverBackColor=Color.FromArgb(218,232,255);button.FlatAppearance.MouseDownBackColor=Color.FromArgb(190,214,250);button.Font=new Font("Segoe UI",11,FontStyle.Bold);button.Padding=new Padding(8,6,8,6);button.MinimumSize=new Size(100,40);button.AutoSize=true;button.AutoSizeMode=AutoSizeMode.GrowAndShrink;button.Margin=new Padding(4);}Apply(control);}}
}
class SlideReorder {
 const string Format="Folienwerk.SlideReorder";
 class Payload {public ListBox Owner;public Deck Deck;public Slide Slide;}
 readonly ListBox list;readonly Func<Deck> deck;readonly Action<int,int> move;readonly Action<string[]> files;Point start;Slide candidate,activeSlide;Deck activeDeck;readonly string dragToken=Guid.NewGuid().ToString("N");int insertion=-1;
 public SlideReorder(ListBox control,Func<Deck> currentDeck,Action<int,int> reorder,Action<string[]> droppedFiles){list=control;deck=currentDeck;move=reorder;files=droppedFiles;list.AllowDrop=true;
  list.MouseDown+=(s,e)=>{candidate=null;if(e.Button!=MouseButtons.Left)return;int n=list.IndexFromPoint(e.Location);if(n>=0&&n<deck().Slides.Count){candidate=deck().Slides[n];start=e.Location;}};
  list.MouseUp+=(s,e)=>candidate=null;
  list.MouseMove+=(s,e)=>{if(candidate==null||e.Button!=MouseButtons.Left)return;var threshold=new Rectangle(start.X-SystemInformation.DragSize.Width/2,start.Y-SystemInformation.DragSize.Height/2,SystemInformation.DragSize.Width,SystemInformation.DragSize.Height);if(threshold.Contains(e.Location))return;var slide=candidate;candidate=null;var data=new DataObject();activeSlide=slide;activeDeck=deck();data.SetData(Format,dragToken);try{list.DoDragDrop(data,DragDropEffects.Move);}finally{activeSlide=null;activeDeck=null;insertion=-1;list.Invalidate();}};
  list.DragEnter+=Over;list.DragOver+=Over;list.DragLeave+=(s,e)=>{insertion=-1;list.Invalidate();};
  list.DragDrop+=(s,e)=>{try{var payload=Read(e.Data);if(payload!=null){int from=deck().Slides.IndexOf(payload.Slide);int boundary=InsertionAt(list.PointToClient(new Point(e.X,e.Y)));int to=Destination(from,boundary,deck().Slides.Count);if(from>=0&&to>=0&&from!=to)move(from,to);}else if(e.Data.GetDataPresent(DataFormats.FileDrop))files((string[])e.Data.GetData(DataFormats.FileDrop));}finally{candidate=null;insertion=-1;list.Invalidate();}};
  list.DrawItem+=(s,e)=>{if(insertion<0)return;bool above=e.Index==insertion,below=insertion==list.Items.Count&&e.Index==list.Items.Count-1;if(!above&&!below)return;float y=above?e.Bounds.Top+2:e.Bounds.Bottom-2;using(var pen=new Pen(Color.FromArgb(85,55,220),4))e.Graphics.DrawLine(pen,8,y,list.ClientSize.Width-8,y);};
 }
 Payload Read(IDataObject data){if(data==null||!data.GetDataPresent(Format))return null;return string.Equals(data.GetData(Format) as string,dragToken,StringComparison.Ordinal)&&ReferenceEquals(activeDeck,deck())&&activeSlide!=null&&deck().Slides.Contains(activeSlide)?new Payload{Owner=list,Deck=activeDeck,Slide=activeSlide}:null;}
 void Over(object sender,DragEventArgs e){if(Read(e.Data)!=null){e.Effect=DragDropEffects.Move;Point p=list.PointToClient(new Point(e.X,e.Y));if(p.Y<20&&list.TopIndex>0)list.TopIndex--;else if(p.Y>list.ClientSize.Height-20&&list.TopIndex<list.Items.Count-1)list.TopIndex++;insertion=InsertionAt(p);list.Invalidate();}else{e.Effect=e.Data.GetDataPresent(DataFormats.FileDrop)?DragDropEffects.Copy:DragDropEffects.None;insertion=-1;}}
 int InsertionAt(Point point){int index=list.IndexFromPoint(point);if(index<0)return point.Y<0?list.TopIndex:list.Items.Count;var row=list.GetItemRectangle(index);return index+(point.Y>=row.Top+row.Height/2?1:0);}
 internal static int Destination(int source,int boundary,int count){if(source<0||source>=count||boundary<0||boundary>count)return -1;return Math.Max(0,Math.Min(count-1,boundary>source?boundary-1:boundary));}
}
}
