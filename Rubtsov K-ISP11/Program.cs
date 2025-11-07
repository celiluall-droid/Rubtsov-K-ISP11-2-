using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rubtsov_K_ISP11
{
    internal class Program
    {
        static List<string> history = new List<string>();

        static void Main(string[] args)
        {
            while (true)
            {
                int number1, number2;

                Console.Write("Введите первое целое число: ");
                while (!int.TryParse(Console.ReadLine(), out number1))
                {
                    Console.Write("Некорректный ввод. Пожалуйста, введите целое число: ");
                }

                Console.Write("Введите второе целое число: ");
                while (!int.TryParse(Console.ReadLine(), out number2))
                {
                    Console.Write("Некорректный ввод. Пожалуйста, введите целое число: ");
                }

                ShowMenu();

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        {
                            int result = number1 + number2;
                            Console.WriteLine($"{number1} + {number2} = {result}");
                            AddToHistory($"{number1} + {number2} = {result}");
                            break;
                        }
                    case "2":
                        {
                            int result = number1 - number2;
                            Console.WriteLine($"{number1} - {number2} = {result}");
                            AddToHistory($"{number1} - {number2} = {result}");
                            break;
                        }
                    case "3":
                        {
                            int result = number1 * number2;
                            Console.WriteLine($"{number1} * {number2} = {result}");
                            AddToHistory($"{number1} * {number2} = {result}");
                            break;
                        }
                    case "4":
                        {
                            if (number2 == 0)
                            {
                                Console.WriteLine("Ошибка: деление на ноль невозможно.");
                            }
                            else
                            {
                                int result = number1 / number2;
                                Console.WriteLine($"{number1} / {number2} = {result}");
                                AddToHistory($"{number1} / {number2} = {result}");
                            }
                            break;
                        }
                    case "5":
                        {
                            Console.WriteLine("Выход из программы.");
                            return;
                        }
                    case "6":
                        ShowHistory();
                        break;
                    default:
                        Console.WriteLine("Некорректный выбор.");
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\nВыберите операцию:");
            Console.WriteLine("1. Сложение");
            Console.WriteLine("2. Вычитание");
            Console.WriteLine("3. Умножение");
            Console.WriteLine("4. Деление");
            Console.WriteLine("5. Выход");
            Console.WriteLine("6. Показать историю последних 5 операций");
            Console.Write("Ваш выбор: ");
        }

        static void AddToHistory(string operation)
        {
            if (history.Count == 5)
            {
                history.RemoveAt(0);
            }
            history.Add(operation);
        }

        static void ShowHistory()
        {
            Console.WriteLine("\nИстория последних 5 операций:");
            if (history.Count == 0)
            {
                Console.WriteLine("Нет выполненных операций.");
            }
            else
            {
                foreach (var op in history)
                {
                    Console.WriteLine(op);
                }
            }
        }
    }
}





