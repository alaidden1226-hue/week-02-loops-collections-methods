List<string> specimens = new List<string>();

bool exit=false;
while (!exit)
{
    
    Console.Write("Command (ADD/REMOVE/LIST/COUNT/QUIT): ");
    string? command = Console.ReadLine().ToUpper();

    // TODO: Implementer kommandoene.
    // Tips: specimens må IKKE opprettes på nytt inne i løkken.

     switch (command)
    {
        case "ADD":
        Console.Write("Enter the name of specimen:");
        string newItem=Console.ReadLine();
        if (!string.IsNullOrWhiteSpace (newItem) ){
        specimens.Add(newItem.ToUpper());
        Console.WriteLine("specimen added");
        }

        break;
        case "LIST":
        if (specimens.Count==0){ Console.WriteLine("The list is empty");break;}
         Console.WriteLine("List of specimens :");
        foreach (string item in specimens)
            {
                Console.WriteLine(item);
            }
            break;
        case "COUNT": Console.WriteLine($"The List Count is: {specimens.Count}");break;
        case "REMOVE":
        Console.Write("Enter the name of specimen:");
        string itemToRemove=Console.ReadLine().ToUpper();
                   if (!string.IsNullOrWhiteSpace( itemToRemove) )
                    { 
                        if (specimens.Contains(itemToRemove))
                        {
                             specimens.Remove(itemToRemove);
                             Console.WriteLine("the item was deleted.");
                        }else
                        {
                       Console.WriteLine("the item does not exist!");
                        }       
                   
                    }//
                    
                     
        break;

        case  "QUIT":exit=true;break;
        default: Console.WriteLine("unknown command ");  break;
            

    }

    /* if (command == "QUIT")
    {
        break;
    } */
}

