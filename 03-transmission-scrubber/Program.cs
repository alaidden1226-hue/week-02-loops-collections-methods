string transmission = "AX?19??Q";
int markerCount = 0;
string positions="";

// TODO: Bruk for og transmission[i].

for (int index=0;index<transmission.Length;index++)
{
    if (transmission[index]=='?')
    {
       markerCount++; 
       positions+=index.ToString()+",";
    }

}
Console.WriteLine($"Marker count: {markerCount}");

Console.WriteLine($"Marker postions: {positions.Remove(positions.Length-1)}");


/* Hovedfokus: for-løkke og string-indeksering

En overføring skal undersøkes tegn for tegn ved hjelp av indeks.

Bruk en vanlig for-løkke fra 0 til transmission.Length - 1.

Finn:

hvor mange ? som finnes
indeksene der ? forekommer
Eksempel: "AX?19??Q" har markører på indeks 2, 5, 6.

Ikke bruk foreach i denne oppgaven.
 */
