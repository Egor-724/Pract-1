
using System.Data;

namespace bibl1
{
    public static class Class1
    {
        public static DataTable ToDataTable<T>(this T[] arr)
        {
            var res = new DataTable();
            for (int i = 0; i < arr.Length; i++)
            {
                res.Columns.Add("col" + (i + 1), typeof(T));
            }
            var row = res.NewRow();
            for (int i = 0; i < arr.Length; i++)
            {
                row[i] = arr[i];
            }
            res.Rows.Add(row);
            return res;
        }
        public static void InitMas(out int[] mas,int Count, int randMax)
        {
            mas = new int[Count];
            Random Rand = new Random();
            for (int i = 0; i < mas.Length; i++) mas[i] = Rand.Next(randMax);
        }
    }
}
