using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Предоставляет информацию о покупателе: 
    /// id, полное имя покупателя, адрес доставки.
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Уникальное id.
        /// </summary>
        private readonly int _id;
        /// <summary>
        /// Уникальное полное имя.
        /// </summary>
        private string _fullname;
        /// <summary>
        /// Уникальный адрес доставки.
        /// </summary>
        private string _address;
        /// <summary>
        /// Возращает id покупателя.
        /// </summary>
        public int Id
        {
            get { return _id; }
        }
        /// <summary>
        /// Возращает и задаёт полное имя покупателя.
        /// Должно быть непутым и не больше 200 символов.
        /// </summary>
        public string Fullname
        {
            get { return _fullname; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 200, nameof(Fullname));
                _fullname = value;
            }
        }
        /// <summary>
        /// Возращает и задаёт адрес доставки.
        /// Должно быть непустым и не больше 500 символов.
        /// </summary>
        public string Address
        {
            get { return _address; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 500, nameof(Address));
                _address = value;
            }
        }
        /// <summary>
        /// Созаёт экземпляр класса. <see cref="Customer"></see>
        /// </summary>
        /// <param name="fullname">Полное имя покупателя.</param>
        /// <param name="address">Адрес доставки.</param>
        public Customer(string fullname, string address)
        {
            Fullname = fullname;
            Address = address;
            _id = IdGenerator.GetNextCustomerId();
        }
    }
}
