using System;
using System.Collections.Generic;
using System.Text;

namespace Programming.Model
{
    /// <summary>
    /// Представляет прямоугольник с длиной, шириной и цветом
    /// Реализует проверку на положительные размеры
    /// </summary>
    public class Rectangle
    {
        public double _length;
        public double _width;
        public string _color;
        private int _id;
        private static int _allRectanglesCount;
        public static int AllRectanglesCount => _allRectanglesCount;
        public int Id => _id;
        /// <summary>
        /// Возращает длину прямоугольника
        /// </summary>
        public double Length
        {
            get { return _length; }
            set 
            {
                Validator.AssertOnPositiveValue(value, nameof(Length));
                _length = value;
            }
        }
        /// <summary>
        /// Возращает ширину прямоугольника
        /// </summary>
        public double Width
        {
            get { return _width; }
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(Width));
                _width = value;
            }
        }
        /// <summary>
        /// Возращает цвет прямоугольника
        /// </summary>
        public string Color
        {
            get { return _color; }
            set { _color = value; }
        }
        public Point2D Center
        {
            get { return new Point2D(Length / 2, Width / 2); }
        }
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public Rectangle()
        {
            _allRectanglesCount++;
            _id = _allRectanglesCount;
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public Rectangle(double length, double width, string color, string test)
        {
            Length = length;
            Width = width;
            Color = color;
            test;
        }
    }
}
