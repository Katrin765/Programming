using System;
using System.Collections.Generic;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит данные о корзине покупателя.
    /// </summary>
    public class Cart : ICloneable
    {
        public List<Item> Items { get; set; }

        public double Amount
        {
            get
            {
                if (Items == null || Items.Count == 0) return 0.0;
                double total = 0.0;
                foreach (var item in Items) total += item.Cost;
                return total;
            }
        }

        public Cart()
        {
            Items = new List<Item>();
        }

        /// <inheritdoc/>
        public object Clone()
        {
            Cart copy = new Cart();
            // Создаем НОВЫЙ список, но помещаем в него ССЫЛКИ на те же самые товары
            copy.Items = new List<Item>(this.Items);
            return copy;
        }
    }
}