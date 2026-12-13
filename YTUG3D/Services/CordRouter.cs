using System;
using System.Collections.Generic;
using System.Linq;

namespace YTYG
{
    /// <summary>Маршрут шнура: ломаная от розетки до утюга и её длина в метрах.</summary>
    public sealed class CordPath
    {
        public Outlet Outlet { get; }
        public List<Point3D> Points { get; }
        public double Length { get; }
        public CordPath(Outlet outlet, List<Point3D> points, double length)
        { Outlet = outlet; Points = points; Length = length; }
    }

    /// <summary>
    /// Гибкий шнур. Шнур не идёт по прямой сквозь мебель, а огибает её по кратчайшему пути.
    /// Алгоритм: граф видимости. Вершины графа: розетка, точка утюга и углы мебели,
    /// чуть отодвинутые наружу (шнур не прилипает к стенке шкафа). Ребро есть, если отрезок
    /// не проходит сквозь мебель и не выходит из комнаты. Кратчайший путь ищем алгоритмом Дейкстры.
    /// Длина считается в 3D: путь по полу плюс подъём от высоты розетки до высоты утюга.
    /// </summary>
    public sealed class CordRouter
    {
        /// <summary>Зазор между шнуром и мебелью, м.</summary>
        public const double Clearance = 0.03;

        private readonly Room room;
        private readonly List<Furniture> furniture;
        private readonly List<Point2D> corners;

        public CordRouter(Room room, IEnumerable<Furniture> furniture)
        {
            this.room = room;
            this.furniture = furniture.ToList();
            corners = this.furniture.SelectMany(f => Inflate(f.Polygon, Clearance))
                                    .Where(p => room.Contains(p) && !InsideFurniture(p))
                                    .ToList();
        }

        /// <summary>Кратчайший путь от розетки до точки, или null, если пути нет.</summary>
        public CordPath Route(Outlet outlet, Point3D target)
        {
            var start = new Point2D(outlet.Position.X, outlet.Position.Y);
            var end = new Point2D(target.X, target.Y);
            var nodes = new List<Point2D> { start, end };
            nodes.AddRange(corners);

            int n = nodes.Count;
            var dist = Enumerable.Repeat(double.PositiveInfinity, n).ToArray();
            var prev = Enumerable.Repeat(-1, n).ToArray();
            var done = new bool[n];
            dist[0] = 0;
            for (int step = 0; step < n; step++)
            {
                int u = -1;
                for (int i = 0; i < n; i++)
                    if (!done[i] && (u < 0 || dist[i] < dist[u])) u = i;
                if (u < 0 || double.IsInfinity(dist[u])) break;
                if (u == 1) break;
                done[u] = true;
                for (int v = 0; v < n; v++)
                {
                    if (done[v] || v == u) continue;
                    double d = dist[u] + nodes[u].DistanceTo(nodes[v]);
                    if (d < dist[v] && IsVisible(nodes[u], nodes[v])) { dist[v] = d; prev[v] = u; }
                }
            }
            if (double.IsInfinity(dist[1])) return null;

            var path2D = new List<Point2D>();
            for (int v = 1; v >= 0; v = prev[v]) path2D.Add(nodes[v]);
            path2D.Reverse();

            // Шнур лежит на высоте розетки и поднимается к утюгу в последней точке.
            var path = path2D.Select(p => new Point3D(p.X, p.Y, outlet.Position.Z)).ToList();
            path[path.Count - 1] = new Point3D(target.X, target.Y, target.Z);
            double length = dist[1] + Math.Abs(target.Z - outlet.Position.Z);
            return new CordPath(outlet, path, length);
        }

        /// <summary>Самый короткий маршрут от любой розетки шнура, или null.</summary>
        public CordPath BestRoute(Cord cord, Point3D target) =>
            cord.Outlets.Select(o => Route(o, target)).Where(r => r != null)
                .OrderBy(r => r.Length).FirstOrDefault();

        /// <summary>Хватает ли длины шнура, чтобы дотянуться до точки в обход мебели.</summary>
        public bool CanReach(Cord cord, Point3D target)
        {
            var r = BestRoute(cord, target);
            return r != null && r.Length <= cord.Length + 1e-8;
        }

        private bool IsVisible(Point2D a, Point2D b)
        {
            // Отрезок не должен заходить внутрь мебели: проверяем точки вдоль него.
            double len = a.DistanceTo(b);
            int samples = Math.Max(2, (int)(len / 0.05));
            for (int i = 1; i < samples; i++)
            {
                double t = (double)i / samples;
                var p = new Point2D(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
                if (InsideFurniture(p) || !room.Contains(p)) return false;
            }
            return true;
        }

        private bool InsideFurniture(Point2D p) => furniture.Any(f => StrictlyInside(f.Polygon, p));

        /// <summary>Внутри многоугольника, но не на его границе (по границе шнур может идти).</summary>
        private static bool StrictlyInside(List<Point2D> poly, Point2D p)
        {
            for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
                if (Room.DistanceToSegment(p, poly[i], poly[j]) < 1e-6) return false;
            return new Room(poly).Contains(p);
        }

        /// <summary>Сдвигает каждый угол многоугольника наружу на заданное расстояние.</summary>
        private static IEnumerable<Point2D> Inflate(List<Point2D> poly, double by)
        {
            double cx = poly.Average(p => p.X), cy = poly.Average(p => p.Y);
            int n = poly.Count;
            for (int i = 0; i < n; i++)
            {
                var prev = poly[(i + n - 1) % n]; var cur = poly[i]; var next = poly[(i + 1) % n];
                double ax = cur.X - prev.X, ay = cur.Y - prev.Y, bx = next.X - cur.X, by2 = next.Y - cur.Y;
                double la = Math.Sqrt(ax * ax + ay * ay), lb = Math.Sqrt(bx * bx + by2 * by2);
                if (la < 1e-12 || lb < 1e-12) continue;
                // Нормали к соседним сторонам, направленные от центра.
                double nax = ay / la, nay = -ax / la, nbx = by2 / lb, nby = -bx / lb;
                double dx = nax + nbx, dy = nay + nby, dl = Math.Sqrt(dx * dx + dy * dy);
                if (dl < 1e-12) { dx = cur.X - cx; dy = cur.Y - cy; dl = Math.Sqrt(dx * dx + dy * dy); }
                if (dx * (cur.X - cx) + dy * (cur.Y - cy) < 0) { dx = -dx; dy = -dy; }
                yield return new Point2D(cur.X + dx / dl * by * 1.5, cur.Y + dy / dl * by * 1.5);
            }
        }
    }
}
