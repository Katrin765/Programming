using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Предоставляет информацию о товаре:
    /// id, название товара, информация о нём, стоимость.
    /// </summary>
    public class Item
    {
        /// <summary>
        /// Уникальный id товара.
        /// </summary>
        private readonly int _id;
        /// <summary>
        /// Уникальное имя товара.
        /// </summary>
        private string _name;
        /// <summary>
        /// Уникальная информация о товаре.
        /// </summary>
        private string _info;
        /// <summary>
        /// Уникальная стоимость товара.
        /// </summary>
        private double _cost;
        /// <summary>
        /// Возращает id товара.
        /// </summary>
        public int Id
        {  
            get { return _id; } 
        }
        /// <summary>
        /// Возращает и задаёт название товара.
        /// Должно быть непустым и длина не больше 200 символов.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 200, nameof(Name));
                _name = value;
            }
        }
        /// <summary>
        /// Возращает и задаёт информацию о товаре.
        /// Должно быть непустым и длина должна быть не больше 1000 символов.
        /// </summary>
        public string Info
        {
            get { return _info; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 1000, nameof(Info));
                _info = value;
            }
        }
        /// <summary>
        /// Возращает и задаёт стоимость товара.
        /// Должно быть не меньше 0 и не больше 100000.
        /// </summary>
        public double Cost
        {
            get { return _cost; }
            set
            {
                if (value < 0 || value > 100000)
                {
                    throw new ArgumentException("Стоимость должна быть в диапазоне от 0 до 100 000!");
                }
                _cost = value;
            }
        }
        /// <summary>
        /// Возвращает и задаёт категорию товара.
        /// </summary>
        public Category Category { get; set; }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Item"/>.
        /// </summary>
        /// <param name="name">Название товара.</param>
        /// <param name="info">Описание товара.</param>
        /// <param name="cost">Стоимость товара.</param>
        /// <param name="category">Категория товара.</param>
        public Item(string name, string info, double cost, Category category)
        {
            Name = name;
            Info = info;
            Cost = cost;
            Category = category;
            _id = IdGenerator.GetNextId();
        }
    }
}
