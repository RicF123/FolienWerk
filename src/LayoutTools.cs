using System;
using System.Linq;
using System.Drawing;
namespace Folienwerk {
static class LayoutTools {
 internal static RectangleF Bounds(Item i){return new RectangleF((float)i.X,(float)i.Y,(float)i.Width,(float)i.Height);}
 internal static void Place(Item item,Slide slide,double width,double height){
  // Retain shape size and aspect ratio, reducing only objects too big for the slide.
  double margin=24,gap=16;
  double factor=Math.Min(1,Math.Min(Math.Max(1,width-2*margin)/item.Width,Math.Max(1,height-2*margin)/item.Height));
  item.Width*=factor;item.Height*=factor;
  for(double y=margin;y+item.Height<=height-margin+.01;y+=16)
   for(double x=margin;x+item.Width<=width-margin+.01;x+=16){var r=new RectangleF((float)(x-gap/2),(float)(y-gap/2),(float)(item.Width+gap),(float)(item.Height+gap));if(!slide.Items.Any(other=>r.IntersectsWith(Bounds(other)))){item.X=x;item.Y=y;return;}}
  // No free area: cascade instead of silently rearranging existing work.
  item.X=Math.Min(Math.Max(margin,item.X+slide.Items.Count*12),Math.Max(margin,width-item.Width-margin));
  item.Y=Math.Min(Math.Max(margin,item.Y+slide.Items.Count*12),Math.Max(margin,height-item.Height-margin));
 }
 internal static void Snap(Item item,Slide slide,double width,double height,double tolerance){
  double bestX=tolerance,bestY=tolerance,dx=0,dy=0;
  var xs=new System.Collections.Generic.List<double>{0,width/2,width};var ys=new System.Collections.Generic.List<double>{0,height/2,height};
  foreach(var other in slide.Items.Where(o=>o!=item&&Math.Abs(o.Rotation)%360<.01)){xs.AddRange(new[]{other.X,other.X+other.Width/2,other.X+other.Width});ys.AddRange(new[]{other.Y,other.Y+other.Height/2,other.Y+other.Height});}
  if(Math.Abs(item.Rotation)%360>.01)return;
  foreach(double x in xs)foreach(double edge in new[]{item.X,item.X+item.Width/2,item.X+item.Width})if(Math.Abs(x-edge)<bestX){bestX=Math.Abs(x-edge);dx=x-edge;}
  foreach(double y in ys)foreach(double edge in new[]{item.Y,item.Y+item.Height/2,item.Y+item.Height})if(Math.Abs(y-edge)<bestY){bestY=Math.Abs(y-edge);dy=y-edge;}
  item.X+=dx;item.Y+=dy;
 }
 internal static void Columns(Slide slide,double width,double height,bool imageLeft){
  var image=slide.Items.First(i=>i.Kind=="image");var text=slide.Items.First(i=>i.Kind=="text"&&!string.IsNullOrWhiteSpace(i.Text));
  double margin=width*.06,gap=width*.04,column=(width-2*margin-gap)/2,available=height*.78,top=height*.11;
  double factor=Math.Min(column/image.Width,available/image.Height);image.Width*=factor;image.Height*=factor;
  image.X=(imageLeft?margin:margin+column+gap)+(column-image.Width)/2;image.Y=top+(available-image.Height)/2;
  text.X=imageLeft?margin+column+gap:margin;text.Y=top;text.Width=column;text.Height=available;
  image.Dirty=true;text.Dirty=true;
 }
}
}
