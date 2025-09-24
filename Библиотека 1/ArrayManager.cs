using System;
using System.Data;
using Microsoft.Win32;
using System.IO;

namespace LibMas
{
    public static class ArrayManager
    {
        public static void Fill(int[] mas, int maxValue)
        {
            Random rnd = new Random();
            for (int i = 0; i < mas.Length; i++)
                mas[i] = rnd.Next(-maxValue, maxValue + 1);
        }


        public static void Clear(int[] mas)
        {
            for (int i = 0; i < mas.Length; i++)
                mas[i] = 0;
        }

        public static void SaveToFile(int[] mas)
        {
            SaveFileDialog save = new SaveFileDialog
            {
                DefaultExt = ".txt",
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Сохранение таблицы"
            };

            if (save.ShowDialog() == true)
            {
                using (StreamWriter file = new StreamWriter(save.FileName))
                {
                    file.WriteLine(mas.Length);
                    foreach (int val in mas)
                        file.WriteLine(val);
                }
            }
        }

        public static int[] LoadFromFile()
        {
            OpenFileDialog open = new OpenFileDialog
            {
                DefaultExt = ".txt",
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Открытие таблицы"
            };

            if (open.ShowDialog() == true)
            {
                using (StreamReader file = new StreamReader(open.FileName))
                {
                    int len = Convert.ToInt32(file.ReadLine());
                    int[] mas = new int[len];
                    for (int i = 0; i < len; i++)
                        mas[i] = Convert.ToInt32(file.ReadLine());
                    return mas;
                }
            }
            return null;
        }

        public static DataTable ToDataTable<T>(this T[] arr)
        {
            var res = new DataTable();

            for (int i = 0; i < arr.Length; i++)
                res.Columns.Add("col" + (i + 1), typeof(T));

            var row = res.NewRow();
            for (int i = 0; i < arr.Length; i++)
                row[i] = arr[i];

            res.Rows.Add(row);
            return res;

        }
    }
}
