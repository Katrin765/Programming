using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming.Model.Geometry
{
    public static class RectangleFactory
    {
        private static Random _random = new Random();
        private static int _nextId = 1;
        public static Rectangle Randomize()
        {
            return new Rectangle
            {
                Id = _nextId++,
                X = _random.Next(1, 300),
                Y = _random.Next(1, 300),
                Width = _random.Next(1, 100),
                Height = _random.Next(30, 150),

                Length = _random.Next(1,100)
            };
        }
    }
}
