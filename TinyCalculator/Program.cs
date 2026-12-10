Console.WriteLine("== TINY Calculator ==");
Console.Write("Zahl 1: ");
string? input1;
double a, b;
while (true)
{
    input1 = ReadWithColor();
    if (!double.TryParse(input1, out a))
    {
        ErrorColor();
        Console.Write("Zahl 1: ");
    }
    else
    {
        break;
    }
}
Console.Write("Zahl 2: ");
string? input2;
while (true)
{
    input2 = ReadWithColor();
    if (!double.TryParse(input2, out b))
    {
        ErrorColor();
        Console.Write("Zahl 2: ");
    }
    else
    {
        break;
    }
}
Console.WriteLine();
Console.WriteLine($"{a} + {b} = {a + b}");
Console.WriteLine($"{a} - {b} = {a - b}");
Console.WriteLine($"{a} * {b} = {a * b}");
Console.WriteLine($"{a} / {b} = {a / b}");



string? ReadWithColor()
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    string? input = Console.ReadLine();
    Console.ResetColor();
    return input;
}

ConsoleColor ErrorColor()
{
    ConsoleColor color = ConsoleColor.Red;
    Console.ForegroundColor = color;
    Console.WriteLine("Fehler: Bitte gültige Zahl eingeben");
    Console.ResetColor();
    return color;
    
}

