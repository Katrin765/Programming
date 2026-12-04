using System;
using System.Collections.Generic;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model.Orders
{
    /// <summary>
    /// Хранит данные о заказе.
    /// </summary>
    public class Order : IEquatable<Order>
    {
        private readonly int _id;
        private readonly DateTime _date;
        private Address _address;
        private List<Item> _items;

        public int Id { get { return _id; } }
        public DateTime Date { get { return _date; } }

        public Address Address
        {
            get { return _address; }
            set { _address = value; }
        }

        public List<Item> Items
        {
            get { return _items; }
            set { _items = value; }
        }

        public OrderStatus Status { get; set; }
        public double DiscountAmount { get; set; }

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

        public double Total
        {
            get { return Amount - DiscountAmount; }
        }

        public Order()
        {
            _id = IdGenerator.GetNextOrderId();
            _date = DateTime.Now;
            _address = new Address();
            _items = new List<Item>();
            Status = OrderStatus.New;
        }

        /// <inheritdoc/>
        public bool Equals(Order other)
        {
            if (other == null) return false;
            if (object.ReferenceEquals(this, other)) return true;

            // Заказы равны, если совпадает их уникальный Id
            return Id == other.Id;
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return Equals(obj as Order);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}