using System;
using System.IO;
using System.Drawing;
namespace Folienwerk {
static class Branding {
 static Icon icon;
 internal static Icon Icon {get{if(icon==null){using(var input=typeof(Branding).Assembly.GetManifestResourceStream("FolienWerk.AppIcon.ico")){if(input!=null)using(var loaded=new Icon(input))icon=(Icon)loaded.Clone();}if(icon==null)icon=SystemIcons.Application;}return icon;}}
}
}
