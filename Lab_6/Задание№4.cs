//using System;
//class Program
//{
//    static void Main()
//    {
//        int number1 = GetValidInteger("Введите первое число: ");
//        int number2 = GetValidInteger("Введите второе число: ");

//        Console.Write("Введите операцию (+, -, *, /, ^): ");
//        string? op = Console.ReadLine();
//        double result = 0;

//        try
//        {
//            switch (op)
//            {
//                case "+":
//                    result = number1 + number2;
//                    break;
//                case "-":
//                    result = number1 - number2;
//                    break;
//                case "*":
//                    result = number1 * number2;
//                    break;
//                case "/":
//                    while (number2 == 0)
//                    {
//                        Console.WriteLine("Нельзя делить на ноль! Повторите ввод делителя: ");
//                        number2 = GetValidInteger("");
//                    }
//                    result = (double)number1 / number2;
//                    break;
//                case "^":
//                    result = Math.Pow(number1, number2);
//                    break;
//                default:
//                    Console.WriteLine("Неизвестная операция!");
//                    return;
//            }

//            Console.WriteLine($"Результат: {result}");
//        }
//        catch (FormatException)
//        {
//            Console.WriteLine("Ошибка ввода! Введите корректные числа.");
//        }
//        catch (DivideByZeroException ex)
//        {
//            Console.WriteLine($"Ошибка: {ex.Message}");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
//        }
//        finally
//        {
//            Console.WriteLine("Программа завершает работу.");
//        }
//    }

//    static int GetValidInteger(string prompt)
//    {
//        int number;
//        while (true)
//        {
//            try
//            {
//                Console.Write(prompt);
//                string? input = Console.ReadLine();

//                number = int.Parse(input);
//                break;
//            }
//            catch (FormatException)
//            {
//                Console.WriteLine("Ошибка: введен некорректный формат. Пожалуйста, введите целое число.");
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
//            }
//        }
//        return number;
//    }
//}