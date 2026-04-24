using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming.Model.Geometry
{
    public static class CollisionManager
    {
        public static bool IsCollision(Rectangle rectangle1, Rectangle rectangle2)
        {
            // Пересечение по оси X
            bool xOverlap = rectangle1.X < rectangle2.X + rectangle2.Width && rectangle1.X + rectangle1.Width > rectangle2.X;
            // Пересечение по оси Y
            bool yOverlap = rectangle1.Y < rectangle2.Y + rectangle2.Height && rectangle1.Y + rectangle1.Height > rectangle2.Y;
            // Пересекаются, если есть перекрытие по обеим осям
            return xOverlap && yOverlap;
        }
        public static bool IsCollision(Ring ring1, Ring ring2)
        {
            double dx = ring1.Center.X - ring2.Center.X;
            double dy = ring1.Center.Y - ring2.Center.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);
            return distance < (ring1.OuterRadius + ring2.OuterRadius);
        }
    }
}
