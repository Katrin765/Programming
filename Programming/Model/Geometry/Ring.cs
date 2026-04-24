using System;
using System.Collections.Generic;
using System.Text;

namespace Programming.Model.Geometry
{
    public class Ring
    {
        private Point2D _center;
        private double _innerRadius;
        private double _outerRadius;

        public Point2D Center
        {
            get { return _center; }
            set { _center = value; }
        }
        public double InnerRadius
        {
            get { return _innerRadius; }
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(InnerRadius));
                if (value > _outerRadius)
                    throw new ArgumentException("Внутренний радиус не может быть больше внешнего!");
                _innerRadius = value;
            }
        }
        public double OuterRadius
        {
            get { return _outerRadius; }
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(OuterRadius));
                if (value < _innerRadius)
                    throw new ArgumentException("Внешний радиус не может быть меньше внетреннего!");
                _outerRadius = value;
            }
        }
        public double Area
        {
            get { return Math.PI * (OuterRadius * OuterRadius - InnerRadius * InnerRadius); }
        }
        public Ring(Point2D center, double innerRadius, double outerRadius)
        {
            Center = center;
            _innerRadius = innerRadius;
            _outerRadius = outerRadius;
            InnerRadius = innerRadius;
            OuterRadius = outerRadius;
        }
    }
}
