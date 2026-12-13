using System;
using System.Collections.Generic;
using System.Linq;

namespace YTYG
{
    /// <summary>Минимум, который вводит пользователь. Всё в метрах.</summary>
    public sealed class AutoLayoutInput
    {
        /// <summary>Ширина комнаты (по X).</summary>
        public double RoomWidth { get; set; } = 6;
        /// <summary>Длина комнаты (по Y).</summary>
        public double RoomLength { get; set; } = 5;
        /// <summary>Точки одежды в любых координатах: программа сама положит её на доску.</summary>
        public List<GarmentPoint> GarmentShape { get; set; } = new List<GarmentPoint>();
        public List<Seam> Seams { get; set; } = new List<Seam>();
        /// <summary>Мебель необязательна.</summary>
        public List<Furniture> Furniture { get; set; } = new List<Furniture>();
    }

    /// <summary>Что подобрала программа.</summary>
    public sealed class AutoLayoutResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Room Room { get; set; }
        public Cord Cord { get; set; }
        public IroningBoard Board { get; set; }
        public Iron Iron { get; set; }
        public Garment Garment { get; set; }
        public List<Furniture> Furniture { get; set; }
        public SimulationResult Check { get; set; }
    }

    /// <summary>
    /// Автоматизация. Пользователь задаёт только размер комнаты, мебель (если есть) и форму одежды.
    /// Программа сама ставит розетки, выбирает размеры доски и шнура и перебирает положения
    /// доски, пока не найдёт такое, где всю одежду можно прогладить.
    /// </summary>
    public static class AutoLayout
    {
        // Типичные бытовые значения, м.
        public const double BoardHeight = 0.85;
        public const double OutletHeight = 0.3;
        public const double DefaultCordLength = 3.0;
        public const double DefaultIronReach = 1.2;
        private const double Step = 0.25;
        private const int MaxChecks = 80;

        public static AutoLayoutResult Run(AutoLayoutInput input)
        {
            if (input.RoomWidth <= 0 || input.RoomLength <= 0)
                return Fail("Размеры комнаты должны быть больше нуля.");
            if (input.GarmentShape.Count < 3)
                return Fail("Нарисуйте одежду: нужно минимум три точки.");

            double w = input.RoomWidth, l = input.RoomLength;
            var room = new Room(new[] { new Point2D(0, 0), new Point2D(w, 0), new Point2D(w, l), new Point2D(0, l) });

            // Розетки посередине каждой стены, чуть отступив от неё.
            var outlets = new List<Outlet>
            {
                new Outlet("Розетка 1", w / 2, 0.05, OutletHeight),
                new Outlet("Розетка 2", w - 0.05, l / 2, OutletHeight),
                new Outlet("Розетка 3", w / 2, l - 0.05, OutletHeight),
                new Outlet("Розетка 4", 0.05, l / 2, OutletHeight),
            }.Where(o => !input.Furniture.Any(f => f.Contains(o.Position))).ToList();
            if (outlets.Count == 0) return Fail("Все стены с розетками закрыты мебелью.");
            var cord = new Cord(DefaultCordLength, outlets);
            var iron = new Iron(DefaultIronReach);

            // Размер одежды и доски.
            double gx0 = input.GarmentShape.Min(p => p.Position.X), gx1 = input.GarmentShape.Max(p => p.Position.X);
            double gy0 = input.GarmentShape.Min(p => p.Position.Y), gy1 = input.GarmentShape.Max(p => p.Position.Y);
            double gw = gx1 - gx0, gl = gy1 - gy0, gcx = (gx0 + gx1) / 2, gcy = (gy0 + gy1) / 2;
            double longSide = Math.Max(gw, gl), shortSide = Math.Min(gw, gl);
            double boardLength = Math.Max(1.2, longSide + 0.1);
            double boardWidth = Math.Max(0.4, Math.Min(shortSide, 0.6));
            double angle = gw >= gl ? 0 : 90;   // доска вдоль длинной стороны одежды

            // Кандидаты: сетка по комнате, ближе к центру проверяем раньше.
            var candidates = new List<Point2D>();
            for (double x = Step; x < w; x += Step)
                for (double y = Step; y < l; y += Step)
                    candidates.Add(new Point2D(x, y));
            var center = new Point2D(w / 2, l / 2);

            int checks = 0;
            SimulationResult lastCheck = null;
            foreach (var c in candidates.OrderBy(p => p.DistanceTo(center)))
            {
                var board = new IroningBoard(c.X, c.Y, BoardHeight, boardLength, boardWidth, angle);
                if (!board.GetCorners().All(room.Contains)) continue;
                if (board.GetCorners().Any(p => input.Furniture.Any(f => f.Contains(p)))) continue;
                if (input.Furniture.Any(f => f.Polygon.Any(board.Contains))) continue;
                // Быстрый отсев: даже по прямой шнур не дотянется до доски.
                if (outlets.Min(o => o.Position.DistanceTo(board.PointAt(0, 0))) > cord.Length + boardLength / 2) continue;

                var garment = PlaceGarment(input, gcx, gcy, c, BoardHeight);
                if (garment.Points.Any(p => !room.Contains(p.Position) || input.Furniture.Any(f => f.Contains(p.Position)))) continue;

                var sim = new IroningSimulation(room, cord, board, iron, garment, input.Furniture);
                lastCheck = sim.Check();
                if (lastCheck.CanIron)
                    return new AutoLayoutResult
                    {
                        Success = true, Room = room, Cord = cord, Board = board, Iron = iron, Garment = garment,
                        Furniture = input.Furniture, Check = lastCheck,
                        Message = $"Доска поставлена в точку ({c.X:0.00}; {c.Y:0.00}) м, угол {angle:0}°.",
                    };
                if (++checks >= MaxChecks) break;
            }
            var fail = Fail("Не нашлось места для доски, где можно прогладить всю одежду. " +
                            "Попробуйте убрать часть мебели или уменьшить одежду.");
            fail.Check = lastCheck;
            return fail;
        }

        /// <summary>Сдвигает одежду так, чтобы её центр оказался в центре доски, на высоте доски.</summary>
        private static Garment PlaceGarment(AutoLayoutInput input, double gcx, double gcy, Point2D to, double z)
        {
            var points = input.GarmentShape.Select(p => new GarmentPoint(p.Name,
                p.Position.X - gcx + to.X, p.Position.Y - gcy + to.Y, z)).ToList();
            var seams = input.Seams.Select(s => new Seam(s.FirstName, s.SecondName)).ToList();
            return new Garment(points, seams);
        }

        private static AutoLayoutResult Fail(string message) =>
            new AutoLayoutResult { Success = false, Message = message };
    }
}
