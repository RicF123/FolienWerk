using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Windows.Forms;
class Launcher {
 internal static string Quote(string value){var result=new System.Text.StringBuilder("\"");int slashes=0;foreach(char c in value){if(c=='\\'){slashes++;continue;}if(c=='"'){result.Append('\\',slashes*2+1);result.Append('"');}else{result.Append('\\',slashes);result.Append(c);}slashes=0;}result.Append('\\',slashes*2);result.Append('"');return result.ToString();}
 [STAThread] static void Main(string[] args){try{string root=AppDomain.CurrentDomain.BaseDirectory;string version=File.ReadAllText(Path.Combine(root,"current.txt")).Trim();if(!System.Text.RegularExpressions.Regex.IsMatch(version,@"^[0-9]+\.[0-9]+\.[0-9]+$"))throw new Exception("Ungültige installierte Version.");string exe=Path.Combine(root,"versions",version,"Folienwerk-Windows.exe");if(!File.Exists(exe))throw new Exception("Die installierte Programmdatei fehlt.");Process.Start(new ProcessStartInfo(exe,string.Join(" ",args.Select(Quote))){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(exe)});}catch(Exception ex){MessageBox.Show(ex.Message+"\nBitte das aktuelle Paket aus GitHub Releases erneut installieren.","FolienWerk starten",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
}
