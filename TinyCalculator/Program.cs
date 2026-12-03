Console.WriteLine("== Tiny Calculator ==");

Console.Write("Linker Operand: ");
if (!int.TryParse(Console.ReadLine(), out int a))
{
    Console.WriteLine("Fehler beim Umwandeln in eine Ganzzahl.");
    return;
}
Console.Write("Rechter Operand: ");
if (!int.TryParse(Console.ReadLine(), out int b))
{
    Console.WriteLine("Fehler beim Umwandeln in eine Ganzzahl.");
    return;
}
Console.WriteLine($"{a} + {b} = {a + b}");
