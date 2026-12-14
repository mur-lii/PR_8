//*************************************************************************
//* Практичсекая работа № 8                                               *
//* Выполнила: Трухина Е.Д., группа 2ИСП                                  *
//* Задание: составить программу циклической структуры: цикл с условием   *
//*************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.DarkMagenta;
            Console.Title = "Практическая работа 8";
            Console.ForegroundColor = ConsoleColor.White;

            bool continueProgram = true;

            while (continueProgram)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("Ряд: a_n = (3^n * n!) / (2n)!");
                    Console.WriteLine("Найти сумму членов, модуль которых >= ε\n");

                    Console.Write("Введите n = ");
                    int n = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Введите эпсилон = ");
                    double epsilon = Convert.ToDouble(Console.ReadLine());

                    double sum = 0;

                    int i = 1;
                    while (i <= n) // цикл с условием
                    {
                        Console.WriteLine($"\n---Член a{i}---");

                        //3^i 
                        double pow = Math.Pow(3, i);
                        Console.WriteLine($"3^{i} = {pow}");

                        //i! циклом с условием
                        double factN = 1;
                        Console.Write($"{i}! = 1");
                        int k = 2;
                        while (k <= i)
                        {
                            factN *= k;
                            Console.Write($" * {k}");
                            k++;
                        }
                        Console.WriteLine($" = {factN}");

                        //(2i)! циклом с условием
                        int twoI = 2 * i;
                        double fact2N = 1;
                        Console.Write($"({twoI})! = 1");
                        int m = 2;
                        while (m <= twoI)
                        {
                            fact2N *= m;
                            Console.Write($" * {m}");
                            m++;
                        }
                        Console.WriteLine($" = {fact2N}");

                        //Проверка на переполнение
                        if (double.IsInfinity(fact2N) || double.IsInfinity(pow * factN))
                        {
                            Console.WriteLine("Переполнение double — пропускаем член.");
                            i++;
                            continue;
                        }

                        //числитель
                        double numerator = pow * factN;
                        Console.WriteLine($"Числитель: {pow} * {factN} = {numerator}");

                        //a_i
                        double a = numerator / fact2N;
                        Console.WriteLine($"a_{i} = {numerator} / {fact2N} = {a}");

                        //сравнение модуля с ε и суммирование
                        if (Math.Abs(a) >= epsilon)
                        {
                            sum += a;
                            Console.WriteLine($"|{a}| >= {epsilon}. Сумма = {sum}");
                        }
                        else
                        {
                            Console.WriteLine($"|{a}| < {epsilon}.");
                        }

                        i++; // переход к следующему члену ряда
                    }

                    Console.WriteLine($"\nИтоговая сумма: {sum}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nОшибка: введено не число! Попробуйте снова.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("\nОшибка: число слишком большое или слишком маленькое!");
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("\nОшибка: деление на ноль!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nНепредвиденная ошибка: {ex.Message}");
                }

                bool answerA = false;

                while (!answerA)
                {
                    Console.Write("\nПродолжить выполнение программы? (да/нет): ");
                    string answer = Console.ReadLine();
                    if (answer == null) answer = "";

                    if (answer.ToLower() == "да") // ToLower позволяет писать "Да" или "ДА"
                    {
                        answerA = true;
                        Console.Clear();
                    }
                    else if (answer.ToLower() == "нет")
                    {
                        answerA = true;
                        continueProgram = false;
                        Console.WriteLine("Выход из программы. До свидания!");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Ошибка: введите \"да\" или \"нет\".");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                }
            }
        }
    }
}
