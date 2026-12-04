using System;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит адрес доставки.
    /// </summary>
    public class Address : ICloneable, IEquatable<Address>
    {
        private int _index;
        private string _country;
        private string _city;
        private string _street;
        private string _building;
        private string _apartment;

        public int Index
        {
            get { return _index; }
            set { _index = value; } // Упрощено для примера, валидация должна быть
        }

        public string Country
        {
            get { return _country; }
            set { _country = value; }
        }

        public string City
        {
            get { return _city; }
            set { _city = value; }
        }

        public string Street
        {
            get { return _street; }
            set { _street = value; }
        }

        public string Building
        {
            get { return _building; }
            set { _building = value; }
        }

        public string Apartment
        {
            get { return _apartment; }
            set { _apartment = value; }
        }

        public Address()
        {
            Index = 100000;
            Country = string.Empty;
            City = string.Empty;
            Street = string.Empty;
            Building = string.Empty;
            Apartment = string.Empty;
        }

        public Address(int index, string country, string city, string street, string building, string apartment)
        {
            Index = index;
            Country = country;
            City = city;
            Street = street;
            Building = building;
            Apartment = apartment;
        }

        /// <inheritdoc/>
        public object Clone()
        {
            // Создаем новый объект Адреса с теми же значениями полей
            return new Address(this.Index, this.Country, this.City, this.Street, this.Building, this.Apartment);
        }

        /// <inheritdoc/>
        public bool Equals(Address other)
        {
            if (other == null) return false;
            if (object.ReferenceEquals(this, other)) return true;

            return Index == other.Index &&
                   Country == other.Country &&
                   City == other.City &&
                   Street == other.Street &&
                   Building == other.Building &&
                   Apartment == other.Apartment;
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return Equals(obj as Address);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return HashCode.Combine(Index, Country, City, Street, Building, Apartment);
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"{Index}, {Country}, {City}, {Street}, {Building}, {Apartment}";
        }
    }
}