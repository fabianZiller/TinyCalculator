Console.WriteLine("== Tiny Calculator ==");

Console.Write("Linker Operand: ");
Console.ForegroundColor = ConsoleColor.Green;
if (!int.TryParse(ReadWithColor(), out int a))
{
    Console.WriteLine("Fehler beim Umwandeln in eine Ganzzahl.");
    return;
}

Console.Write("Rechter Operand: ");
if (!int.TryParse(ReadWithColor(), out int b))
{
    Console.WriteLine("Fehler beim Umwandeln in eine Ganzzahl.");
    return;
}
Console.WriteLine($"{a} + {b} = {a + b}");

static string? ReadWithColor()
{
    Console.ForegroundColor = ConsoleColor.Green;
    string? input = Console.ReadLine();
    Console.ResetColor();
    return input;
}
