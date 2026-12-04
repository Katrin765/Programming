using System;
using System.Collections.Generic;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Model.Discounts
{
    /// <summary>
    /// Скидка накопительных баллов.
    /// </summary>
    public class PointsDiscount : IDiscount, IComparable<PointsDiscount>
    {
        public int Points { get; private set; }

        public string Info
        {
            get { return $"Накопительная – {Points} баллов"; }
        }

        public PointsDiscount()
        {
            Points = 0;
        }

        public double Calculate(List<Item> items)
        {
            if (items == null || items.Count == 0) return 0;
            double totalAmount = 0;
            foreach (var item in items) totalAmount += item.Cost;
            double maxDiscount = totalAmount * 0.3;
            return Math.Min(Points, maxDiscount);
        }

        public double Apply(List<Item> items)
        {
            double discount = Calculate(items);
            Points -= (int)Math.Floor(discount);
            return discount;
        }

        public void Update(List<Item> items)
        {
            if (items == null || items.Count == 0) return;
            double totalAmount = 0;
            foreach (var item in items) totalAmount += item.Cost;
            int newPoints = (int)Math.Ceiling(totalAmount * 0.1);
            Points += newPoints;
        }

        /// <inheritdoc/>
        public int CompareTo(PointsDiscount other)
        {
            if (other == null) return 1;
            // Сравниваем по количеству накопленных баллов
            return this.Points.CompareTo(other.Points);
        }
    }
}