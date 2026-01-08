using System.Reflection;
Console.Write("Path: ");
var path = Console.ReadLine();
string[] fileEntries = System.IO.Directory.GetFiles(@$"{path}");
foreach (string file in fileEntries)
{
    if (!Path.HasExtension(file))
        File.Move(file, file + ".jpeg");
}
Console.WriteLine("Success!");
Console.ReadKey();