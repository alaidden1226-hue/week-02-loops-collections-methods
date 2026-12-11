string[] planetCodes = { "ORION-4", "KAPPA-9", "LYRA-2", "NOVA-7", "VEGA-3" };
bool found = false;
 Console.WriteLine("planet codes : "); 
foreach(string item in planetCodes)
{
 Console.WriteLine(item);   
}

// TODO: Skriv Length, første og siste element.
// TODO: Finn KAPPA-9 med en løkke.
Console.WriteLine($"The count of planet Codes is:{planetCodes.Length}");
Console.WriteLine($"The first planet Code is  :{planetCodes[0]}");
Console.WriteLine($"The last planet Code is  :{planetCodes[planetCodes.Length-1]}");


foreach(string item in planetCodes)
{
if (item.Equals("KAPPA-9")) found=true;    

} 
Console.WriteLine($"Found KAPPA-9: {found}");



/* Oppgaver:

Skriv antall elementer med .Length.
Skriv første og siste kode ved indeks.
Bruk en løkke til å finne om "KAPPA-9" finnes.
Lagre resultatet i found.
Ikke bruk LINQ eller Array.IndexOf.

 */