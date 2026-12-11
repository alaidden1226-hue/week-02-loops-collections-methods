while (true)
{
    Console.Write("Command: ");
    string? command = Console.ReadLine();

if (string.IsNullOrEmpty(command) || command.ToUpper().Equals("EXIT")) break;
System.Console.WriteLine($"the command is:{command}");

    // TODO: Avslutt med break når command er EXIT eller null.
    // TODO: Ellers skriv Received: <command>.
}

Console.WriteLine("Receiver stopped.");

//test some code
/* Bruk while (true) eller tilsvarende kontinuerlig løkke.
Les input med Console.ReadLine().
Når input er EXIT, bruk break.
All annen input skal skrives tilbake som Received: ....
null kan behandles som EXIT.
 */



