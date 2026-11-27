using System;
using System.Diagnostics;

namespace LabOsnv3
{
    class Program
    {
       



        static void Main(string[] args)
        {

           

            bool run = true;

            while (run)
            {
                menu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        game();
                        break;
                    case "2":
                        author();
                        break;
                    case "3":
                        output();
                        break;
                    case "4":
                        run = !exit();
                        
                        break;
                    default:
                        Console.WriteLine(" Неверный пункт меню. ");
                        break;
                }
            }
        }

        static void menu()
        {
            Console.WriteLine(" Меню ");
            Console.WriteLine(" 1. Отгадай ответ ");
            Console.WriteLine(" 2. Об авторе ");
            Console.WriteLine(" 3. Сортировка массива ");
            Console.WriteLine(" 4. Выход ");
            Console.Write(" Выбор: ");
        }

        static double read(string text)
        {
            double val = 0;
            bool ok = false;
            while (!ok)
            {
                Console.Write(text);
                string input = Console.ReadLine();
                if (double.TryParse(input, out val))
                {
                    ok = true;
                }
                else
                {
                    Console.WriteLine(" Не число ");
                }
            }
            return val;
        }

        static int length()
        {
            int size = 0;
            bool ok = false;
            while (!ok)
            {
                Console.Write(" Введи размер массива n (от 1 до 10): ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out size))
                {
                    if (size > 0)
                    {
                        ok = true;
                    }
                    else
                    {
                        Console.WriteLine(" Размер должен быть больше 0 и не больше 10 ");
                    }
                }
                else
                {
                    Console.WriteLine(" Не число ");
                }
            }
            return size;
        }

        static double calc(double a, double b)
        {
            if (b + 2 <= 0 || Math.Log(b + 2) == 0)
            {
                return 0;
            }
            double res = -4 * Math.Pow(Math.Sin(3 * a), 3) + Math.Sqrt(b) / Math.Log(b + 2);
            return res;
        }

        static void guess(double answer)
        {
            int attempt = 3;
            bool yep = false;

            Console.WriteLine(" Угадай число с 3 попыток ");

            while (attempt > 0 && !yep)
            {
                Console.Write($" Попыток осталось {attempt}. Твой ответ: ");
                string input = Console.ReadLine();
                double user = 0;

                if (double.TryParse(input, out user))
                {
                    if (Math.Round(user, 2) == answer)
                    {
                        Console.WriteLine(" Угадал! ");
                        yep = true;
                    }
                    else
                    {
                        Console.WriteLine(" Неверно ");
                        attempt--;
                    }
                }
                else
                {
                    Console.WriteLine(" Ошибка ввода ");
                    attempt--;
                }
            }

            if (!yep)
            {
                Console.WriteLine(" Проиграл. Правильный ответ: " + answer);
            }
        }

        static int[] make(int n)
        {
            int[] arr = new int[n];
            Random rand = new Random();
            for (int i = 0; i < n; i++)
            {
                arr[i] = rand.Next(-99, 100);
            }
            
            return arr;
        }

        static int[] copy(int[] source)
        {
            int[] dest = new int[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                dest[i] = source[i];
            }
            return dest;
        }

        public static void printArray(int[] arr)
        {
            if (arr.Length <= 10)
            {
                foreach (int item in arr)
                {
                    Console.Write(item + " ");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Не выводим");
            }
        }

        static void gnome(int[] arr)
        {
            int i = 1;
            while (i < arr.Length)
            {
                if (i == 0 || arr[i] >= arr[i - 1])
                {
                    i++;
                }
                else
                {
                    int temp = arr[i];
                    arr[i] = arr[i - 1];
                    arr[i - 1] = temp;
                    i--;
                }
            }
        }

        static void select(int[] arr)
        {
            int i = 0;
            while (i < arr.Length - 1)
            {
                int min = i;
                int j = i + 1;
                while (j < arr.Length)
                {
                    if (arr[j] < arr[min])
                    {
                        min = j;
                    }
                    j++;
                }

                int temp = arr[min];
                arr[min] = arr[i];
                arr[i] = temp;

                i++;
            }
        }

        static int MeasureGnomeSort(int[] arr)
        {
            Stopwatch watch = Stopwatch.StartNew();
            gnome(arr);
            watch.Stop();
            return (int)watch.Elapsed.Microseconds;
        }

        static int MeasureSelectSort(int[] arr)
        {
            Stopwatch watch = Stopwatch.StartNew();
            select(arr);
            watch.Stop();
           
            return (int)watch.Elapsed.Microseconds;
        }

        static void SortResults(string sortName, int[] sortedArr, int timeSpent)
        {
            Console.WriteLine($" Массив после {sortName}: ");
            printArray(sortedArr);
            Console.WriteLine($" Время {sortName}: {timeSpent} мкс");
        }

        static bool exit()
        {
            while (true)
            {
                Console.Write(" Вы действительно хотите выйти? (д/н): ");
                string ex = Console.ReadLine();
                if (ex == "д") 
                    return true;
                if (ex == "н")
                    return false;
                Console.WriteLine(" Введите д или н ");
            }
        }

        static void game()
        {
            double a = read(" Введи a: ");
            double b = 0;
            bool ob = false;

            while (!ob)
            {
                b = read(" Введи b: ");
                if (a == b)
                {
                    Console.WriteLine(" Ошибка ");
                }
                else if (b < 0)
                {
                    Console.WriteLine(" Ошибка под корнем ");
                }
                else if (b + 2 <= 0 || Math.Log(b + 2) == 0)
                {
                    Console.WriteLine(" Ошибка в знаменателе логарифма ");
                }
                else
                {
                    ob = true;
                }
            }

            double res = calc(a, b);
            double answer = Math.Round(res, 2);
            guess(answer);
        }

        static void author()
        {
            Console.WriteLine(" Павликов Егор Алексеевич ");
            Console.WriteLine(" 6106-090301D ");
        }

        static void output()
        {
            int n = length();
            int[] arr = make(n);

            int[] arr1 = copy(arr);
            int[] arr2 = copy(arr);

            Console.WriteLine(" Исходный массив: ");
            printArray(arr);

            int time1 = MeasureGnomeSort(arr1);
            SortResults("гномьей сортировки", arr1, time1);

            int time2 = MeasureSelectSort(arr2);
            SortResults("сортировки выбором", arr2, time2);
        }
    }
}
