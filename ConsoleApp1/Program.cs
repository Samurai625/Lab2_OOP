using System;
namespace ConsoleApp1
{
    internal class Program
    {
        static MyMatrix? A = null;
        static MyMatrix? B = null;
        static void Main()
        {


            while (true)
            {
                Console.WriteLine("\n==== ГОЛОВНЕ МЕНЮ ====");
                Console.WriteLine("1. Завдання 1 - Клас MyMatrix");
                Console.WriteLine("2. Завдання 2 - Клас MyFrac");
                Console.WriteLine("0. Вихід");
                Console.Write("Виберіть завдання (0-2): ");

                string choice = Console.ReadLine()!;
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        MatrixMenu();
                        break;
                    case "2":
                        FracMenu();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }

        static void MatrixMenu()
        {
            while (true)
            {
                Console.WriteLine("\n==== МЕНЮ ЗАВДАННЯ 1 - Клас MyMatrix ====");
                Console.WriteLine("1. Створити матрицю A");
                Console.WriteLine("2. Створиит матрицю B");
                Console.WriteLine("3. Вивести матриці A і B");
                Console.WriteLine("4. A + B");
                Console.WriteLine("5. A * B");
                Console.WriteLine("6. Транспонувати A");
                Console.WriteLine("7. Транспонувати B");
                Console.WriteLine("0. Повернутися до головного меню");
                Console.Write("Виберіть дію (0-7): ");

                string choice = Console.ReadLine()!;
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            A = CreateMatrix("A");
                            break;
                        case "2":
                            B = CreateMatrix("B");
                            break;
                        case "3":
                            PrintMatrices();
                            break;
                        case "4":
                            if (CheckAB())
                                Console.WriteLine("A + B = \n" + (A + B));
                            break;
                        case "5":
                            if (CheckAB())
                                Console.WriteLine("A * B = \n" + (A * B));
                            break;
                        case "6":
                            if (A != null)
                            {
                                A.TransponeMe();
                                Console.WriteLine("Матриця A транспонована.");
                            }
                            else Console.WriteLine("Матриця A не створена.");
                            break;
                        case "7":
                            if (B != null)
                            {
                                B.TransponeMe();
                                Console.WriteLine("Матриця B транспонована.");
                            }
                            else Console.WriteLine("Матриця B не створена.");
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка: " + ex.Message);
                }
            }
            static MyMatrix CreateMatrix(string name)
            {
                Console.WriteLine($"Введіть матрицю {name} у форматі рядків:");
                string input = "";
                string line;
                Console.WriteLine("Вводьте рядки. Пустий рядок - завершити:");
                while (true)
                {
                    line = Console.ReadLine()!;
                    if (string.IsNullOrWhiteSpace(line))
                        break;
                    input += line + "\n";
                }

                try
                {
                    MyMatrix m = new MyMatrix(input);
                    Console.WriteLine($"Матриця {name} створена ({m.Height}x{m.Width}).");
                    return m;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка створення матриці: " + ex.Message);
                    return null;
                }
            }

            static void PrintMatrices()
            {
                Console.WriteLine("Матриця A:");
                Console.WriteLine(A != null ? A.ToString() : "Не створена.");

                Console.WriteLine("Матриця B:");
                Console.WriteLine(B != null ? B.ToString() : "Не створена.");
            }

            static bool CheckAB()
            {
                if (A == null || B == null)
                {
                    Console.WriteLine("Обидві матриці повинні бути створені.");
                    return false;
                }
                return true;
            }
        }
        static void FracMenu()
        {
            MyFrac? f1 = null;
            MyFrac? f2 = null;

            while (true)
            {
                Console.WriteLine("\n==== МЕНЮ ЗАВДАННЯ 2 – Клас MyFrac ====");
                Console.WriteLine("1. Створити дріб f1");
                Console.WriteLine("2. Створити дріб f2");
                Console.WriteLine("3. Вивести дроби f1 та f2 (звичайний формат)");
                Console.WriteLine("4. Вивести f1 та f2 як ціла частина + дріб");
                Console.WriteLine("5. Вивести f1 та f2 у вигляді десяткового числа");
                Console.WriteLine("6. f1 + f2");
                Console.WriteLine("7. f1 - f2");
                Console.WriteLine("8. f1 * f2");
                Console.WriteLine("9. f1 / f2");
                Console.WriteLine("10. Обчислити CalcExpr1(n)");
                Console.WriteLine("11. Обчислити CalcExpr2(n)");
                Console.WriteLine("0. Повернутися до головного меню");

                Console.Write("Виберіть дію (0–11): ");
                string choice = Console.ReadLine()!;
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            f1 = ReadFrac("f1");
                            break;

                        case "2":
                            f2 = ReadFrac("f2");
                            break;

                        case "3":
                            Console.WriteLine("f1: " + (f1 != null ? f1.ToString() : "Не створений."));
                            Console.WriteLine("f2: " + (f2 != null ? f2.ToString() : "Не створений."));
                            break;

                        case "4":
                            if (CheckFracs(f1, f2))
                            {
                                Console.WriteLine("f1 = " + f1!.ToStringWithIntPart());
                                Console.WriteLine("f2 = " + f2!.ToStringWithIntPart());
                            }
                            break;

                        case "5":
                            if (CheckFracs(f1, f2))
                            {
                                Console.WriteLine("f1 = " + f1!.ToDouble());
                                Console.WriteLine("f2 = " + f2!.ToDouble());
                            }
                            break;

                        case "6":
                            if (CheckFracs(f1, f2))
                                Console.WriteLine("f1 + f2 = " + (f1! + f2!));
                            break;

                        case "7":
                            if (CheckFracs(f1, f2))
                                Console.WriteLine("f1 - f2 = " + (f1! - f2!));
                            break;

                        case "8":
                            if (CheckFracs(f1, f2))
                                Console.WriteLine("f1 * f2 = " + (f1! * f2!));
                            break;

                        case "9":
                            if (CheckFracs(f1, f2))
                                Console.WriteLine("f1 / f2 = " + (f1! / f2!));
                            break;

                        case "10":
                            Console.Write("Введіть n: ");
                            int n1 = int.Parse(Console.ReadLine()!);
                            Console.WriteLine("CalcExpr1(n) = " + MyFrac.CalcExpr1(n1));
                            break;

                        case "11":
                            Console.Write("Введіть n: ");
                            int n2 = int.Parse(Console.ReadLine()!);
                            Console.WriteLine("CalcExpr2(n) = " + MyFrac.CalcExpr2(n2));
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка: " + ex.Message);
                }
            }


            static MyFrac ReadFrac(string name)
            {
                Console.WriteLine($"Введіть дріб {name}:");

                Console.Write("Чисельник: ");
                long nom = long.Parse(Console.ReadLine()!);

                Console.Write("Знаменник: ");
                long denom = long.Parse(Console.ReadLine()!);

                return new MyFrac(nom, denom);
            }

            static bool CheckFracs(MyFrac? f1, MyFrac? f2)
            {
                if (f1 == null || f2 == null)
                {
                    Console.WriteLine("Потрібно створити обидва дроби.");
                    return false;
                }
                return true;
            }
        }
    }
}
