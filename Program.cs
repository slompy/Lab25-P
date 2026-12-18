
// try
// {
//     Console.Write("Введите целое число: ");
//     int number = int.Parse(Console.ReadLine() ?? "");
//     Console.WriteLine(number);
// }
// catch (FormatException)
// {
//     Console.WriteLine("Ошибка: введите целое число");
// }
// Console.WriteLine();

// List<int> testScores = new List<int>();
// int[] inputsToTest = { 0, 100, -1, 101 };

// foreach (int val in inputsToTest)
// {
//     try
//     {
//         AddScore(testScores, val);
//     }
//     catch (ArgumentOutOfRangeException)
//     {
//         Console.WriteLine($"Ошибка: результат {val} должен быть от 0 до 100");
//     }
// }
// Console.WriteLine($"Сохранено результатов: {testScores.Count}");
// Console.WriteLine();

// string[] parseTests = { "abc", "0" };
// foreach (string input in parseTests)
// {
//     if (int.TryParse(input, out int parsedNumber))
//     {
//         Console.WriteLine($"Принято число: {parsedNumber}");
//     }
//     else
//     {
//         Console.WriteLine("Не удалось прочитать целое число");
//     }
// }
// Console.WriteLine();

// int count = ReadCount();
// Console.WriteLine($"Выбрано количество: {count}");

// void AddScore(List<int> scores, int score)
// {
//     if (score < 0 || score > 100)
//     {
//         throw new ArgumentOutOfRangeException(
//             nameof(score), "Результат должен быть от 0 до 100");
//     }

//     scores.Add(score);
// }

// int ReadCount()
// {
//     while (true)
//     {
//         Console.Write("Сколько результатов сохранить (0–10): ");
//         string input = Console.ReadLine() ?? "";

//         if (int.TryParse(input, out int count) && count >= 0 && count <= 10)
//         {
//             return count;
//         }

//         Console.WriteLine("Введите целое число от 0 до 10");
//     }
// }

int count = ReadCount();
List<int> scores = new List<int>();
int errors = 0;

while (scores.Count < count)
{
    try
    {
        Console.Write($"Результат {scores.Count + 1}: ");
        int score = int.Parse(Console.ReadLine() ?? "");
        AddScore(scores, score);
        Console.WriteLine("Результат сохранён");
    }
    catch (FormatException)
    {
        errors++;
        Console.WriteLine("Ошибка: введите целое число");
    }
    catch (OverflowException)
    {
        errors++;
        Console.WriteLine("Ошибка: число вне диапазона int");
    }
    catch (ArgumentOutOfRangeException)
    {
        errors++;
        Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
    }
    finally
    {
        Console.WriteLine("Попытка ввода завершена");
    }
}

Console.WriteLine();
Console.WriteLine(">>> Итоги ввода <<<");
Console.WriteLine();
Console.WriteLine($"Сохранено результатов: {scores.Count}");
Console.WriteLine($"Ошибок ввода результатов: {errors}");
Console.WriteLine("Результаты:");

if (scores.Count == 0)
{
    Console.WriteLine("Список пуст");
    Console.WriteLine("Сумма: 0");
    Console.WriteLine("Среднее не вычисляется: список пуст");
}
else
{
    for (int i = 0; i < scores.Count; i++)
    {
        Console.WriteLine($"{i}: {scores[i]}");
    }

    int sum = SumScores(scores);
    double average = (double)sum / scores.Count;
    Console.WriteLine($"Сумма: {sum}");
    Console.WriteLine($"Среднее: {average}");
}

Console.WriteLine();
Console.WriteLine("Самостоятельное задание 2");

try
{
    Console.Write("Введите индекс результата: ");
    int index = int.Parse(Console.ReadLine()!);
    int foundScore = GetScoreAt(scores, index);
    Console.WriteLine($"Результат по индексу {index}: {foundScore}");
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: введите целое число");
}
catch (OverflowException)
{
    Console.WriteLine("Ошибка: число вне диапазона int");
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Недопустимый индекс");
}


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

int SumScores(List<int> scores)
{
    int sum = 0;
    for (int i = 0; i < scores.Count; i++)
    {
        sum += scores[i];
    }
    return sum;
}

int GetScoreAt(List<int> scores, int index)
{
    if (index < 0 || index >= scores.Count)
    {
        throw new ArgumentOutOfRangeException(nameof(index));
    }

    return scores[index];
}
