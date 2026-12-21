using System;
using System.IO; using System.Linq;
using UndertaleModLib.Compiler;
var group = new CodeImportGroup(Data);
string here = Path.GetDirectoryName(FilePath);
foreach (var file in Directory.GetFiles(Path.Combine(here, "patched"), "*.gml").OrderBy(p => p))
{
    var key = Path.GetFileNameWithoutExtension(file);
    Console.WriteLine("Import " + key);
    group.QueueReplace(key,File.ReadAllText(file));
}
group.Import();

