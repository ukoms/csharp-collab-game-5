using System.Collections.Generic;

List<string> torba = new List<string>();
Console.WriteLine(torba.Count);
torba.Add("olowek");
if (!torba.Contains("olowek"))
{
    torba.Add("olowek");
}
Console.WriteLine(torba.Count);
List<string> kopia = new List<string>(torba);
kopia.Clear();
Console.WriteLine(torba.Count);
Console.WriteLine(torba.Remove("olowek"));
Console.WriteLine(torba.Remove("olowek"));
Console.WriteLine(torba.Count);
