
Check(CanContain(10, 6, 4));
Check(CanContain(10, 6, 5));
Check(CanContain(10, 0, 10));


static void Check(bool accepted)
{
if (accepted)
{
    Console.WriteLine("ACCEPTED");
}
else
{
    Console.WriteLine("REJECTED");
}
    

}
static bool CanContain(int capacity, int occupied, int incoming)
{    
   
    Console.Write($"({capacity},{occupied},{incoming})->");
    
    bool result=(capacity>=(occupied+incoming));
 
    return result;
}

/* 
(10, 6, 4) → true
(10, 6, 5) → false
(10, 0, 10) → true

 */