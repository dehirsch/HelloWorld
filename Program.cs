Console.ForegroundColor = ConsoleColor.Cyan;
Console.Write("Enter your name: ");
Console.ResetColor();
string name = Console.ReadLine() ?? "World";

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"Hello, {name}!");
Console.ResetColor();

Console.ForegroundColor = ConsoleColor.Cyan;
Console.Write("How old are you? ");
Console.ResetColor();
if (int.TryParse(Console.ReadLine(), out int age))
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Wow, {age} years old! Have a great day.");
}
else
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("That doesn't look like a number, but have a great day anyway!");
}
Console.ResetColor();
