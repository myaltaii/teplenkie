using System.Collections.Generic;
using System.Drawing;

namespace YTYG
{
    /// <summary>Готовая выкройка: контур в метрах (от левого верхнего угла) и швы по номерам точек.</summary>
    public sealed class GarmentPreset
    {
        public string Title { get; }
        public PointF[] Points { get; }
        public (int a, int b)[] Seams { get; }
        public GarmentPreset(string title, PointF[] points, params (int, int)[] seams)
        { Title = title; Points = points; Seams = seams; }
    }

    /// <summary>
    /// Пресеты одежды для окна рисования. Размеры примерные, взрослый размер M, в метрах.
    /// Чтобы добавить свой пресет, допишите его в список All.
    /// </summary>
    public static class GarmentPresets
    {
        private static PointF P(double x, double y) => new PointF((float)x, (float)y);

        public static readonly List<GarmentPreset> All = new List<GarmentPreset>
        {
            new GarmentPreset("Полотенце 1.40 × 0.70 м",
                new[] { P(0, 0), P(0.7, 0), P(1.4, 0), P(1.4, 0.7), P(0.7, 0.7), P(0, 0.7) },
                (1, 4)),                               // сгиб пополам

            new GarmentPreset("Футболка",
                new[] { P(0, 0), P(0.4, 0), P(0.65, 0.15), P(0.9, 0), P(1.3, 0), P(1.3, 0.4),
                        P(1.0, 0.4), P(1.0, 1.1), P(0.3, 1.1), P(0.3, 0.4), P(0, 0.4) },
                (9, 6)),                               // линия рукавов

            new GarmentPreset("Рубашка с длинным рукавом",
                new[] { P(0, 0), P(0.55, 0), P(0.65, 0.1), P(0.75, 0), P(1.3, 0), P(1.3, 0.2),
                        P(0.95, 0.2), P(0.95, 0.85), P(0.35, 0.85), P(0.35, 0.2), P(0, 0.2) },
                (9, 6), (2, 7)),                       // рукава и середина спинки

            new GarmentPreset("Брюки",
                new[] { P(0.03, 0), P(0.255, 0), P(0.48, 0), P(0.51, 1.0), P(0.31, 1.0),
                        P(0.255, 0.3), P(0.2, 1.0), P(0, 1.0) },
                (1, 5)),                               // по стрелке

            new GarmentPreset("Юбка",
                new[] { P(0.15, 0), P(0.35, 0), P(0.55, 0), P(0.7, 0.6), P(0.35, 0.6), P(0, 0.6) },
                (1, 4)),

            new GarmentPreset("Платье",
                new[] { P(0.3, 0), P(0.6, 0), P(0.65, 0.4), P(0.9, 1.1), P(0, 1.1), P(0.25, 0.4) },
                (5, 2)),                               // талия

            new GarmentPreset("Наволочка 0.70 × 0.70 м",
                new[] { P(0, 0), P(0.7, 0), P(0.7, 0.7), P(0, 0.7) },
                (0, 2)),                               // по диагонали
        };
    }
}
