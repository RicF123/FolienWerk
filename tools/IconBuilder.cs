using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
class IconBuilder {
 static GraphicsPath Rounded(float x,float y,float w,float h,float r){var p=new GraphicsPath();p.AddArc(x,y,r*2,r*2,180,90);p.AddArc(x+w-r*2,y,r*2,r*2,270,90);p.AddArc(x+w-r*2,y+h-r*2,r*2,r*2,0,90);p.AddArc(x,y+h-r*2,r*2,r*2,90,90);p.CloseFigure();return p;}
 static Bitmap Render(int size){var image=new Bitmap(size,size,PixelFormat.Format32bppArgb);using(var g=Graphics.FromImage(image)){g.SmoothingMode=SmoothingMode.AntiAlias;g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.ScaleTransform(size/256f,size/256f);using(var tile=Rounded(8,8,240,240,54))using(var b=new SolidBrush(Color.FromArgb(79,70,229)))g.FillPath(b,tile);using(var back=Rounded(38,43,161,123,14))using(var b=new SolidBrush(Color.FromArgb(180,184,255)))g.FillPath(b,back);using(var front=Rounded(55,64,163,125,14))g.FillPath(Brushes.White,front);using(var b=new SolidBrush(Color.FromArgb(79,70,229)))g.FillPolygon(b,new[]{new PointF(116,93),new PointF(116,160),new PointF(169,126.5f)});}return image;}
 static void Main(string[] args){Directory.CreateDirectory(args[0]);int[] sizes={16,20,24,32,40,48,64,128,256};var images=new List<byte[]>();foreach(int size in sizes)using(var image=Render(size))using(var data=new MemoryStream()){image.Save(data,ImageFormat.Png);images.Add(data.ToArray());if(size==256)image.Save(Path.Combine(args[0],"FolienWerk.png"),ImageFormat.Png);}using(var output=new BinaryWriter(File.Create(Path.Combine(args[0],"FolienWerk.ico")))){output.Write((ushort)0);output.Write((ushort)1);output.Write((ushort)sizes.Length);int offset=6+16*sizes.Length;for(int n=0;n<sizes.Length;n++){output.Write((byte)(sizes[n]==256?0:sizes[n]));output.Write((byte)(sizes[n]==256?0:sizes[n]));output.Write((byte)0);output.Write((byte)0);output.Write((ushort)1);output.Write((ushort)32);output.Write(images[n].Length);output.Write(offset);offset+=images[n].Length;}foreach(var bytes in images)output.Write(bytes);}}
}
