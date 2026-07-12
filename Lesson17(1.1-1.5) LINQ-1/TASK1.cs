using System.Data;
using System.Diagnostics.Contracts;

namespace TASK_1;

internal static class LINQoperations1
{
    public static int[] GetRandArr(int size, int max, Random rnd)
    {
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
        {
            arr[i] = rnd.Next(max);
        }
        return arr;
    }

    public static int[] GetUniElements(int[] arr1, int[] arr2)
    {
        return arr1.Where(x => !arr2.Contains(x)).ToArray();
    }

    public static int[] GetJointElements(int[] arr1, int[] arr2)
    {        
        return arr1.Where(x => arr2.Contains(x)).ToArray();
    }

    public static int[] GetConcatArrsUni(int[] arr1, int[] arr2)
    {        
        return arr1.Concat(arr2).Distinct().ToArray();
    }

    public static int[] GetUniInArr(int[] arr)
    {        
        return arr.Distinct().ToArray();
    }
}