using System.Text;
using Task2;

Console.OutputEncoding = Encoding.UTF8;

const string Prompt = "Введите марку автомобиля или done для остановки ввода: ";

while (true)
{
    Console.Write(Prompt);
    var line = Console.ReadLine();
    if (line is null)
        break;

    var input = line.Trim();
    if (input.Equals("done", StringComparison.OrdinalIgnoreCase))
        break;

    if (input.Length == 0)
    {
        Console.WriteLine("Пусто — напишите марку или done.");
        continue;
    }

    if (!Enum.TryParse<CarType>(input, ignoreCase: true, out var carType))
    {
        Console.WriteLine($"Такой марки нет ({input}). Есть: Tesla, BMW, Mercedes, Toyota.");
        continue;
    }

    Console.WriteLine(CarFactory.Create(carType).GetDescription());
}
