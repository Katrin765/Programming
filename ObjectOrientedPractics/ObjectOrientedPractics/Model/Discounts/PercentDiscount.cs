using ObjectOrientedPractics.Model.Enums;
using System;
using System.Collections.Generic;

namespace ObjectOrientedPractics.Model.Discounts
{
    /// <summary>
    /// Процентная скидка на определенную категорию.
    /// </summary>
    public class PercentDiscount : IDiscount
    {
        private double _totalSpent;
        private int _currentPercent;

        /// <summary>
        /// Возвращает категорию, на которую действует скидка.
        /// </summary>
        public Category Category { get; private set; }

        /// <summary>
        /// Возвращает информацию о скидке.
        /// </summary>
        public string Info
        {
            get { return $"Процентная «{Category}» - {_currentPercent}%"; }
        }

        public PercentDiscount(Category category)
        {
            Category = category;
            _currentPercent = 1; // Начальная скидка 1%
            _totalSpent = 0;
        }

        public double Calculate(List<Item> items)
        {
            if (items == null) return 0;

            double categoryAmount = 0;
            foreach (var item in items)
            {
                if (item.Category == Category)
                    categoryAmount += item.Cost;
            }

            return categoryAmount * (_currentPercent / 100.0);
        }

        public double Apply(List<Item> items)
        {
            // Процентная скидка не сгорает, просто возвращаем размер
            return Calculate(items);
        }

        public void Update(List<Item> items)
        {
            if (items == null) return;

            double categoryAmount = 0;
            foreach (var item in items)
            {
                if (item.Category == Category)
                    categoryAmount += item.Cost;
            }

            _totalSpent += categoryAmount;

            // Пересчитываем процент (1% + 1% за каждую 1000 руб, но не более 10%)
            int newPercent = 1 + (int)(_totalSpent / 1000);
            _currentPercent = Math.Min(10, newPercent);
        }
    }
}