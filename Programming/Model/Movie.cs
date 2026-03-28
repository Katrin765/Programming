using System;
using System.Collections.Generic;
using System.Text;

namespace Programming.Model
{
    /// <summary>
    /// Представляет фильм с названием, длительностью, годом выпуска, жанром, рейтингом
    /// Реализует проверку
    /// </summary>
    public class Movie
    {
        private string _title;
        private int _duration;
        private int _year;
        private string _genre;
        private double _rating;

        /// <summary>
        /// Название фильма.
        /// </summary>
        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        /// <summary>
        /// Продолжительность фильма в минутах
        /// </summary>
        public int Duration
        {
            get { return _duration; }
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(Duration));
                _duration = value;
            }
        }

        /// <summary>
        /// Год выпуска
        /// </summary>
        public int Year
        {
            get { return _year; }
            set
            {
                int currentYear = DateTime.Now.Year;
                Validator.AssertValueInRange(value, 1900, currentYear, nameof(Year));
                _year = value;
            }
        }

        /// <summary>
        /// Жанр фильма
        /// </summary>
        public string Genre
        {
            get { return _genre; }
            set { _genre = value; }
        }

        /// <summary>
        /// Рейтинг фильма от 0 до 10
        /// </summary>
        public double Rating
        {
            get { return _rating; }
            set
            {
                Validator.AssertValueInRange(value, 0, 10, nameof(Rating));
                _rating = value;
            }
        }

        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public Movie() { }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public Movie(string title, int duration, int year, string genre, double rating)
        {
            Title = title;
            Duration = duration;
            Year = year;
            Genre = genre;
            Rating = rating;
        }
    }
}
