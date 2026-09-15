using System;
using Lab4.PartialOrder;
using Lab4.TopologicalSort;

namespace Lab4
{
    // класс Program - содержит метод Main()
    // для демонстрации работы лабораторной работы
    public class Program
    {
        // метод Main - создаёт частично упорядоченное множество,
        // инициализирует список списков и выполняет
        // топологическую сортировку
        // параметры:
        // args (string[]) - аргументы командной строки
        // возвращаемое значение отсутствует
        public static void Main(string[] args)
        {
            // pairs - массив пар, задающих частичный порядок
            Pair[] pairs =
            {
                new Pair(1, 3),
                new Pair(1, 2),
                new Pair(2, 4),
                new Pair(3, 4),
                new Pair(4, 5), 
                new Pair(4,1)
            };

            // Выводим исходные пары отношения порядка
            Console.WriteLine("Исходные пары отношения порядка:");

            // i - индекс текущей пары
            for (int i = 0; i < pairs.Length; i++)
            {
                Console.WriteLine(
                    "  " + (i + 1) + ") " +
                    pairs[i].First + " < " + pairs[i].Second);
            }

            Console.WriteLine();

            // set - объект частично упорядоченного множества
            PartialOrderSet set = new PartialOrderSet(pairs);

            // sorter - объект списка списков
            // для хранения отношения и сортировки
            TopologicalSorter sorter = new TopologicalSorter();

            // initialized - результат инициализации списка списков
            bool initialized = sorter.Initialize(set);

            // Проверяем успешность инициализации
            if (!initialized)
            {
                Console.WriteLine(
                    "Невозможно выполнить инициализацию: " +
                    "обнаружена пара x < x.");

                return;
            }

            // sorted - результат топологической сортировки
            bool sorted = sorter.Sort();

            // Проверяем возможность построения линейного порядка
            if (!sorted)
            {
                Console.WriteLine(
                    "Невозможно упорядочить исходное множество.");

                return;
            }

            // result - массив элементов в линейном порядке
            int[] result = sorter.GetSorted();

            // Выводим результат топологической сортировки
            Console.WriteLine(
                "Элементы множества в линейном порядке:");

            // i - индекс текущего элемента результата
            for (int i = 0; i < result.Length; i++)
            {
                Console.Write(result[i]);

                // Разделитель между элементами
                if (i < result.Length - 1)
                {
                    Console.Write(" ");
                }
            }

            Console.WriteLine();
        }
    }
}