Console.Write("Введите первое число: ");
double number1 = double.Parse(Console.ReadLine());
Console.Write("Введите второе число: ");
double number2 = double.Parse(Console.ReadLine());
Console.Write("Введите операцию (+,-,*,/): ");
string? op = Console.ReadLine();
double result = 0;

try
{
    switch (op)
    {
        case "+": result = number1 + number2; break;
        case "-": result = number1 - number2; break;
        case "*": result = number1 * number2; break;
        case "/":
            if (number2 == 0)
                throw new DivideByZeroException("Нельзя делить на ноль!");
            result = number1 / number2; break;
        default: Console.WriteLine("Неизвестная ошибка!"); return;
    }
    Console.WriteLine($"Результат: {result}");
}
catch (FormatException)
{
    Console.WriteLine("Ошибка ввода! Введите корректные числа.");
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
}
finally
{
    Console.WriteLine("Работа калькулятора завершена.");
}