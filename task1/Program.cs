// Запуск: dotnet run Program.cs
// Выход: введите q вместо первого числа.

while (true) {
    Console.Write("Первое число (q — выход): ");
    var s1 = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(s1)) {
        continue;
    }
    if (s1.Trim().Equals("q", StringComparison.OrdinalIgnoreCase)) {
        break;
    }

    if (!double.TryParse(s1, out var a)) {
        Console.WriteLine("Это не число");
        continue;
    }

    Console.Write("Второе число: ");
    if (!double.TryParse(Console.ReadLine(), out var b)) {
        Console.WriteLine("Это не число");
        continue;
    }

    Console.Write("Операция (+ - * /): ");
    var op = Console.ReadLine()?.Trim();

    if (op == "+") {
        Console.WriteLine(a + b);
    } else if (op == "-") {
        Console.WriteLine(a - b);
    } else if (op == "*") {
        Console.WriteLine(a * b);
    } else if (op == "/") {
        if (b == 0) {
            Console.WriteLine("На ноль делить нельзя");
        } else {
            Console.WriteLine(a / b);
        }
    } else {
        Console.WriteLine("Нужна одна из: + - * /");
    }
}
