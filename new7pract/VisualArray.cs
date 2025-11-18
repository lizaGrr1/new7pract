using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace new7pract
{
    // Класс для работы с двумерными массивами
    static class VisualArray
    {
        // Метод расширения для преобразования двумерного массива в DataTable
        public static DataTable ToDataTable<T>(this T[,] matr)
        {
            var res = new DataTable();
            for (int i = 0; i < matr.GetLength(1); i++) // Создание колонок таблицы
            {
                res.Columns.Add("" + typeof(T));
            }
            for (int i = 0; i < matr.GetLength(0); i++) // Заполнение таблицы данными из массива
            {
                var row = res.NewRow(); // Создание новой строки
                for (int j = 0; j < matr.GetLength(1); j++)
                {
                    row[j] = matr[i, j]; // Заполнение ячеек строки
                }
                res.Rows.Add(row); // Добавление строки в таблицу
            }
            return res; // Возврат готовой таблицы
        }
    }
}
