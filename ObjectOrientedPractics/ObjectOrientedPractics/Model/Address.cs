using System;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит адрес доставки.
    /// </summary>
    public class Address
    {
        /// <summary>
        /// Уникальный почтовый индекс.
        /// </summary>
        private int _index;
        /// <summary>
        /// Уникальная страна.
        /// </summary>
        private string _country;
        /// <summary>
        /// Уникальный город.
        /// </summary>
        private string _city;
        /// <summary>
        /// Уникальная улица.
        /// </summary>
        private string _street;
        /// <summary>
        /// Уникальный дом.
        /// </summary>
        private string _building;
        /// <summary>
        /// Уникальный номер квартиры.
        /// </summary>
        private string _apartment;

        /// <summary>
        /// Возвращает и задаёт почтовый индекс.
        /// Должно быть целое шестизначное число.
        /// </summary>
        public int Index
        {
            get { return _index; }
            set
            {
                ValueValidator.AssertIntOnRange(value, 100000, 999999, nameof(Index));
                _index = value;
            }
        }

        /// <summary>
        /// Возвращает и задаёт страну.
        /// Должно быть не более 50 символов.
        /// </summary>
        public string Country
        {
            get { return _country; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, nameof(Country));
                _country = value;
            }
        }

        /// <summary>
        /// Возвращает и задаёт город.
        /// Должно быть не более 50 символов.
        /// </summary>
        public string City
        {
            get { return _city; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, nameof(City));
                _city = value;
            }
        }

        /// <summary>
        /// Возвращает и задаёт улицу.
        /// Должно быть не более 100 символов.
        /// </summary>
        public string Street
        {
            get { return _street; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 100, nameof(Street));
                _street = value;
            }
        }

        /// <summary>
        /// Возвращает и задаёт номер дома.
        /// Должно быть не более 10 символов.
        /// </summary>
        public string Building
        {
            get { return _building; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, nameof(Building));
                _building = value;
            }
        }

        /// <summary>
        /// Возвращает и задаёт номер квартиры.
        ///  Должно быть не более 10 символов.
        /// </summary>
        public string Apartment
        {
            get { return _apartment; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, nameof(Apartment));
                _apartment = value;
            }
        }

        /// <summary>
        /// Создаёт пустой экземпляр класса <see cref="Address"/>.
        /// Конструктор по умолчанию.
        /// </summary>
        public Address()
        {
            Index = 100000;
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Address"/>.
        /// </summary>
        /// <param name="index">Почтовый индекс. Должно быть целое шестизначное число.</param>
        /// <param name="country">Страна. Должно быть не более 50 символов.</param>
        /// <param name="city">Город. Должно быть не более 50 символов.</param>
        /// <param name="street">Улица. Должно быть не более 100 символов.</param>
        /// <param name="building">Дом. Должно быть не более 10 символов.</param>
        /// <param name="apartment">Номер квартиры. Должно быть не более 10 символов.</param>
        public Address(int index, string country, string city,
                       string street, string building, string apartment)
        {
            Index = index;
            Country = country;
            City = city;
            Street = street;
            Building = building;
            Apartment = apartment;
        }
    }
}
