Console.WriteLine(FormatSignal("moon-base"));
Console.WriteLine(FormatSignal("relay-7"));
Console.WriteLine(FormatSignal("cargo-deck"));

static string FormatSignal(string source)
{
    // TODO: Returner formatert string.
    return $"[SIGNAL FROM: {source.ToUpper()}]";
}


/* 
[SIGNAL FROM: MOON-BASE]

Metoden skal returnere stringen, ikke skrive den direkte.
Main/top-level-koden skal kalle metoden minst tre ganger med ulike verdier og skrive returverdien.
Gjør kilden uppercase med .ToUpper().
 */