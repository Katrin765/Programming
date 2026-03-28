using System;
using System.Collections.Generic;
using System.Text;

namespace Programming.Model
{
    /// <summary>
    /// Представляет контакт с именем, фамилией, почтой и номеров
    /// Реализует проверку
    /// </summary>
    public class Contact
    {
        private string _name;
        private string _surname;
        private string _email;
        private string _phoneNumber;
        /// <summary>
        /// Имя
        /// </summary>
        private void AssertStringContainsOnlyLetters(string value, string propertyName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{propertyName} не может быть пустым!");
            foreach (char c in value)
            {
                if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')))
                {
                    throw new ArgumentException($"{propertyName} должно содержать только буквы английского алфавита!");
                }
            }
        }
        public string Name
        {
            get { return _name; }
            set
            {
                AssertStringContainsOnlyLetters(value, nameof(Name));
                _name = value;
            }
        }
        public string Surname
        {
            get { return _surname; }
            set
            {
                AssertStringContainsOnlyLetters(value, nameof(Surname));
                _surname = value;
            }
        }
        /// <summary>
        /// Телефон
        /// </summary>
        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                _phoneNumber = value;
            }
        }
        /// <summary>
        /// Почта
        /// </summary>
        public string Email 
        { 
            get { return _email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                    throw new ArgumentNullException("Email не должен быть пустым и содержать '@'!");
                _email = value;
            }
        }
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public Contact() { }
        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public Contact(string name, string surname, string phoneNumber, string email)
        {
            Name = name;
            Surname = surname;
            PhoneNumber = phoneNumber;
            Email = email;
        }
    }
}
