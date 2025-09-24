using System;
namespace Lib_7
{
    public static class Calculator
    {/// Для отрицательных чисел вычисляет x^2.

        public static int[] ProcessArray(int[] array)
        {
            int[] result = new int[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] < 0)
                {
                    result[i] = array[i] * array[i];
                }
                else
                {
                    result[i] = array[i];
                }
            }

            return result;
        }
    }
}
