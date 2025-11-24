using System;
namespace AP11
{
    class Program
    {
        static void Main(String[] args)
        {
            Console.Write("Введите число: ");
            int userNum = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Факториал равен: " + task1(userNum));
            Console.Write("Введите, сколько Фибоначчи вы хотите: ");
            userNum = Convert.ToInt32(Console.ReadLine());
            task2(userNum);
            Console.WriteLine("Ряд Фибоначчи: " + string.Join(", ", task2review(userNum)));
            Console.Write("Введите числа через пробел: ");
            string input = Console.ReadLine();
            int[] arr = Array.ConvertAll(input.Split(' '), int.Parse);
            int max = task3(arr, 0);
            Console.WriteLine("Максимальное число: " + max);
            Console.ReadKey();

            static int task1(int sink)
            {
                if (sink < 2)
                {
                    return sink;
                }
                return sink * task1(sink - 1);
            }

            static int task2(int sink)
            {
                if (sink <= 1)
                {
                    return sink;
                }
                return task2(sink - 1) + task2(sink - 2);
            }

            static int[] task2review(int count)
            {
                if (count <= 0) return new int[0];
                if (count == 1) return new int[] { 0 };

                int[] series = new int[count];
                for (int i = 0; i < count; i++)
                {
                    series[i] = task2(i);
                }
                return series;
            }
        }

        static int task3(int[] arr, int index)
        {
            if (index == arr.Length - 1)
                return arr[index];

            int maxRest = task3(arr, index + 1);

            if (arr[index] > maxRest)
                return arr[index];
            else
                return maxRest;
        }
    }
}
