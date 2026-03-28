using System;
using System.Collections.Generic;
using System.Text;

namespace Programming.Model
{
    /// <summary>
    /// Представляет песню с названием, исполнителем, временем длительности
    /// Реализует проверку
    /// </summary>
    public class Song
    {
        private string title;
        private string artist;
        private int seconds;
        /// <summary>
        /// Название
        /// </summary>
        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название не может быть пустым!");
                title = value;
            }
        }
        /// <summary>
        /// Исполнитель
        /// </summary>
            public string Artist
        {
            get { return artist; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException("Поле артист не может быть пустым!");
                artist = value;
            }
        }
        /// <summary>
        /// Время длительности
        /// </summary>
        public int Seconds
        {
            get { return seconds; }
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(Seconds));
                seconds = value;
            }
        }
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public Song() { }
        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public Song(string title, string artist, int seconds)
        {
            Title = title;
            Artist = artist;
            Seconds = seconds;
        }
    }
}
