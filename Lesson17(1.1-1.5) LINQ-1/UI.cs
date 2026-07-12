using static TASK_1.LINQoperations1;
using static TASK_2.LINQoperations2;
using static TASK_3_4_5.LINQoperations3;

using static System.Console;
using TASK_2;
using TASK_3_4_5;

namespace Lesson17_1._1_1._5__LINQ_1;

internal class UI
{
    Random rnd = new Random();
    private Dictionary<char, Action> menu;

    public UI()
    {
        menu = new Dictionary<char, Action>
        {
            { '1', Task1 },
            { '2', Task2 },
            { '3', Task3 },
            { '4', Task4 },
            { '5', Task5 }
        };
    }

    public void StartUI()
    {
        while (true)
        {
            Clear();
            WriteLine("SELECT TASK 1-5 OR 0 TO EXIT:");
            WriteLine("1 - LINQ for 2 arrays");
            WriteLine("2 - LINQ for arrays objects");
            WriteLine("3 - LINQ Aggregate");
            WriteLine("4 - LINQ Take");
            WriteLine("5 - LINQ Group");
            Write(">>> ");

            if (!char.TryParse(ReadLine(), out char choice))
            {
                WriteLine("Invalid input!");
                WriteLine("\nPress any key...");
                ReadKey();
                continue;
            }

            if (choice == '0') { break; }

            if (menu.ContainsKey(choice))
            {
                Clear();
                try
                {
                    menu[choice].Invoke();
                }
                catch (Exception ex)
                {
                    WriteLine($"Error: {ex.Message}");
                }
                WriteLine("\nPress any key...");
                ReadKey();
            }
            else
            {
                WriteLine("Invalid choice!");
                ReadKey();
            }
        }
    }

    private void Task1()
    {
        WriteLine("TASK 1: LINQ for 2 arrays");

        int[] arr1 = GetRandArr(10, 10, rnd);
        int[] arr2 = GetRandArr(10, 10, rnd);

        WriteLine($"Current arr1: {string.Join(" ", arr1)}");
        WriteLine($"Current arr2: {string.Join(" ", arr2)}");

        WriteLine($"All elements from arr1 and diseble in arr2: {string.Join(" ", GetUniElements(arr1, arr2))}");
        WriteLine($"All joint elements: {string.Join(" ", GetJointElements(arr1, arr2))}");
        WriteLine($"Concat arrays only unique elements: {string.Join(" ", GetConcatArrsUni(arr1, arr2))}");
        WriteLine($"Only unique elements from arr1: {string.Join(" ", GetUniInArr(arr1))}");
    }

    private void Task2()
    {
        WriteLine("TASK 2: LINQ for 2 arrays objects");

        Car[] cars1 = CreateCarArr(3);
        Car[] cars2 = CreateCarArr(3);

        WriteLine($"Difference: {string.Join("\n", DifferenceArrs(cars1, cars2))}");
        WriteLine($"Cross: {string.Join("\n", CrossArrs(cars1, cars2))}");
        WriteLine($"Cross: {string.Join("\n", ConcatArrs(cars1, cars2))}");
    }

    private void Task3()
    {
        WriteLine("TASK 3: LINQ Aggregate");

        int[] arr = GetRandArr(10, 10, rnd);
        WriteLine($"Current arr: {string.Join(" ", arr)}");

        WriteLine($"Mul all elemenst in arr: {arr.MulAllElArr()}");
        WriteLine($"Count elemenst in arr: {arr.CountElArr()}");
        WriteLine($"Count elements mul 9: {arr.Mul9ElArr()}");
        WriteLine($"Count elements mul 7 and big 945: {arr.Mul7AndBig945ElArr()}");
        WriteLine($"Sum elements: {arr.SumElArr()}");
        WriteLine($"Sum even elements: {arr.SumEvenElArr()}");
        WriteLine($"Min element: {arr.MinElArr()}");
        WriteLine($"Max element: {arr.MaxElArr()}");
        WriteLine($"Average: {arr.AverageElArr():0.00}");
    }

    private void Task4()
    {
        WriteLine("TASK 4: LINQ Take");

        int[] arr = GetRandArr(10, 1000, rnd);
        WriteLine($"Current arr: {string.Join(" ", arr)}");

        WriteLine($"Three first min elements: {string.Join(", ", arr.ThreeFirstMinElArr())}");
        WriteLine($"Three first max elements: {string.Join(", ", arr.ThreeFirstMaxElArr())}");
    }

    private void Task5()
    {
        WriteLine("TASK 5: LINQ Group");

        int[] arr = GetRandArr(10, 10, rnd);
        WriteLine($"Current arr: {string.Join(" ", arr)}");

        WriteLine($"Statistic all:\n{string.Join("\n", arr.StatisticEveryElArr().Select(x => $"Element: {x.Key} - {x.Value}(s)"))}");
        WriteLine($"Statistic even:\n{string.Join("\n", arr.StatisticEvenElArr().Select(x => $"Element: {x.Key} - {x.Value}(s)"))}");
        WriteLine($"Statistic odd and even: {arr.StatisticCountOddEvenElArr()}");
    }
}