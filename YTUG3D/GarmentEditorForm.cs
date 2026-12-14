using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace YTYG
{
    /// <summary>
    /// Окно рисования одежды мышкой. Поле размечено в метрах: одна клетка 10 см.
    /// ЛКМ ставит точку, ПКМ убирает последнюю. В режиме «Швы» два клика по точкам соединяют их швом.
    /// Результат: точки (Z = 0) и швы, их принимает основная форма и автоподбор.
    /// </summary>
    public sealed class GarmentEditorForm : Form
    {
        /// <summary>Размер поля для рисования, м.</summary>
        public const double FieldSize = 2.5;
        /// <summary>Шаг привязки к сетке, м.</summary>
        public const double Snap = 0.05;

        public List<GarmentPoint> ResultPoints { get; private set; }
        public List<Seam> ResultSeams { get; private set; }

        private readonly List<PointF> pts = new List<PointF>();          // в метрах
        private readonly List<(int a, int b)> seams = new List<(int, int)>();
        private readonly PictureBox canvas;
        private readonly Label info;
        private readonly CheckBox seamMode;
        private int seamStart = -1;
        private PointF? hover;

        public GarmentEditorForm(IEnumerable<GarmentPoint> points = null, IEnumerable<Seam> seamList = null)
        {
            Text = "Рисование одежды";
            Width = 900; Height = 760; MinimumSize = new Size(700, 600);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5f);
            BackColor = Color.FromArgb(242, 245, 249);

            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(10, 8, 10, 0), BackColor = Color.White };
            seamMode = new CheckBox { Text = "Режим швов", AutoSize = true, Margin = new Padding(0, 6, 16, 0) };
            seamMode.CheckedChanged += (s, e) => { seamStart = -1; canvas.Invalidate(); UpdateInfo(); };
            top.Controls.Add(seamMode);
            top.Controls.Add(Btn("Отменить точку", (s, e) => RemoveLast()));
            top.Controls.Add(Btn("Очистить", (s, e) => { pts.Clear(); seams.Clear(); seamStart = -1; canvas.Invalidate(); UpdateInfo(); }));
            var presets = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 210, Margin = new Padding(0, 4, 8, 0) };
            presets.Items.Add("Пресет одежды...");
            presets.Items.AddRange(GarmentPresets.All.Select(p => (object)p.Title).ToArray());
            presets.SelectedIndex = 0;
            presets.SelectedIndexChanged += (s, e) => { if (presets.SelectedIndex > 0) LoadPreset(GarmentPresets.All[presets.SelectedIndex - 1]); };
            top.Controls.Add(presets);
            var ok = Btn("Готово", (s, e) => Finish());
            ok.BackColor = Color.FromArgb(46, 139, 87); ok.ForeColor = Color.White;
            top.Controls.Add(ok);

            info = new Label { Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(12, 6, 12, 6), BackColor = Color.White, ForeColor = Color.FromArgb(55, 70, 90) };
            canvas = new PictureBox { Dock = DockStyle.Fill, BackColor = Color.White };
            canvas.Paint += DrawCanvas;
            canvas.MouseClick += CanvasClick;
            canvas.MouseMove += (s, e) => { hover = ToMeters(e.Location); canvas.Invalidate(); };
            canvas.MouseLeave += (s, e) => { hover = null; canvas.Invalidate(); };
            canvas.Resize += (s, e) => canvas.Invalidate();

            Controls.Add(canvas); Controls.Add(info); Controls.Add(top);

            // Открываем с уже заданной одеждой, сдвинутой в поле.
            var given = points?.ToList() ?? new List<GarmentPoint>();
            if (given.Count > 0)
            {
                double x0 = given.Min(p => p.Position.X), y0 = given.Min(p => p.Position.Y);
                double w = given.Max(p => p.Position.X) - x0, h = given.Max(p => p.Position.Y) - y0;
                double ox = (FieldSize - w) / 2 - x0, oy = (FieldSize - h) / 2 - y0;
                foreach (var p in given) pts.Add(new PointF((float)(p.Position.X + ox), (float)(p.Position.Y + oy)));
                foreach (var s in seamList ?? Enumerable.Empty<Seam>())
                {
                    int a = given.FindIndex(p => p.Name.Equals(s.FirstName, StringComparison.OrdinalIgnoreCase));
                    int b = given.FindIndex(p => p.Name.Equals(s.SecondName, StringComparison.OrdinalIgnoreCase));
                    if (a >= 0 && b >= 0 && a != b) seams.Add((a, b));
                }
            }
            UpdateInfo();
        }

        private static Button Btn(string text, EventHandler click)
        {
            var b = new Button { Text = text, AutoSize = true, Height = 32, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(229, 236, 244), Margin = new Padding(0, 0, 8, 0), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; b.Click += click; return b;
        }

        private static string PointName(int i) => i < 26 ? ((char)('A' + i)).ToString() : "P" + (i + 1);

        // ---- Перевод экран <-> метры ----
        private float Margin0 => 56;
        private float Px => Math.Min(canvas.Width - Margin0 - 20, canvas.Height - Margin0 - 20) / (float)FieldSize;
        private PointF ToScreen(PointF m) => new PointF(Margin0 + m.X * Px, Margin0 + m.Y * Px);
        private PointF? ToMeters(Point s)
        {
            double x = (s.X - Margin0) / Px, y = (s.Y - Margin0) / Px;
            if (x < -0.01 || y < -0.01 || x > FieldSize + 0.01 || y > FieldSize + 0.01) return null;
            x = Math.Round(x / Snap) * Snap; y = Math.Round(y / Snap) * Snap;
            return new PointF((float)Math.Max(0, Math.Min(FieldSize, x)), (float)Math.Max(0, Math.Min(FieldSize, y)));
        }
        private int NearestPoint(Point s)
        {
            for (int i = 0; i < pts.Count; i++)
            {
                var p = ToScreen(pts[i]);
                if (Math.Abs(p.X - s.X) < 10 && Math.Abs(p.Y - s.Y) < 10) return i;
            }
            return -1;
        }

        private void CanvasClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right) { RemoveLast(); return; }
            if (e.Button != MouseButtons.Left) return;
            if (seamMode.Checked)
            {
                int i = NearestPoint(e.Location);
                if (i < 0) return;
                if (seamStart < 0) seamStart = i;
                else
                {
                    if (i != seamStart && !seams.Any(s => (s.a == seamStart && s.b == i) || (s.a == i && s.b == seamStart)))
                        seams.Add((seamStart, i));
                    seamStart = -1;
                }
            }
            else
            {
                var m = ToMeters(e.Location);
                if (m == null || pts.Any(p => Math.Abs(p.X - m.Value.X) < 1e-4 && Math.Abs(p.Y - m.Value.Y) < 1e-4)) return;
                pts.Add(m.Value);
            }
            canvas.Invalidate(); UpdateInfo();
        }

        private void RemoveLast()
        {
            if (pts.Count == 0) return;
            int last = pts.Count - 1;
            pts.RemoveAt(last);
            seams.RemoveAll(s => s.a == last || s.b == last);
            seamStart = -1;
            canvas.Invalidate(); UpdateInfo();
        }

        private void Template()
        {
            LoadPreset(GarmentPresets.All[0]);
        }

        /// <summary>Загружает пресет по центру поля, с привязкой к сетке.</summary>
        private void LoadPreset(GarmentPreset preset)
        {
            pts.Clear(); seams.Clear(); seamStart = -1;
            double w = preset.Points.Max(p => p.X), h = preset.Points.Max(p => p.Y);
            double ox = Math.Round((FieldSize - w) / 2 / Snap) * Snap, oy = Math.Round((FieldSize - h) / 2 / Snap) * Snap;
            pts.AddRange(preset.Points.Select(p => new PointF((float)(p.X + ox), (float)(p.Y + oy))));
            seams.AddRange(preset.Seams);
            canvas.Invalidate(); UpdateInfo();
        }

        private void UpdateInfo()
        {
            string size = "";
            if (pts.Count >= 2)
            {
                double w = pts.Max(p => p.X) - pts.Min(p => p.X), h = pts.Max(p => p.Y) - pts.Min(p => p.Y);
                size = $"Размер одежды: {w:0.00} × {h:0.00} м.   ";
            }
            string mode = seamMode.Checked
                ? (seamStart < 0 ? "Швы: кликните первую точку шва." : $"Швы: теперь вторую точку (начало: {PointName(seamStart)}).")
                : "ЛКМ: поставить точку, ПКМ: убрать последнюю. Шаг 5 см.";
            info.Text = $"{size}Точек: {pts.Count}, швов: {seams.Count}.\r\n{mode}  Одна клетка = 10 см, все размеры в метрах.";
        }

        private void Finish()
        {
            if (pts.Count < 3) { MessageBox.Show(this, "Нужно минимум три точки.", "Рисование одежды"); return; }
            ResultPoints = pts.Select((p, i) => new GarmentPoint(PointName(i), Math.Round(p.X, 3), Math.Round(p.Y, 3), 0)).ToList();
            ResultSeams = seams.Select(s => new Seam(PointName(s.a), PointName(s.b))).ToList();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void DrawCanvas(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            
            using (var minor = new Pen(Color.FromArgb(236, 241, 247)))
            using (var major = new Pen(Color.FromArgb(200, 212, 226)))
            using (var font = new Font("Segoe UI", 8.5f))
            {
                for (int i = 0; i <= (int)Math.Round(FieldSize / 0.1); i++)
                {
                    double m = i * 0.1;
                    var pen = i % 5 == 0 ? major : minor;
                    var a = ToScreen(new PointF((float)m, 0)); var b = ToScreen(new PointF((float)m, (float)FieldSize));
                    var c = ToScreen(new PointF(0, (float)m)); var d = ToScreen(new PointF((float)FieldSize, (float)m));
                    g.DrawLine(pen, a, b); g.DrawLine(pen, c, d);
                    if (i % 5 == 0)
                    {
                        string t = m.ToString("0.0") + " м";
                        g.DrawString(t, font, Brushes.SlateGray, a.X - 14, Margin0 - 22);
                        g.DrawString(t, font, Brushes.SlateGray, 4, c.Y - 8);
                    }
                }
            }

            if (pts.Count >= 3)
                using (var fill = new SolidBrush(Color.FromArgb(70, 62, 169, 137)))
                    g.FillPolygon(fill, pts.Select(ToScreen).ToArray());

            // Контур с длинами сторон в метрах.
            using (var edge = new Pen(Color.FromArgb(25, 115, 91), 2f))
            using (var font = new Font("Segoe UI", 8f, FontStyle.Bold))
            {
                int edges = pts.Count >= 3 ? pts.Count : pts.Count - 1;
                for (int i = 0; i < edges; i++)
                {
                    var p1 = pts[i]; var p2 = pts[(i + 1) % pts.Count];
                    var s1 = ToScreen(p1); var s2 = ToScreen(p2);
                    g.DrawLine(edge, s1, s2);
                    double len = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
                    g.DrawString($"{len:0.00} м", font, Brushes.DarkSlateGray, (s1.X + s2.X) / 2 + 4, (s1.Y + s2.Y) / 2 + 2);
                }
            }

            // Швы.
            using (var seamPen = new Pen(Color.OrangeRed, 2.5f) { DashStyle = DashStyle.Dash })
                foreach (var s in seams)
                    if (s.a < pts.Count && s.b < pts.Count) g.DrawLine(seamPen, ToScreen(pts[s.a]), ToScreen(pts[s.b]));

            // Точки.
            using (var font = new Font("Segoe UI", 9f, FontStyle.Bold))
                for (int i = 0; i < pts.Count; i++)
                {
                    var p = ToScreen(pts[i]);
                    var brush = i == seamStart ? Brushes.OrangeRed : new SolidBrush(Color.FromArgb(22, 111, 88));
                    g.FillEllipse(brush, p.X - 5, p.Y - 5, 10, 10);
                    g.DrawString(PointName(i), font, Brushes.DarkSlateGray, p.X + 6, p.Y - 16);
                }

            // Подсказка под курсором.
            if (hover != null && !seamMode.Checked)
            {
                var h = ToScreen(hover.Value);
                using (var pen = new Pen(Color.FromArgb(120, 36, 112, 190)))
                    g.DrawEllipse(pen, h.X - 5, h.Y - 5, 10, 10);
                using (var font = new Font("Segoe UI", 8f))
                    g.DrawString($"{hover.Value.X:0.00}; {hover.Value.Y:0.00} м", font, Brushes.SteelBlue, h.X + 8, h.Y + 6);
            }
        }
    }
}
