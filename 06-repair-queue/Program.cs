List<string> repairs = new List<string>
{
    "Replace antenna",
    "CANCELLED: Paint corridor",
    "Seal cargo hatch",
    "Recalibrate sensor",
    "CANCELLED: Move storage crate"
};

int jobNumber = 1;
Console.WriteLine("Jobs :");
foreach (string repair in repairs)
{
    if (repair.Contains("CANCELLED")) continue;

        Console.WriteLine($"Job {jobNumber}: {repair}");      
        jobNumber++;  
    // TODO: Hopp over kansellerte jobber og nummerer resten.
}
