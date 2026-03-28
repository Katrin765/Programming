using System;
using System.Collections.Generic;
using System.Text;

namespace Programming.Model
{
    /// <summary>
    /// Представляет время с часами, минутами и секундами
    /// Реализует проверку
    /// </summary>
    public class Time
    {
        private int _hours;
        private int _minutes;
        private int _seconds;
        /// <summary>
        /// Часы
        /// </summary>
        public int Hours
        {
            get { return _hours; }
            set
            {
                Validator.AssertValueInRange(value,0, 23, nameof(Hours));
                _hours = value;
            }
        }
        /// <summary>
        /// Минуты
        /// </summary>
        public int Minutes
        {
            get { return _minutes; }
            set
            {
                Validator.AssertValueInRange(value, 0, 59, nameof(Minutes));
                _minutes = value;
            }
        }
        /// <summary>
        /// Секунды
        /// </summary>
        public int Seconds
        {
            get { return _seconds; }
            set
            {
                Validator.AssertValueInRange(value, 0, 59, nameof(Seconds));
                _seconds = value;
            }
        }
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public Time()
        {

        }
        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public Time(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }
    }
}
