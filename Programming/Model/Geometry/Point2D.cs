using System;
using System.Collections.Generic;
using System.Text;

namespace Programming.Model.Geometry
{
    public class Point2D
    {
        private double _x;
        private double _y;

        public double X
        {
            get { return _x; }
            set
            {
                _x = value;
            }
        }
        public double Y
        {
            get { return _y; }
            set
            {
                _y = value;
            }
        }
        public Point2D(double x, double y)
        {
            X = x;
            Y = y;
        }
    }
}
