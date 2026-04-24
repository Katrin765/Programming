using System;
using System.Collections.Generic;
using System.Text;

namespace Programming.Model.Geometry
{
    /// <summary>
    /// Представляет прямоугольник с длиной, шириной и цветом
    /// Реализует проверку на положительные размеры
    /// </summary>
    public class Rectangle
    {
        private double _length;
        private double _width;
        private string _color;
        private Point2D _center;
        private readonly int _id;
        private int _x;
        private int _y;
        private double _height;
        private static int _allRectanglesCount;

        public int X
        {
            get { return _x; }
            set { _x = value; }
        }
        public int Y
        {
            get { return _y; }
            set { _y = value; }
        }
        public double Height
        {
            get { return _height; }
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(Height));
                _height = value;
            }
        }

        public static int AllRectanglesCount => _allRectanglesCount;
        public int Id { get; set; }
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
            set { _center = value; }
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
        public Rectangle(double length, double width, string color, int centerX, int centerY, int x, int y, double height, int id)
        {
            Length = length;
            Width = width;
            Color = color;
            X = x;
            Y = y;
            Id = id;
            Height = height;
            _center = new Point2D(centerX, centerY);
        }
    }
}
