List<string> manifest = new List<string> { "LENS", "BATTERY", "FILTER", "CABLE" };

Console.WriteLine($"The List items:{string.Join(",",manifest)}");

Console.WriteLine(ContainsItem(manifest, "FILTER"));
Console.WriteLine(ContainsItem(manifest, "WRENCH"));

static bool ContainsItem(List<string> items, string search)
{

Console.Write($"does {search} exist in the list: ");    
 bool result=false;

foreach (string item in items)
    {
        if (item.Equals(search))
        {
            result=true;
            break;
        }
    }    
    return result;
}
