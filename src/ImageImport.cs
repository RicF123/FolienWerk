using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
namespace Folienwerk {
static class ImageImport {
 public static Item FromFile(string path,double slideWidth,double slideHeight){
  try{var info=new FileInfo(path);if(!info.Exists)throw new IOException("Datei nicht gefunden.");if(info.Length>64L*1024*1024)throw new IOException("Das Bild überschreitet das Dateilimit von 64 MB.");
   using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite))using(var image=Image.FromStream(stream,true,true))return FromImage(image,slideWidth,slideHeight);
  }catch(ArgumentException){throw new IOException("Das Bildformat kann nicht gelesen werden. Bitte das Bild als PNG oder JPG speichern und erneut einfügen.");}
 }
 public static Item FromImage(Image source,double slideWidth,double slideHeight){
  if(source==null)throw new IOException("Die Zwischenablage enthält kein lesbares Bild.");
  if(source.Width<1||source.Height<1||(long)source.Width*source.Height>64000000)throw new IOException("Das Bild ist zu groß (höchstens 64 Millionen Pixel).");
  using(var oriented=(Image)source.Clone()){
   // Respect phone-camera orientation without changing the source file or clipboard.
   if(Array.IndexOf(oriented.PropertyIdList,0x112)>=0){try{int value=oriented.GetPropertyItem(0x112).Value[0];RotateFlipType[] transforms={RotateFlipType.RotateNoneFlipNone,RotateFlipType.RotateNoneFlipNone,RotateFlipType.RotateNoneFlipX,RotateFlipType.Rotate180FlipNone,RotateFlipType.Rotate180FlipX,RotateFlipType.Rotate90FlipX,RotateFlipType.Rotate90FlipNone,RotateFlipType.Rotate270FlipX,RotateFlipType.Rotate270FlipNone};if(value>=1&&value<=8)oriented.RotateFlip(transforms[value]);}catch(ArgumentException){}}
   using(var normalized=new Bitmap(oriented.Width,oriented.Height,PixelFormat.Format32bppArgb))using(var buffer=new MemoryStream()){
    using(var g=Graphics.FromImage(normalized)){g.CompositingMode=System.Drawing.Drawing2D.CompositingMode.SourceCopy;g.DrawImage(oriented,new Rectangle(0,0,normalized.Width,normalized.Height),0,0,oriented.Width,oriented.Height,GraphicsUnit.Pixel);}
    normalized.Save(buffer,ImageFormat.Png);
    double width=Math.Min(420,Math.Max(1,slideWidth*.65)),height=width*normalized.Height/normalized.Width;
    double maxHeight=Math.Max(1,slideHeight*.7);if(height>maxHeight){width*=maxHeight/height;height=maxHeight;}
    return new Item{Kind="image",ImageBytes=buffer.ToArray(),X=70,Y=70,Width=width,Height=height,Text="",Dirty=true};
   }
  }
 }
}
}
