using System;
using System.Collections.Generic;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Model.Discounts
{
    /// <summary>
    /// Процентная скидка на определенную категорию.
    /// </summary>
    public class PercentDiscount : IDiscount, IComparable<PercentDiscount>
    {
        private double _totalSpent;
        private int _currentPercent;

        public Category Category { get; private set; }

        public string Info
        {
            get { return $"Процентная «{Category}» - {_currentPercent}%"; }
        }

        public PercentDiscount(Category category)
        {
            Category = category;
            _currentPercent = 1;
            _totalSpent = 0;
        }

        public double Calculate(List<Item> items)
        {
            if (items == null) return 0;
            double categoryAmount = 0;
            foreach (var item in items)
            {
                if (item.Category == Category) categoryAmount += item.Cost;
            }
            return categoryAmount * (_currentPercent / 100.0);
        }

        public double Apply(List<Item> items)
        {
            return Calculate(items);
        }

        public void Update(List<Item> items)
        {
            if (items == null) return;
            double categoryAmount = 0;
            foreach (var item in items)
            {
                if (item.Category == Category) categoryAmount += item.Cost;
            }
            _totalSpent += categoryAmount;
            int newPercent = 1 + (int)(_totalSpent / 1000);
            _currentPercent = Math.Min(10, newPercent);
        }

        /// <inheritdoc/>
        public int CompareTo(PercentDiscount other)
        {
            if (other == null) return 1;
            // Сравниваем по текущему проценту скидки
            return this._currentPercent.CompareTo(other._currentPercent);
        }
    }
}