using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Windows.Forms;
using Folienwerk;
class ImageRegression {
 static BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);Console.WriteLine("PASS "+message);}
 static object Get(Editor e,string name){return typeof(Editor).GetField(name,flags).GetValue(e);}
 static void Call(Editor e,string name,params object[] values){typeof(Editor).GetMethod(name,flags).Invoke(e,values);}
 static Deck Data(Editor e){return (Deck)Get(e,"deck");}
 [STAThread] static void Main(string[] args){try{Run(args[0]);}catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;}}
 static void Run(string dir){Directory.CreateDirectory(dir);var png=Path.Combine(dir,"Test Bild mit Umlaut ä.png");
  using(var image=new Bitmap(320,160,PixelFormat.Format32bppArgb)){
   using(var g=Graphics.FromImage(image)){g.Clear(Color.Transparent);g.FillRectangle(Brushes.Coral,20,20,280,120);}image.Save(png,ImageFormat.Png);
   var formats=new[]{ImageFormat.Png,ImageFormat.Jpeg,ImageFormat.Bmp,ImageFormat.Gif,ImageFormat.Tiff};foreach(var format in formats){var path=Path.Combine(dir,"image-"+format.ToString()+".bin");image.Save(path,format);var imported=ImageImport.FromFile(path,960,540);Check(imported.Kind=="image"&&Math.Abs(imported.Width/imported.Height-2)<.0001,"Bild laden und proportional skalieren: "+format);using(var st=new MemoryStream(imported.ImageBytes))using(var decoded=Image.FromStream(st))Check(decoded.Width==320&&decoded.Height==160,"Eingebettete PNG-Pixeldaten gültig: "+format);using(var writable=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.None))Check(writable.CanWrite,"Quellbild nach Import nicht gesperrt: "+format);}
   var clipboardImage=ImageImport.FromImage(image,960,540);Check(clipboardImage.ImageBytes.Length>0,"Bildobjekt aus Zwischenablagepfad normalisieren");
  }
  using(var e=new Editor()){
   int before=Data(e).Slides[0].Items.Count;Call(e,"ImportImages",(object)new[]{png});Check(Data(e).Slides[0].Items.Count==before+1&&((Canvas)Get(e,"canvas")).Selected.Kind=="image","Dateiimport fügt sichtbares ausgewähltes Bild in aktuelle Folie ein");
   using(var b=new Bitmap(960,540))using(var g=Graphics.FromImage(b)){Canvas.DrawSlide(g,Data(e).Slides[0],960,540,false);var i=Data(e).Slides[0].Items.Last();var pixel=b.GetPixel((int)(i.X+i.Width/2),(int)(i.Y+i.Height/2));Check(pixel.R>200&&pixel.G<180,"Bildinhalt wird tatsächlich auf der Folie gerendert");b.Save(Path.Combine(dir,"insert-preview.png"));}
   Call(e,"Undo",false);Check(Data(e).Slides[0].Items.Count==before,"Bildeinfügen rückgängig machen");Call(e,"Undo",true);Check(Data(e).Slides[0].Items.Count==before+1,"Bildeinfügen wiederholen");
   var canvas=(Canvas)Get(e,"canvas");Check(canvas.AllowDrop,"Arbeitsfläche nimmt Datei-Drag-and-drop an");var drop=new DataObject();drop.SetData(DataFormats.FileDrop,new[]{png});typeof(Control).GetMethod("OnDragDrop",flags).Invoke(canvas,new object[]{new DragEventArgs(drop,0,0,0,DragDropEffects.Copy,DragDropEffects.Copy)});Check(Data(e).Slides[0].Items.Count==before+2,"Datei-Drop auf Arbeitsfläche führt Bildeinfügen aus");
   Call(e,"HandleFiles",(object)new[]{png,png});Check(Data(e).Slides[0].Items.Count==before+4,"Mehrere Bilddateien gemeinsam einfügen");Call(e,"Undo",false);Check(Data(e).Slides[0].Items.Count==before+2,"Mehrfachimport ist ein einzelner Undo-Schritt");
   string pptx=Path.Combine(dir,"images-inserted.pptx");Data(e).Save(pptx);var reopened=Deck.Open(pptx);Check(reopened.Slides[0].Items.Count(i=>i.Kind=="image")==2,"Eingefügte Bilder bleiben nach Speichern/Öffnen erhalten");
   var embedded=reopened.Slides[0].Items.First(i=>i.Kind=="image");using(var ms=new MemoryStream(embedded.ImageBytes))using(var img=new Bitmap(ms))Check(img.GetPixel(0,0).A==0,"Transparenter PNG-Hintergrund bleibt erhalten");
   typeof(Editor).GetField("dirty",flags).SetValue(e,false);
  }
  var invalid=Path.Combine(dir,"invalid.png");File.WriteAllText(invalid,"kein Bild");bool rejected=false;try{ImageImport.FromFile(invalid,960,540);}catch(IOException){rejected=true;}Check(rejected,"Ungültige Bilddatei liefert verständlichen Fehler");
 }
}
