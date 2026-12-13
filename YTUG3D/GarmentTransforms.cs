using System;
using System.Linq;

namespace YTYG
{
    internal static class GarmentTransforms
    {
        public static void Scale(this Garment garment, double k)
        {
            if (garment.Points.Count == 0) return;
            double x = (garment.Points.Min(p => p.Position.X) + garment.Points.Max(p => p.Position.X)) / 2;
            double y = (garment.Points.Min(p => p.Position.Y) + garment.Points.Max(p => p.Position.Y)) / 2;
            foreach (var p in garment.Points)
            {
                p.Position.X = x + (p.Position.X - x) * k;
                p.Position.Y = y + (p.Position.Y - y) * k;
            }
        }

        public static void Rotate(this Garment garment, double angle, double x, double y)
        {
            double a = angle * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            foreach (var p in garment.Points)
            {
                double dx = p.Position.X - x, dy = p.Position.Y - y;
                p.Position.X = x + dx * c - dy * s;
                p.Position.Y = y + dx * s + dy * c;
            }
        }

        public static void MirrorLeftToRight(this Garment garment)
        {
            if (garment.Points.Count == 0) return;
            double x = (garment.Points.Min(p => p.Position.X) + garment.Points.Max(p => p.Position.X)) / 2;
            foreach (var p in garment.Points) p.Position.X = 2 * x - p.Position.X;
        }
    }
}
