using System;
using ObjectOrientedPractics.Services;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит данные о товаре.
    /// </summary>
    public class Item : ICloneable, IEquatable<Item>, IComparable<Item>
    {
        private readonly int _id;
        private string _name;
        private string _info;
        private double _cost;

        public int Id { get { return _id; } }

        public string Name
        {
            get { return _name; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 200, nameof(Name));
                _name = value;
            }
        }

        public string Info
        {
            get { return _info; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 1000, nameof(Info));
                _info = value;
            }
        }

        public double Cost
        {
            get { return _cost; }
            set
            {
                if (value < 0 || value > 100000) throw new ArgumentException("Стоимость должна быть в диапазоне от 0 до 100 000!");
                _cost = value;
            }
        }

        public Category Category { get; set; }

        public Item(string name, string info, double cost, Category category)
        {
            Name = name;
            Info = info;
            Cost = cost;
            Category = category;
            _id = IdGenerator.GetNextId();
        }

        // Приватный конструктор для клонирования (чтобы сохранить старый Id)
        private Item(int id, string name, string info, double cost, Category category)
        {
            _id = id;
            Name = name;
            Info = info;
            Cost = cost;
            Category = category;
        }

        /// <inheritdoc/>
        public object Clone()
        {
            return new Item(this._id, this.Name, this.Info, this.Cost, this.Category);
        }

        /// <inheritdoc/>
        public bool Equals(Item other)
        {
            if (other == null) return false;
            if (object.ReferenceEquals(this, other)) return true;

            // Товары равны, если у них совпадает уникальный Id
            return Id == other.Id;
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return Equals(obj as Item);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        /// <inheritdoc/>
        public int CompareTo(Item other)
        {
            if (other == null) return 1;
            // Сравниваем по стоимости
            return this.Cost.CompareTo(other.Cost);
        }
    }
}