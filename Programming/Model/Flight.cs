using System;
using System.Collections.Generic;
using System.Text;

namespace Programming.Model
{
    /// <summary>
    /// Представляет рейс с пунктом назначения, пунктом вылета и временем полёта
    /// Проверка значений
    /// </summary>
    public class Flight
    {
        private string _departurePoint;
        private string _destination;
        private int _time;
        /// <summary>
        /// Пункт вылета
        /// </summary>
        public string DeparturePoint
        {
            get { return _departurePoint; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Пункт вылета не может быть пустым!");
                _departurePoint = value;
            }
        }
        /// <summary>
        /// Пункт назначения
        /// </summary>
        public string Destination
        {
            get { return _destination; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Пункт назначения не может быть пустым!");
                _destination = value;
            }
        }
        /// <summary>
        /// Время полёта
        /// </summary>
        public int Time
        {
            get { return _time; }
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(Time));
                _time = value;
            }
        }
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public Flight() { }
        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public Flight(string departurePoint, string destination, int time)
        {
            DeparturePoint = departurePoint;
            Destination = destination;
            Time = time;
        }
    }
}
