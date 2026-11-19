using System;
using System.Collections.Generic;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model.Orders
{
    /// <summary>
    /// Хранит данные о заказе.
    /// </summary>
    public class Order
    {
        private readonly int _id;
        private readonly DateTime _date;
        private Address _address;
        private List<Item> _items;
        /// <summary>
        /// Размер примененной скидки.
        /// </summary>
        public double DiscountAmount { get; set; }
        /// <summary>
        /// Конечная стоимость заказа (с учетом скидки).
        /// </summary>
        public double Total
        {
            get { return Amount - DiscountAmount; }
        }

        /// <summary>Возвращает Id заказа.</summary>
        public int Id { get { return _id; } }

        /// <summary>Возвращает дату создания.</summary>
        public DateTime Date { get { return _date; } }

        /// <summary>Возвращает и задаёт адрес доставки.</summary>
        public Address Address
        {
            get { return _address; }
            set { _address = value; }
        }

        /// <summary>Возвращает и задаёт список товаров.</summary>
        public List<Item> Items
        {
            get { return _items; }
            set { _items = value; }
        }

        /// <summary>Возвращает и задаёт статус заказа.</summary>
        public OrderStatus Status { get; set; }

        /// <summary>Возвращает общую стоимость заказа.</summary>
        public double Amount
        {
            get
            {
                if (_items == null || _items.Count == 0) return 0.0;
                double total = 0.0;
                foreach (var item in _items) total += item.Cost;
                return total;
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Order"/>.
        /// </summary>
        public Order()
        {
            _id = IdGenerator.GetNextOrderId();
            _date = DateTime.Now;
            _address = new Address();
            _items = new List<Item>();
            Status = OrderStatus.New;
        }
    }
}