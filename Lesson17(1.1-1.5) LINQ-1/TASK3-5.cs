using System.Diagnostics;
using System.Numerics;

namespace TASK_3_4_5;

internal static class LINQoperations3
{
    // TASK 3
    public static BigInteger MulAllElArr(this int[] arr) => arr.Aggregate(BigInteger.One, (acc, x) => acc * x);

    public static int CountElArr(this int[] arr) { return arr.Count(); }

    public static int Mul9ElArr(this int[] arr) { return arr.Count(x => x % 9 == 0); }

    public static int Mul7AndBig945ElArr(this int[] arr) { return arr.Count(x => x % 7 == 0 && x > 945); }

    public static int SumElArr(this int[] arr) { return arr.Sum(); }

    public static int SumEvenElArr(this int[] arr) { return arr.Count(x => x % 2 == 0); }

    public static int MinElArr(this int[] arr) { return arr.Min(); }

    public static int MaxElArr(this int[] arr) { return arr.Max(); }

    public static double AverageElArr(this int[] arr) { return arr.Average(); }

    // TASK 4

    public static int[] ThreeFirstMaxElArr(this int[] arr) { return arr.OrderByDescending(x => x).Take(3).ToArray(); }

    public static int[] ThreeFirstMinElArr(this int[] arr) { return arr.OrderBy(x => x).Take(3).ToArray(); }

    // TASK 5

    public static Dictionary<int, int> StatisticEveryElArr(this int[] arr) 
    {
        return arr.GroupBy(g => g).ToDictionary(g => g.Key, g => g.Count());
    }

    public static Dictionary<int, int> StatisticEvenElArr(this int[] arr)
    {
        return arr.Where(x => x % 2 == 0).GroupBy(g => g).ToDictionary(g => g.Key, g => g.Count());
    }

    public static string StatisticCountOddEvenElArr(this int[] arr)
    {
        return $"Even: {arr.Count(x => x % 2 == 0)}, Odd: {arr.Count(x => x % 2 != 0)}";
    }

    
}