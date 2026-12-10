Console.WriteLine("== TINY Calculator ==");

Console.Write("Operator eingeben [+ - * /]: ");
string? op;
while (true)
{
    op = ReadWithColor();
    if (op == "+" || op == "-" || op == "*" || op == "/")
    {
        break;
    }
    else
    {
        PrintError("Bitte Operator + - * / eingeben");
        Console.Write("Operator eingeben [+ - * /]: ");
    }
}

Console.Write("Zahl 1: ");
string? input1;
double a, b;
while (true)
{
    input1 = ReadWithColor();
    if (!double.TryParse(input1, out a))
    {
        PrintError("Fehler gib eine gueltige Zahl ein");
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
        PrintError("Fehler gib eine gueltige Zahl ein");
        Console.Write("Zahl 2: ");
    }
    else if(op == "/" && input2 == "0")
    {
        PrintError("Divisor darf nicht 0 sein");
        Console.Write("Zahl 2: ");
    }
    else
    {
        break;
    }
}
Console.WriteLine();




double ergebnis = 0;
if (op == "+") ergebnis = a + b;
if (op == "-") ergebnis = a - b;
if (op == "*") ergebnis = a * b;
if (op == "/") ergebnis = a / b;

Console.WriteLine();
Console.WriteLine($"{a} {op} {b} = {ergebnis}");



string? ReadWithColor()
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    string? input = Console.ReadLine();
    Console.ResetColor();
    return input;
}

void PrintError(string nachricht)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(nachricht);
    Console.ResetColor();
}

