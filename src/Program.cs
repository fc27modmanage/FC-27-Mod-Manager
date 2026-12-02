using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

var path = args.Length > 0 ? args[0] : "configs/load_order.json";
if (!File.Exists(path))
{
    Console.Error.WriteLine($"Manifest not found: {path}");
    return 1;
}

using var doc = JsonDocument.Parse(File.ReadAllText(path));
var seen = new HashSet<int>();
int active = 0;

foreach (var mod in doc.RootElement.GetProperty("mods").EnumerateArray())
{
    int prio = mod.GetProperty("priority").GetInt32();
    string file = mod.GetProperty("file").GetString() ?? "";
    if (!seen.Add(prio))
    {
        Console.Error.WriteLine($"Duplicate priority {prio} on {file}");
        return 2;
    }
    if (mod.GetProperty("enabled").GetBoolean()) active++;
}

Console.WriteLine($"OK {doc.RootElement.GetProperty("game").GetString()} ({active} enabled packages)");
return 0;
