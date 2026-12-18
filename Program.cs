
try
{
    Console.Write("Введите целое число: ");
    int number = int.Parse(Console.ReadLine() ?? "");
    Console.WriteLine(number);
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: введите целое число");
}
Console.WriteLine();

List<int> testScores = new List<int>();
int[] inputsToTest = { 0, 100, -1, 101 };

foreach (int val in inputsToTest)
{
    try
    {
        AddScore(testScores, val);
    }
    catch (ArgumentOutOfRangeException)
    {
        Console.WriteLine($"Ошибка: результат {val} должен быть от 0 до 100");
    }
}
Console.WriteLine($"Сохранено результатов: {testScores.Count}");
Console.WriteLine();

string[] parseTests = { "abc", "0" };
foreach (string input in parseTests)
{
    if (int.TryParse(input, out int parsedNumber))
    {
        Console.WriteLine($"Принято число: {parsedNumber}");
    }
    else
    {
        Console.WriteLine("Не удалось прочитать целое число");
    }
}
Console.WriteLine();

int count = ReadCount();
Console.WriteLine($"Выбрано количество: {count}");

void AddScore(List<int> scores, int score)
{
    if (score < 0 || score > 100)
    {
        throw new ArgumentOutOfRangeException(
            nameof(score), "Результат должен быть от 0 до 100");
    }

    scores.Add(score);
}

int ReadCount()
{
    while (true)
    {
        Console.Write("Сколько результатов сохранить (0–10): ");
        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int count) && count >= 0 && count <= 10)
        {
            return count;
        }

        Console.WriteLine("Введите целое число от 0 до 10");
    }
}

