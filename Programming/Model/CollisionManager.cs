using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming.Model
{
    public static class CollisionManager
    {
        public static bool IsCollision(Rectangle rectangle1, Rectangle rectangle2)
        {
            double dx = Math.Abs(rectangle1.Center.X - rectangle2.Center.X);
            double dy = Math.Abs(rectangle1.Center.Y - rectangle2.Center.Y);
            double widthHalfSum = (rectangle1.Width + rectangle2.Width) / 2;
            double hightHalfSum = (rectangle1.Length + rectangle2.Length) / 2;
            return dx < widthHalfSum && dy < hightHalfSum;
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
