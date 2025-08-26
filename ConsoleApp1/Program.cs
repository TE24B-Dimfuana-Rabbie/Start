Console.WriteLine("Hello there");
Console.WriteLine("Who might you be..?");
string name = Console.ReadLine();

Console.WriteLine("Ah yes, " + name + " I remember you!");
Console.WriteLine("...What was your prefered drink?");
string drink = Console.ReadLine();

Console.WriteLine("Food?");
string food = Console.ReadLine();

Console.WriteLine("So you are " + name + " who prefers " + drink + " and " + food + " paired with that?");
string confirmation = Console.ReadLine();

string confirm = confirmation.ToLower();

if (confirm == "yes")
{
    Console.WriteLine("That's awsome!");
    confirmation = Console.ReadLine();
}
else
{
    Console.WriteLine("Hm, let's try that again.");
    Console.WriteLine("Your name?");
    name = Console.ReadLine();
    Console.WriteLine("Drink?");
    drink = Console.ReadLine();
    Console.WriteLine("Food?");
    food = Console.ReadLine();
    Console.WriteLine("Okay, I got that.");
    confirmation = Console.ReadLine();
}
 