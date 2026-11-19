using System;
using System.Collections.Generic;

namespace ObjectOrientedPractics.Model.Discounts
{
    /// <summary>
    /// Скидка накопительных баллов.
    /// </summary>
    public class PointsDiscount : IDiscount
    {
        /// <summary>
        /// Возвращает количество накопленных баллов.
        /// </summary>
        public int Points { get; private set; }

        /// <summary>
        /// Возвращает информацию о скидке.
        /// </summary>
        public string Info
        {
            get { return $"Накопительная – {Points} баллов"; }
        }

        /// <summary>
        /// Рассчитывает возможный размер скидки.
        /// </summary>
        public double Calculate(List<Item> items)
        {
            if (items == null || items.Count == 0) return 0;

            double totalAmount = 0;
            foreach (var item in items) totalAmount += item.Cost;

            double maxDiscount = totalAmount * 0.3; // 30%

            // Скидка не может быть больше 30% и не может быть больше, чем есть баллов
            return Math.Min(Points, maxDiscount);
        }

        /// <summary>
        /// Применяет скидку (списывает баллы).
        /// </summary>
        public double Apply(List<Item> items)
        {
            double discount = Calculate(items);

            // Списание баллов (округляем вниз, так как баллы целые)
            Points -= (int)Math.Floor(discount);
            return discount;
        }

        /// <summary>
        /// Начисляет баллы за покупку.
        /// </summary>
        public void Update(List<Item> items)
        {
            if (items == null || items.Count == 0) return;

            double totalAmount = 0;
            foreach (var item in items) totalAmount += item.Cost;

            // Начисляем 10% и округляем в большую сторону
            int newPoints = (int)Math.Ceiling(totalAmount * 0.1);
            Points += newPoints;
        }
    }
}