using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Services;
using System;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит данные о покупателе.
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Уникальный идентификатор.
        /// </summary>
        private readonly int _id;
        /// <summary>
        /// Уникальное полное имя.
        /// </summary>
        private string _fullname;
        /// <summary>
        /// Уникальный адрес покупателя.
        /// </summary>
        private Address _address;
        private Cart _cart;
        private List<Order> _orders;

        public List<IDiscount> Discounts { get; set; }

        /// <summary>
        /// Возвращает и задаёт значение, является ли покупатель приоритетным.
        /// </summary>
        public bool IsPriority { get; set; }

        public Cart Cart
        {
            get { return _cart; }
            set { _cart = value; }
        }

        public List<Order> Orders
        {
            get { return _orders; }
            set { _orders = value; }
        }
        /// <summary>
        /// Возвращает уникальный идентификатор покупателя.
        /// </summary>
        public int Id
        {
            get { return _id; }
        }

        /// <summary>
        /// Возвращает и задаёт полное имя покупателя.
        /// Должно быть меньше 500.
        /// </summary>
        public string Fullname
        {
            get { return _fullname; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 500, nameof(Fullname));
                _fullname = value;
            }
        }

        /// <summary>
        /// Возвращает и задаёт адрес покупателя.
        /// </summary>
        public Address Address
        {
            get { return _address; }
            set { _address = value; }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Customer"/>.
        /// </summary>
        /// <param name="fullname">Полное имя покупателя. Должно быть меньше 500.</param>
        /// <param name="address">Адрес покупателя.</param>
        public Customer(string fullname, Address address)
        {
            Fullname = fullname;
            Address = address;
            Cart = new Cart();
            Orders = new List<Order>();
            Discounts = new List<IDiscount>();
            Discounts.Add(new PointsDiscount());
            _id = IdGenerator.GetNextCustomerId();
        }
    }
}