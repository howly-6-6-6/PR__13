//**************************************************
//* Практическая работа #13                        *
//* Выполнил: Ширкунов К.Е, группа 2-ИСП           *
//* Задание 8: Рекурсивные функции                 *
//**************************************************
using System;

namespace PR_13
{
    class Program
    {
        const int MaxN = 10000; // ограничение n, чтобы рекурсия не переполнила стек

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Title = "Практическая работа #13";

            int answer = 1; // переменная для повтора программы
            while (answer == 1)
            {
                Console.Clear();
                try
                {
                    Console.WriteLine("Здравствуйте!");
                    Console.WriteLine("Программа находит сумму гармонических чисел 1 + 1/2 + ... + 1/n.");

                    int n = InputNumber($"Введите n (от 1 до {MaxN}): ", 1, MaxN);

                    Console.WriteLine($"\nИтеративный способ: {HarmonicIterative(n):F6}");
                    Console.WriteLine($"Рекурсивный способ: {HarmonicRecursive(n):F6}");
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }

                answer = InputNumber("\nХотите повторить программу? (1 - да, 0 - нет): ", 0, 1);
            }
        }

        // функция итеративного вычисления суммы 1 + 1/2 + ... + 1/n
        static double HarmonicIterative(int n)
        {
            double sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += 1.0 / i;
            }
            return sum;
        }

        // функция рекурсивного вычисления суммы 1 + 1/2 + ... + 1/n
        static double HarmonicRecursive(int n)
        {
            if (n == 1) return 1.0; // базовый случай
            return 1.0 / n + HarmonicRecursive(n - 1);
        }

        // функция ввода целого числа в диапазоне [min; max] с повтором при ошибке
        static int InputNumber(string prompt, int min, int max)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    int value = Convert.ToInt32(Console.ReadLine());
                    if (value < min || value > max)
                    {
                        throw new ArgumentException($"Число должно быть от {min} до {max}.");
                    }
                    return value;
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
            }
        }

        // единая функция обработки исключений
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка! {ex.Message}");
            Console.ForegroundColor = ConsoleColor.Black;
        }
    }
}