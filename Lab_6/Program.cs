//try {
//    int x = 5;
//    int y = x / 0;
//    Console.WriteLine(y);
//} catch {
//    Console.WriteLine("Возникло исключение!");
//} finally {
//    Console.WriteLine("Блок finally");
//}
//Console.WriteLine("Конец программы");

//try
//{
//    int x = int.Parse(Console.ReadLine());
//    int y = x / 0;
//    Console.WriteLine($"Результата: {y}");
//} catch (DivideByZeroException ex)
//{
//    Console.WriteLine($"Ошибка: {ex.Message}");
//} catch (FormatException ex)
//{
//    Console.WriteLine($"Ошибка: {ex.Message}");
//} catch (Exception ex)
//{
//    Console.WriteLine($"Произошла ошибка: {ex.Message}");
//}
//Console.WriteLine("Конец программы");

//Console.Write("Введите первое число: ");
//double number1 = double.Parse(Console.ReadLine());
//Console.Write("Введите второе число: ");
//double number2 = double.Parse(Console.ReadLine());
//Console.Write("Введите операцию (+,-,*,/): ");
//string? op =  Console.ReadLine();
//double result = 0;

//try
//{
//    switch (op){
//        case "+": result = number1 + number2; break;
//        case "-": result = number1 - number2; break;
//        case "*": result = number1 * number2; break;
//        case "/":
//            if (number2 == 0)
//                throw new DivideByZeroException("Нельзя делить на ноль!");
//            result = number1 / number2; break;
//        default: Console.WriteLine("Неизвестная ошибка!"); return;
//    }
//} catch(FormatException){
//    Console.WriteLine("Ошибка ввода! Введите корректные числа.");
//} catch (DivideByZeroException ex){
//    Console.WriteLine($"Ошибка: {ex.Message}");
//} catch (Exception ex){
//    Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
//} finally{
//    Console.WriteLine("Работа калькулятора завершена.");
//}

//int number = 12;
//Console.WriteLine(number.ToString());
//bool boolean = true;
//Console.WriteLine(boolean.ToString());
//DateTime now = DateTime.Now;
//Console.WriteLine(now.ToString());
//object me = new();
//Console.WriteLine(me.ToString());

//int age = int.Parse("27");
//DateTime birthday = DateTime.Parse("4 July 1980");
//Console.WriteLine($"i was born {age} years ago.");
//Console.WriteLine($"My birthday is {birthday}.");
//Console.WriteLine($"My birthday is {birthday:D}.");

//Console.Write("Какой максимальный балл по дисциплинам? ");
//string? input = Console.ReadLine();
//if (int.TryParse(input, out int count))
//{
//    Console.WriteLine($"Это {count} баллов.");
//} else
//{
//    Console.WriteLine("Некорректный ввод.");
//}

//Console.Write("Введите сумму: ");
//string? amount = Console.ReadLine();
//try
//{
//    decimal amountValue = decimal.Parse(amount);
//} catch (FormatException) when (amount.Contains("$"))
//{
//    Console.WriteLine("В суммах нельзя использовать знак доллара!");
//} catch (FormatException)
//{
//    Console.WriteLine("Суммы должны содержать только цифры!");
//}

//try
//{
//    checked
//    {
//        int x = int.MaxValue - 1;
//        Console.WriteLine($"Initial value: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//    }
//} catch (OverflowException)
//{
//    Console.WriteLine("The code overflowed but i caught the exception");
//}

//static double Add(double a, double b)
//{
//    return a * b;
//}
//double a = 4.5;
//double b = 2.5;
//double answer = Add(a, b);
//Console.WriteLine($"{a} + {b} = {answer}");
//Console.WriteLine("Нажмите ENTER чтобы продолжить.");
//Console.ReadLine();

//Задание 1

//Console.Write("Введите первое число: ");
//double number1 = double.Parse(Console.ReadLine());
//Console.Write("Введите второе число: ");
//double number2 = double.Parse(Console.ReadLine());
//Console.Write("Введите операцию (+, -, *, /, ^): ");
//string? op = Console.ReadLine();
//double result = 0;

//try
//{
//    switch (op)
//    {
//        case "+": result = number1 + number2; break;
//        case "-": result = number1 - number2; break;
//        case "*": result = number1 * number2; break;
//        case "/":
//            if (number2 == 0)
//                throw new DivideByZeroException("Нельзя делить на ноль!");
//            result = number1 / number2; break;
//        case "^": result = Math.Pow(number1, number2); break;
//        default: Console.WriteLine("Неизвестная ошибка!"); return;
//    }
//}
//catch (FormatException)
//{
//    Console.WriteLine("Ошибка ввода! Введите корректные числа.");
//}
//catch (DivideByZeroException ex)
//{
//    Console.WriteLine($"Ошибка: {ex.Message}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
//}
//finally
//{
//    Console.WriteLine("Введите команду: 'EXIT' ");
//    string exit = Console.ReadLine().ToLower();
//    if (exit == "exit")
//        Console.WriteLine();
//    Console.WriteLine($"Работа калькулятора завершена, результат: {result}");
//}

//static double Add(double number1, double number2) { return number1 + number2; }
//static double Substract(double number1, double number2) { return number1 - number2; }
//static double Proizvedenie(double number1, double number2) { return number1 * number2; }
//static double Delenie(double number1, double number2) { return number1 / number2; }
//double answer1 = Add(number1, number2);
//double answer2 = Substract(number1, number2);
//double answer3 = Proizvedenie(number1, number2);
//double answer4 = Delenie(number1, number2);

//Console.WriteLine($"{number1} + {number2} = {answer1}");
//Console.WriteLine($"{number1} - {number2} = {answer2}");
//Console.WriteLine($"{number1} * {number2} = {answer3}");
//Console.WriteLine($"{number1} / {number2} = {answer4}");



//Задание 3


//Задание 4


//Задание 5

