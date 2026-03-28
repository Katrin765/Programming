using System;
using System.Collections.Generic;
using System.Text;

namespace Programming.Model
{
    /// <summary>
    /// Представляет дисциплину с названием, семестром и оценкой
    /// Проверка значений
    /// </summary>
    public class Discipline
    {
        private string _name;
        private int _semestre;
        private int _grade;
        /// <summary>
        /// Название
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException("Название не должно быть пустым!");
                _name = value;
            }
        }
        /// <summary>
        /// Семестр
        /// </summary>
        public int Semestre
        {
            get { return _semestre;}
            set
            {
                Validator.AssertValueInRange(value, 1, 8, nameof(Semestre));
                _semestre = value;
            }
        }
        /// <summary>
        /// Оценка
        /// </summary>
        public int Grade 
        { 
            get { return _grade;}
            set
            {
                Validator.AssertValueInRange(value, 2, 5, nameof(Grade));
                _grade = value;
            }
        }
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public Discipline() { }
        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public Discipline(string name, int semestre, int grade)
        {
            Name = name;
            Semestre = semestre;
            Grade = grade;
        }
    }
}
