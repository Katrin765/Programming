using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Представляет набор статических методов
    /// для проверки аргументов и вызова исключений
    /// при нарушении условий валидации.
    /// </summary>
    public static class ValueValidator
    {
        /// <summary>
        /// Проверяет наличие символов и их колличество.
        /// </summary>
        /// <param name="value">Проверяемая строка.</param>
        /// <param name="maxLength">Максимальная длина строки.</param>
        /// <param name="propertyName">Имя или свойство параметра, которое выводится в сообщении об ошибке.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void AssertStringOnLength(string value, int maxLength, string propertyName)
        {
            if (string.IsNullOrEmpty(value) || value.Length > maxLength)
            {
                throw new ArgumentNullException($"{propertyName} должно быть меньше {maxLength}!");
            }
        }

        /// <summary>
        /// Проверяет, что целое число находится в заданном диапазоне.
        /// </summary>
        /// <param name="value">Проверяемая строка.</param>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        /// <param name="propertyName">Имя или свойство параметра, которое выводиться в сообщении об ошибке.</param>
        /// <exception cref="ArgumentException"></exception>
        public static void AssertIntOnRange(int value, int min, int max, string propertyName)
        {
            if (value < min || value > max)
                throw new ArgumentException($"{propertyName} должен быть в диапазоне от {min} до {max}.");
        }
    }
}