using System;
using System.Collections.Generic;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Содержит методы для фильтрации и сортировки данных.
    /// </summary>
    public static class DataTools
    {
        // Фильтрация

        /// <summary>
        /// Фильтрует список товаров по заданному критерию.
        /// </summary>
        /// <param name="items">Исходный список.</param>
        /// <param name="predicate">Критерий фильтрации (делегат).</param>
        /// <returns>Новый отфильтрованный список.</returns>
        public static List<Item> Filter(List<Item> items, Func<Item, bool> predicate)
        {
            List<Item> result = new List<Item>();
            if (items == null) return result;

            foreach (var item in items)
            {
                if (predicate(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }

        // Критерии фильтрации (для передачи в делегат):

        /// <summary>
        /// Критерий: стоимость выше 5000.
        /// </summary>
        public static bool IsCostAbove5000(Item item)
        {
            return item.Cost > 5000;
        }

        /// <summary>
        /// Критерий: определенная категория.
        /// </summary>
        public static bool IsElectronics(Item item)
        {
            return item.Category == Category.Electronics; // Или любая другая категория
        }

        // Сортировка

        /// <summary>
        /// Сортирует список товаров по заданному принципу.
        /// </summary>
        /// <param name="items">Исходный список.</param>
        /// <param name="comparison">Делегат, определяющий порядок. 
        /// Возвращает true, если первый элемент должен идти ПОСЛЕ второго (то есть их надо поменять местами).</param>
        /// <returns>Новый отсортированный список.</returns>
        public static List<Item> Sort(List<Item> items, Func<Item, Item, bool> comparison)
        {
            // Создаем копию списка, чтобы не менять исходный
            List<Item> sorted = new List<Item>(items);
            if (sorted == null || sorted.Count == 0) return sorted;

            // Простая сортировка пузырьком (как в теории задания)
            for (int i = 0; i < sorted.Count; i++)
            {
                for (int j = 1; j < sorted.Count; j++)
                {
                    // Если comparison возвращает true, меняем элементы местами
                    if (comparison(sorted[j], sorted[j - 1]))
                    {
                        Item temp = sorted[j];
                        sorted[j] = sorted[j - 1];
                        sorted[j - 1] = temp;
                    }
                }
            }
            return sorted;
        }

        // Критерии сортировки:

        public static bool CompareByNameAsc(Item x1, Item x2)
        {
            // Возвращает true, если x1 должен стоять после x2 (по алфавиту)
            return string.Compare(x1.Name, x2.Name, StringComparison.OrdinalIgnoreCase) < 0;
        }

        public static bool CompareByCostAsc(Item x1, Item x2)
        {
            return x1.Cost < x2.Cost; // Сортировка по возрастанию
        }

        public static bool CompareByCostDesc(Item x1, Item x2)
        {
            return x1.Cost > x2.Cost; // Сортировка по убыванию
        }
    }
}