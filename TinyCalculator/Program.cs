Console.WriteLine("== Tiny Calculator ==");

Console.Write("Linker Operand: ");
Console.ForegroundColor = ConsoleColor.Green;
if (!int.TryParse(Console.ReadLine(), out int a))
{
    Console.ResetColor();
    Console.WriteLine("Fehler beim Umwandeln in eine Ganzzahl.");
    return;
}
Console.ResetColor();

Console.Write("Rechter Operand: ");
Console.ForegroundColor = ConsoleColor.Green;
if (!int.TryParse(Console.ReadLine(), out int b))
{
    Console.ResetColor();
    Console.WriteLine("Fehler beim Umwandeln in eine Ganzzahl.");
    return;
}
Console.ResetColor();
Console.WriteLine($"{a} + {b} = {a + b}");
