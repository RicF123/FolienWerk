using System;
class LauncherRegression {
 static void Check(string input,string expected){if(Launcher.Quote(input)!=expected)throw new Exception("Argument falsch maskiert: "+input);}
 static void Main(){Check("a b.pptx","\"a b.pptx\"");Check("","\"\"");Check("C:\\folder\\","\"C:\\folder\\\\\"");Check("a\"b","\"a\\\"b\"");Console.WriteLine("PASS: Launcher maskiert Leerzeichen, Anführungszeichen und abschließende Backslashes.");}
}
