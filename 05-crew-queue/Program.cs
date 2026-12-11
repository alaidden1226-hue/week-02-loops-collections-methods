

List<string> crew = new List<string> { "Bex", "Ivo", "Nia" };
crew.Add("Mira");
crew.Add("Sol");
crew.Remove("Bex");

// TODO: Endre listen etter instruksjonene.
Console.WriteLine($"Crew count: {crew.Count}");
// TODO: Skriv alle navn med en løkke.

foreach(string item in crew) Console.WriteLine($"{item}");


/* 
Hovedfokus: List, Add, Remove og Count

En transportkø endrer seg mens programmet kjører.

Start med listen i Program.cs og gjør dette i rekkefølge:

1 Legg til "Mira" og "Sol".
2 Fjern "Bex".
3 Skriv antall personer med .Count.
4 Iterer over den ferdige listen og skriv alle navn.
Bruk List<string>, Add, Remove og Count. */