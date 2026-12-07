using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using Folienwerk;
class BrandingRegression {
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
 [STAThread] static void Main(string[] args){try{Run(args[0]);}catch(Exception ex){Console.WriteLine(ex);Environment.ExitCode=1;}}
 static void Run(string source){string exe=Path.Combine(source,"Folienwerk-Windows.exe");var assembly=Assembly.LoadFile(Path.GetFullPath(exe));using(var stream=assembly.GetManifestResourceStream("FolienWerk.AppIcon.ico")){Check(stream!=null,"App enthält eingebettetes FolienWerk-Symbol");using(var reader=new BinaryReader(stream)){Check(reader.ReadUInt16()==0&&reader.ReadUInt16()==1&&reader.ReadUInt16()==9,"Windows-Icon enthält neun Größen von 16 bis 256 Pixel");}}
  foreach(string name in new[]{"Folienwerk-Windows.exe","FolienWerk-Start.exe"})using(var icon=Icon.ExtractAssociatedIcon(Path.Combine(source,name)))using(var image=icon.ToBitmap()){Color center=image.GetPixel(image.Width/2,image.Height/2);Check(center.B>170&&center.R>50&&center.R<130&&center.G>40&&center.G<130,"Dateisymbol von "+name+" verwendet FolienWerk-Farben");}
 }
}
