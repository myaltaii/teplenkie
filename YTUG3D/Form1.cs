using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace YTYG
{
    public partial class Form1 : Form
    {
        private TextBox autoRoomInput, roomInput,outletsInput, cordInput, boardInput, ironInput, garmentInput, seamsInput, furnitureInput;
        private TextBox rotationInput;
        private ComboBox seamSelect;
        private TrackBar garmentScaleSlider;
        private Label garmentScaleLabel;
        private double appliedScale = 1;
        private bool updatingScale;
        private double garmentRotateX, garmentRotateY;
        private PictureBox sceneView;
        private Label resultLabel;
        private Garment currentGarment;
        private Room currentRoom;
        private Cord currentCord;
        private IroningBoard currentBoard;
        private Iron currentIron;
        private List<Furniture> currentFurniture = new List<Furniture>();
        private float cameraYaw = -0.72f, cameraPitch = 0.62f, cameraZoom = 1.0f;
        private Point lastMouse; private bool draggingCamera, draggingGarment;

        public Form1()
        {
            Text = "YTUG 3D — моделирование глажки";
            Width = 1250; Height = 820; MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BuildInterface();
            sceneView.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left) { draggingCamera = true; lastMouse = e.Location; sceneView.Cursor = Cursors.SizeAll; }
                if (e.Button == MouseButtons.Right)
                {
                    if (currentGarment == null) RunCheck();
                    if (currentGarment != null && currentGarment.Points.Count > 0)
                    {
                        garmentRotateX = (currentGarment.Points.Min(p => p.Position.X) + currentGarment.Points.Max(p => p.Position.X)) / 2;
                        garmentRotateY = (currentGarment.Points.Min(p => p.Position.Y) + currentGarment.Points.Max(p => p.Position.Y)) / 2;
                        draggingGarment = true; lastMouse = e.Location; sceneView.Cursor = Cursors.Hand;
                    }
                }
            };
            sceneView.MouseUp += (s, e) =>
            {
                bool changed = draggingGarment;
                draggingCamera = draggingGarment = false;
                sceneView.Cursor = Cursors.Default;
                if (changed) RunCurrentCheck();
            };
            sceneView.MouseMove += (s, e) =>
            {
                if (draggingGarment && currentGarment != null && currentGarment.Points.Count > 0)
                {
                    currentGarment.Rotate((e.X - lastMouse.X) * 0.6, garmentRotateX, garmentRotateY);
                    lastMouse = e.Location;
                    sceneView.Invalidate();
                }
                else if (draggingCamera)
                {
                    cameraYaw += (e.X - lastMouse.X) * 0.012f;
                    cameraPitch = Math.Max(0.18f, Math.Min(1.35f, cameraPitch + (e.Y - lastMouse.Y) * 0.009f));
                    lastMouse = e.Location;
                    sceneView.Invalidate();
                }
            };
            sceneView.MouseWheel += (s, e) => { cameraZoom = Math.Max(0.55f, Math.Min(2.8f, cameraZoom * (e.Delta > 0 ? 1.1f : 0.91f))); sceneView.Invalidate(); };
        }

        private void BuildInterface()
        {
            BackColor = Color.FromArgb(242, 245, 249);
            ForeColor = Color.FromArgb(35, 48, 65);
            Font = new Font("Segoe UI", 9.5f);
            Width = 1380; Height = 900; MinimumSize = new Size(1120, 720);

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = BackColor };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(25, 39, 58), Padding = new Padding(24, 12, 24, 10) };
            header.Controls.Add(new Label { Text = "YTUG 3D", ForeColor = Color.White, Font = new Font("Segoe UI", 20, FontStyle.Bold), AutoSize = true, Location = new Point(22, 12) });
            header.Controls.Add(new Label { Text = "МОДЕЛИРОВАНИЕ РАБОЧЕГО МЕСТА ДЛЯ ГЛАЖКИ", ForeColor = Color.FromArgb(177, 194, 214), Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), AutoSize = true, Location = new Point(26, 49) });
            root.Controls.Add(header, 0, 0);

            var split = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1, BackColor = BackColor };
            root.Controls.Add(split, 0, 1);
            Shown += (s, e) =>
            {
                // Р Р°Р·РјРµСЂС‹ Р·Р°РґР°СЋС‚СЃСЏ РїРѕСЃР»Рµ РїРµСЂРІРёС‡РЅРѕРіРѕ СЂР°СЃС‡С‘С‚Р° WinForms, РєРѕРіРґР° SplitContainer СѓР¶Рµ РёРјРµРµС‚ СЂРµР°Р»СЊРЅСѓСЋ С€РёСЂРёРЅСѓ.
                split.Panel1MinSize = 440;
                split.Panel2MinSize = 430;
                int maxDistance = split.ClientSize.Width - split.Panel2MinSize - split.SplitterWidth;
                split.SplitterDistance = Math.Max(split.Panel1MinSize, Math.Min(485, maxDistance));
            };
            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(18, 14, 14, 18), BackColor = BackColor };
            split.Panel1.Controls.Add(scroll);
            var flow = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = BackColor };
            scroll.Controls.Add(flow);

            flow.Controls.Add(new Label { Text = "Параметры помещения", Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.FromArgb(31, 48, 69), AutoSize = true, Margin = new Padding(0, 0, 0, 2) });
            flow.Controls.Add(new Label { Text = "Заполните исходные данные. Пример уже загружен — его можно сразу проверить.", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(105, 120, 139), AutoSize = true, MaximumSize = new Size(430, 0), Margin = new Padding(0, 0, 0, 12) });

            AddInput(flow, "АВТО  ·  размер комнаты: ширина, длина (м)", out autoRoomInput, "6, 5", 28);
            flow.Controls.Add(new Label { Text = "Для автоподбора нужны только размер комнаты, одежда (06), швы (07) и мебель (08). Доску, розетки, шнур и утюг программа подберёт сама и заполнит поля с 01 по 05.", Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(105, 120, 139), AutoSize = true, MaximumSize = new Size(430, 0), Margin = new Padding(0, 0, 0, 6) });
            var auto = MakeButton("Подобрать всё автоматически", Color.FromArgb(46, 139, 87), Color.White, 420, 40);
            auto.Click += (s, e) => RunAuto();
            flow.Controls.Add(auto);

            AddInput(flow, "01  КОМНАТА  ·  углы X,Y по порядку, м", out roomInput, "0,0\r\n6,0\r\n6,5\r\n0,5", 68);
            AddInput(flow, "02  РОЗЕТКИ  ·  имя, X, Y, высота, м", out outletsInput, "Розетка 1,0.5,0.5,0.4\r\nРозетка 2,5.5,4.5,0.4", 54);
            AddInput(flow, "03  ДЛИНА ШНУРА  ·  м", out cordInput, "4", 28);
            AddInput(flow, "04  ДОСКА  ·  X, Y, высота, длина, ширина (м), угол (°)", out boardInput, "3,2.5,0.8,2,0.6,0", 28);
            AddInput(flow, "05  УТЮГ  ·  длина рабочей части, м", out ironInput, "1.2", 28);
            AddInput(flow, "06  ОДЕЖДА  ·  имя, X, Y, Z, м", out garmentInput, "A,2.2,2.3,0.8\r\nB,3.8,2.3,0.8\r\nC,3.8,2.8,0.8\r\nD,2.2,2.8,0.8", 68);
            var draw = MakeButton("Нарисовать одежду мышкой", Color.FromArgb(36, 112, 190), Color.White, 420, 36);
            draw.Click += (s, e) => OpenGarmentEditor();
            flow.Controls.Add(draw);
            AddInput(flow, "07  ШВЫ  ·  имя первой точки, второй", out seamsInput, "A,B\r\nB,C", 42);
            AddInput(flow, "08  МЕБЕЛЬ  ·  имя: X,Y; X,Y; ... (м)", out furnitureInput, "Шкаф: 0.5,3.5; 1.5,3.5; 1.5,4.5; 0.5,4.5", 52);

            flow.Controls.Add(new Label { Text = "Действия", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(31, 48, 69), AutoSize = true, Margin = new Padding(0, 10, 0, 7) });
            var seamRow = new FlowLayoutPanel { AutoSize = true, Width = 440, WrapContents = false, Margin = new Padding(0, 0, 0, 5) };
            seamRow.Controls.Add(new Label { Text = "Шов:", AutoSize = true, Margin = new Padding(2, 7, 5, 0) });
            seamSelect = new ComboBox { Width = 345, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            foreach (string line in seamsInput.Lines.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
                var seam = Parts(line, ',');
                if (seam.Length == 2) seamSelect.Items.Add(seam[0] + " - " + seam[1]);
            }
            if (seamSelect.Items.Count > 0) seamSelect.SelectedIndex = 0;
            seamRow.Controls.Add(seamSelect);
            flow.Controls.Add(seamRow);

            var buttons = new FlowLayoutPanel { AutoSize = true, Width = 440, WrapContents = true, Margin = new Padding(0, 0, 0, 12) };
            var check = MakeButton("Проверить сценарий", Color.FromArgb(36, 112, 190), Color.White, 420, 42);
            check.Click += (s,e) => RunCheck();
            var fold = MakeButton("Согнуть выбранный шов", Color.FromArgb(229, 236, 244), Color.FromArgb(45, 64, 86), 205, 36);
            fold.Click += (s,e) => ChangeFold(true);
            var unfold = MakeButton("Разогнуть", Color.FromArgb(229, 236, 244), Color.FromArgb(45, 64, 86), 125, 36);
            unfold.Click += (s,e) => ChangeFold(false);
            var flip = MakeButton("Перевернуть одежду", Color.FromArgb(229, 236, 244), Color.FromArgb(45, 64, 86), 205, 36);
            flip.Click += (s,e) => { if (currentGarment == null) RunCheck(); if(currentGarment!=null) { currentGarment.TurnOver(); RunCurrentCheck(); } };
            buttons.Controls.AddRange(new Control[] { check, fold, unfold, flip });
            flow.Controls.Add(buttons);

            var garmentTools = new Panel { Width = 440, Height = 145, BackColor = Color.White, Padding = new Padding(10), Margin = new Padding(0, 0, 0, 12) };
            garmentScaleLabel = new Label { Text = "Размер одежды: 100%", AutoSize = true, Location = new Point(10, 7), ForeColor = Color.FromArgb(82, 101, 123), Font = new Font("Segoe UI", 8.3f, FontStyle.Bold) };
            garmentScaleSlider = new TrackBar { Minimum = 50, Maximum = 200, Value = 100, TickFrequency = 25, Width = 410, Height = 43, Location = new Point(4, 25) };
            garmentScaleSlider.ValueChanged += (s, e) => SetGarmentScale();
            garmentTools.Controls.Add(garmentScaleLabel);
            garmentTools.Controls.Add(garmentScaleSlider);
            garmentTools.Controls.Add(new Label { Text = "Поворот: угол,X,Y", AutoSize = true, Location = new Point(10, 83), ForeColor = Color.FromArgb(82, 101, 123), Font = new Font("Segoe UI", 8.3f, FontStyle.Bold) });
            rotationInput = new TextBox { Text = "90,3,2.55", Width = 145, Location = new Point(10, 104), Font = new Font("Segoe UI", 9.5f) };
            var rotate = MakeButton("Повернуть", Color.FromArgb(229, 236, 244), Color.FromArgb(45, 64, 86), 115, 32);
            rotate.Location = new Point(165, 101);
            rotate.Click += (s, e) => RotateGarment();
            var mirror = MakeButton("Зеркало", Color.FromArgb(229, 236, 244), Color.FromArgb(45, 64, 86), 105, 32);
            mirror.Location = new Point(290, 101);
            mirror.Click += (s, e) => MirrorGarment();
            garmentTools.Controls.AddRange(new Control[] { rotationInput, rotate, mirror });
            flow.Controls.Add(garmentTools);

            resultLabel = new Label { AutoSize = true, MaximumSize = new Size(430, 0), Width = 430, BackColor = Color.White, ForeColor = Color.FromArgb(65, 81, 101), Padding = new Padding(14), Margin = new Padding(0, 2, 0, 16), Text = "Результат проверки появится здесь.\r\n\r\nНажмите «Проверить сценарий», чтобы оценить доступность глажки." };
            flow.Controls.Add(resultLabel);

            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 16, 18, 18), BackColor = BackColor };
            split.Panel2.Controls.Add(right);
            var canvasCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            right.Controls.Add(canvasCard);
            var canvasHeader = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.White };
            canvasHeader.Controls.Add(new Label { Text = "3D-модель помещения", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(31, 48, 69), AutoSize = true, Location = new Point(8, 2) });
            canvasHeader.Controls.Add(new Label { Text = "ЛКМ — камера · ПКМ — поворот одежды · колесо — масштаб", Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(115, 130, 148), AutoSize = true, Location = new Point(10, 27) });
            canvasCard.Controls.Add(canvasHeader);
            sceneView = new PictureBox { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 252, 254), Padding = new Padding(4) };
            sceneView.Paint += DrawScene;
            canvasCard.Controls.Add(sceneView);
            canvasHeader.BringToFront();
        }

        private static Button MakeButton(string text, Color back, Color fore, int width, int height)
        {
            var button = new Button { Text = text, Width = width, Height = height, BackColor = back, ForeColor = fore, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 8), UseVisualStyleBackColor = false };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(back, 0.08f);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(back, 0.08f);
            return button;
        }

        private static void AddInput(FlowLayoutPanel parent, string title, out TextBox box, string value, int height)
        {
            var group = new Panel { Width = 440, Height = height + 48, BackColor = Color.White, Padding = new Padding(10, 7, 10, 7), Margin = new Padding(0, 5, 0, 5) };
            var label = new Label { Text = title, AutoSize = false, Width = 418, Height = 22, Location = new Point(10, 5), ForeColor = Color.FromArgb(82, 101, 123), Font = new Font("Segoe UI", 8.3f, FontStyle.Bold) };
            box = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Width = 418, Height = height, Location = new Point(10, 27), Text = value, Font = new Font("Segoe UI", 9.5f), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(250, 252, 254), ForeColor = Color.FromArgb(38, 53, 71) };
            group.Controls.Add(label); group.Controls.Add(box); parent.Controls.Add(group);
        }

        private static double Number(string s)
        {
            if (!double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ||
                double.IsNaN(v) || double.IsInfinity(v))
                throw new FormatException("Не удалось прочитать число: " + s);
            return v;
        }
        private static string[] Parts(string line, char separator) =>
            line.Split(separator).Select(x => x.Trim()).ToArray();

        private void ReadScene()
        {
            var corners = roomInput.Lines.Where(x => !string.IsNullOrWhiteSpace(x)).Select(line =>
            {
                var a=Parts(line, ','); if(a.Length!=2) throw new FormatException("Угол комнаты задаётся как X,Y.");
                return new Point2D(Number(a[0]), Number(a[1]));
            }).ToList();
            if(corners.Count<3) throw new FormatException("У комнаты должно быть минимум три угла.");
            currentRoom=new Room(corners);

            var outlets=new List<Outlet>();
            foreach(string line in outletsInput.Lines.Where(x=>!string.IsNullOrWhiteSpace(x)))
            {
                var a=Parts(line, ','); if(a.Length!=4) throw new FormatException("Розетка задаётся как имя,X,Y,высота.");
                outlets.Add(new Outlet(a[0],Number(a[1]),Number(a[2]),Number(a[3])));
            }
            if(outlets.Count==0) throw new FormatException("Добавьте хотя бы одну розетку.");

            var b=Parts(boardInput.Text, ',');
            if(b.Length!=6) throw new FormatException("Доска задаётся как X,Y,высота,длина,ширина,угол.");
            currentBoard=new IroningBoard(Number(b[0]),Number(b[1]),Number(b[2]),Number(b[3]),Number(b[4]),Number(b[5]));
            currentCord=new Cord(Number(cordInput.Text), outlets);
            currentIron=new Iron(Number(ironInput.Text));
            bool wasTurnedOver = currentGarment != null && currentGarment.IsTurnedOver;
            var foldedSeams = currentGarment == null ? new List<Seam>() : currentGarment.Seams.Where(s => s.IsFolded).ToList();
            int selectedSeam = seamSelect.SelectedIndex;
            currentGarment=ReadGarment();
            if (wasTurnedOver) currentGarment.TurnOver();
            foreach (var seam in currentGarment.Seams)
                if (foldedSeams.Any(old =>
                    (old.FirstName.Equals(seam.FirstName, StringComparison.OrdinalIgnoreCase) && old.SecondName.Equals(seam.SecondName, StringComparison.OrdinalIgnoreCase)) ||
                    (old.FirstName.Equals(seam.SecondName, StringComparison.OrdinalIgnoreCase) && old.SecondName.Equals(seam.FirstName, StringComparison.OrdinalIgnoreCase)))) seam.Fold();
            seamSelect.Items.Clear();
            foreach (var seam in currentGarment.Seams) seamSelect.Items.Add(seam.FirstName + " - " + seam.SecondName);
            if (seamSelect.Items.Count > 0) seamSelect.SelectedIndex = Math.Max(0, Math.Min(selectedSeam, seamSelect.Items.Count - 1));
            currentFurniture=ReadFurniture();
            ResetGarmentTools();
        }

        private Garment ReadGarment()
        {
            var points=new List<GarmentPoint>();
            foreach(string line in garmentInput.Lines.Where(x=>!string.IsNullOrWhiteSpace(x)))
            {
                var a=Parts(line, ','); if(a.Length!=4) throw new FormatException("Точка одежды задаётся как имя,X,Y,Z.");
                if(points.Any(p=>p.Name.Equals(a[0],StringComparison.OrdinalIgnoreCase))) throw new FormatException("Повторяется имя точки: "+a[0]);
                points.Add(new GarmentPoint(a[0],Number(a[1]),Number(a[2]),Number(a[3])));
            }
            var seams=new List<Seam>();
            foreach(string line in seamsInput.Lines.Where(x=>!string.IsNullOrWhiteSpace(x)))
            {
                var a=Parts(line, ','); if(a.Length!=2) throw new FormatException("Шов задаётся как имяТочки1,имяТочки2.");
                if(!points.Any(p=>p.Name.Equals(a[0],StringComparison.OrdinalIgnoreCase)) ||
                   !points.Any(p=>p.Name.Equals(a[1],StringComparison.OrdinalIgnoreCase)))
                    throw new FormatException("Шов ссылается на неизвестную точку: "+line);
                seams.Add(new Seam(a[0],a[1]));
            }
            return new Garment(points,seams);
        }

        private List<Furniture> ReadFurniture()
        {
            var list=new List<Furniture>();
            foreach(string line in furnitureInput.Lines.Where(x=>!string.IsNullOrWhiteSpace(x)))
            {
                int colon=line.IndexOf(':'); if(colon<=0) throw new FormatException("Мебель задаётся как имя: X,Y; X,Y; X,Y.");
                string name=line.Substring(0,colon).Trim();
                var polygon=line.Substring(colon+1).Split(';').Where(x=>!string.IsNullOrWhiteSpace(x)).Select(pair =>
                {
                    var xy=Parts(pair, ','); if(xy.Length!=2) throw new FormatException("Координата мебели задаётся как X,Y.");
                    return new Point2D(Number(xy[0]),Number(xy[1]));
                }).ToList();
                if(polygon.Count<3) throw new FormatException("У мебели должно быть минимум три угла.");
                list.Add(new Furniture(name,polygon));
            }
            return list;
        }

        private static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        /// <summary>Габариты по X и Y в метрах, например "1.60 × 0.50 м".</summary>
        private static string SizeText(List<Point2D> pts) => pts.Count == 0 ? "" :
            $"{pts.Max(p => p.X) - pts.Min(p => p.X):0.00} × {pts.Max(p => p.Y) - pts.Min(p => p.Y):0.00} м";

        /// <summary>Автоподбор: от пользователя только размер комнаты, одежда, швы и мебель.</summary>
        private void RunAuto()
        {
            try
            {
                var size=Parts(autoRoomInput.Text.Replace('x',',').Replace('х',',').Replace('×',','), ',');
                if(size.Length!=2) throw new FormatException("Размер комнаты задаётся как ширина, длина.");
                var garment=ReadGarment();
                var input=new AutoLayoutInput
                {
                    RoomWidth=Number(size[0]), RoomLength=Number(size[1]),
                    GarmentShape=garment.Points, Seams=garment.Seams, Furniture=ReadFurniture(),
                };
                Cursor=Cursors.WaitCursor;
                var r=AutoLayout.Run(input);
                Cursor=Cursors.Default;
                if(!r.Success)
                {
                    resultLabel.ForeColor=Color.DarkRed;
                    resultLabel.Text="АВТОПОДБОР НЕ УДАЛСЯ\r\n"+r.Message+(r.Check!=null?"\r\n"+string.Join("\r\n",r.Check.Messages):"");
                    return;
                }
                // Показываем подобранные значения в полях, чтобы их можно было поправить руками.
                roomInput.Text=string.Join("\r\n",r.Room.Corners.Select(p=>F(p.X)+","+F(p.Y)));
                outletsInput.Text=string.Join("\r\n",r.Cord.Outlets.Select(o=>o.Name+","+F(o.Position.X)+","+F(o.Position.Y)+","+F(o.Position.Z)));
                cordInput.Text=F(r.Cord.Length);
                boardInput.Text=string.Join(",",new[]{r.Board.X,r.Board.Y,r.Board.Height,r.Board.Length,r.Board.Width,r.Board.Angle}.Select(F));
                ironInput.Text=F(r.Iron.Length);
                garmentInput.Text=string.Join("\r\n",r.Garment.Points.Select(p=>p.Name+","+F(p.Position.X)+","+F(p.Position.Y)+","+F(p.Position.Z)));
                currentRoom=r.Room; currentCord=r.Cord; currentBoard=r.Board; currentIron=r.Iron;
                currentGarment=r.Garment; currentFurniture=r.Furniture;
                ResetGarmentTools();
                int selectedSeam = seamSelect.SelectedIndex;
                seamSelect.Items.Clear();
                foreach (var seam in currentGarment.Seams) seamSelect.Items.Add(seam.FirstName + " - " + seam.SecondName);
                if (seamSelect.Items.Count > 0) seamSelect.SelectedIndex = Math.Max(0, Math.Min(selectedSeam, seamSelect.Items.Count - 1));
                RunCurrentCheck();
                resultLabel.Text="ПОДОБРАНО АВТОМАТИЧЕСКИ\r\n"+r.Message+"\r\n"+resultLabel.Text;
            }
            catch(Exception ex) { Cursor=Cursors.Default; resultLabel.ForeColor=Color.DarkRed; resultLabel.Text="Ошибка автоподбора: "+ex.Message; }
        }

        /// <summary>Открывает окно рисования и кладёт нарисованную одежду на центр доски.</summary>
        private void OpenGarmentEditor()
        {
            Garment old = null;
            try { old = ReadGarment(); } catch { }
            using (var editor = new GarmentEditorForm(old?.Points, old?.Seams))
            {
                if (editor.ShowDialog(this) != DialogResult.OK) return;
                var pts = editor.ResultPoints;
                double cx = (pts.Min(p => p.Position.X) + pts.Max(p => p.Position.X)) / 2;
                double cy = (pts.Min(p => p.Position.Y) + pts.Max(p => p.Position.Y)) / 2;
                double bx = 3, by = 2.5, bz = 0.8;
                var b = Parts(boardInput.Text, ',');
                try { if (b.Length >= 3) { bx = Number(b[0]); by = Number(b[1]); bz = Number(b[2]); } } catch { }
                garmentInput.Text = string.Join("\r\n", pts.Select(p => p.Name + "," + F(p.Position.X - cx + bx) + "," + F(p.Position.Y - cy + by) + "," + F(bz)));
                seamsInput.Text = string.Join("\r\n", editor.ResultSeams.Select(s => s.FirstName + "," + s.SecondName));
                RunCheck();
            }
        }

        private void RunCheck()
        {
            try { ReadScene(); RunCurrentCheck(); }
            catch(Exception ex) { resultLabel.Text="Ошибка ввода: "+ex.Message; }
        }
        private void RunCurrentCheck()
        {
            if(currentGarment==null) return;
            try
            {
                SaveGarmentCoordinates();
                var sim=new IroningSimulation(currentRoom,currentCord,currentBoard,currentIron,currentGarment,currentFurniture);
                var result=sim.Check();
                resultLabel.Text=(result.CanIron?"МОЖНО ПОГЛАДИТЬ":"НЕЛЬЗЯ ПОГЛАДИТЬ")+"\r\n"+string.Join("\r\n",result.Messages);
                resultLabel.ForeColor=result.CanIron?Color.DarkGreen:Color.DarkRed;
                sceneView.Invalidate();
            }
            catch(Exception ex) { resultLabel.Text="Ошибка проверки: "+ex.Message; }
        }
        private void SaveGarmentCoordinates()
        {
            if (currentGarment == null || garmentInput == null) return;
            garmentInput.Text = string.Join(Environment.NewLine, currentGarment.Points.Select(p =>
                p.Name + "," + p.Position.X.ToString("0.############", CultureInfo.InvariantCulture) + "," +
                p.Position.Y.ToString("0.############", CultureInfo.InvariantCulture) + "," +
                p.Position.Z.ToString("0.############", CultureInfo.InvariantCulture)));
        }

        private void ResetGarmentTools()
        {
            appliedScale=1; updatingScale=true; garmentScaleSlider.Value=100; updatingScale=false;
            garmentScaleLabel.Text="Размер одежды: 100%";
            if(currentGarment.Points.Count>0)
            {
                var parts=Parts(rotationInput.Text, ',');
                string angle=parts.Length==3?parts[0]:"90";
                double x=(currentGarment.Points.Min(p=>p.Position.X)+currentGarment.Points.Max(p=>p.Position.X))/2;
                double y=(currentGarment.Points.Min(p=>p.Position.Y)+currentGarment.Points.Max(p=>p.Position.Y))/2;
                rotationInput.Text=angle+","+x.ToString("0.###",CultureInfo.InvariantCulture)+","+y.ToString("0.###",CultureInfo.InvariantCulture);
            }
        }

        private void SetGarmentScale()
        {
            if(updatingScale) return;
            int value=garmentScaleSlider.Value;
            try
            {
                if(currentGarment==null) RunCheck();
                if(currentGarment==null || currentGarment.Points.Count==0) return;
                updatingScale=true; garmentScaleSlider.Value=value; updatingScale=false;
                currentGarment.Scale(value/100.0/appliedScale);
                appliedScale=value/100.0;
                garmentScaleLabel.Text="Размер одежды: "+value+"%";
                RunCurrentCheck();
            }
            catch(Exception ex) { resultLabel.Text="Ошибка размера: "+ex.Message; }
        }

        private void RotateGarment()
        {
            try
            {
                if(currentGarment==null) RunCheck();
                if(currentGarment==null) return;
                var a=Parts(rotationInput.Text, ',');
                if(a.Length!=3) throw new FormatException("Формат: угол,X,Y.");
                currentGarment.Rotate(Number(a[0]),Number(a[1]),Number(a[2]));
                RunCurrentCheck();
            }
            catch(Exception ex) { resultLabel.Text="Ошибка поворота: "+ex.Message; }
        }

        private void MirrorGarment()
        {
            if(currentGarment==null) RunCheck();
            if(currentGarment==null) return;
            currentGarment.MirrorLeftToRight();
            RunCurrentCheck();
        }

        private void ChangeFold(bool fold)
        {
            try
            {
                if(currentGarment==null) ReadScene();
                int index=seamSelect.SelectedIndex;
                if(index<0 || index>=currentGarment.Seams.Count) throw new InvalidOperationException("Выберите шов.");
                var seam=currentGarment.Seams[index];
                if(fold) currentGarment.FoldAlongSeam(seam); else currentGarment.UnfoldAlongSeam(seam);
                RunCurrentCheck();
            }
            catch(Exception ex) { resultLabel.Text="Ошибка операции со швом: "+ex.Message; }
        }

        // Совместимость с обработчиками старой формы из Form1.Designer.cs.
        private void btnCheck_Click(object sender, EventArgs e) => RunCheck();
        private void pictureBox_Paint(object sender, PaintEventArgs e) => DrawScene(sender, e);

        private PointF Project3D(Point3D p, double cx, double cy, double scale, double baseZ)
        {
            double dx = p.X - cx, dy = p.Y - cy;
            double hx = dx * Math.Cos(cameraYaw) - dy * Math.Sin(cameraYaw);
            double depth = dx * Math.Sin(cameraYaw) + dy * Math.Cos(cameraYaw);
            double vertical = (p.Z - baseZ) * Math.Cos(cameraPitch) - depth * Math.Sin(cameraPitch);
            return new PointF(sceneView.Width * 0.52f + (float)(hx * scale * cameraZoom),
                sceneView.Height * 0.57f - (float)(vertical * scale * cameraZoom));
        }

        private void Fill3D(Graphics g, IEnumerable<Point3D> points, double cx, double cy, double scale, double baseZ, Color fill, Color edge, float width = 1.5f)
        {
            PointF[] poly = points.Select(p => Project3D(p, cx, cy, scale, baseZ)).ToArray();
            if (poly.Length < 3) return;
            using (var b = new SolidBrush(fill))
            using (var pen = new Pen(edge, width))
            { g.FillPolygon(b, poly); g.DrawPolygon(pen, poly); }
        }

        private void DrawScene(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(245, 248, 252));
            if (currentRoom == null || currentRoom.Corners.Count < 3 || currentBoard == null)
            {
                using (var f = new Font("Segoe UI", 11))
                    g.DrawString("3D-сцена появится после проверки сценария", f, Brushes.SlateGray, 24, 24);
                return;
            }

            double minX = currentRoom.Corners.Min(p => p.X), maxX = currentRoom.Corners.Max(p => p.X);
            double minY = currentRoom.Corners.Min(p => p.Y), maxY = currentRoom.Corners.Max(p => p.Y);
            double cx = (minX + maxX) / 2, cy = (minY + maxY) / 2;
            double span = Math.Max(maxX - minX, maxY - minY);
            double scale = Math.Min((sceneView.Width - 100) / Math.Max(1, span * 1.8), (sceneView.Height - 110) / Math.Max(1, span * 1.65));
            double wallH = Math.Max(2.4, currentBoard.Height + 1.5);
            Func<Point2D, double, Point3D> v = (p, z) => new Point3D(p.X, p.Y, z);

            // РџРѕР» Рё РєРѕРѕСЂРґРёРЅР°С‚РЅР°СЏ СЃРµС‚РєР°.
            var floor = currentRoom.Corners.Select(p => v(p, 0)).ToList();
            Fill3D(g, floor, cx, cy, scale, 0, Color.FromArgb(238, 243, 249), Color.FromArgb(157, 174, 193), 2f);
            using (var grid = new Pen(Color.FromArgb(222, 230, 239), 1))
            {
                for (double x = Math.Ceiling(minX); x <= maxX; x += 1)
                    g.DrawLine(grid, Project3D(new Point3D(x, minY, 0), cx, cy, scale, 0), Project3D(new Point3D(x, maxY, 0), cx, cy, scale, 0));
                for (double y = Math.Ceiling(minY); y <= maxY; y += 1)
                    g.DrawLine(grid, Project3D(new Point3D(minX, y, 0), cx, cy, scale, 0), Project3D(new Point3D(maxX, y, 0), cx, cy, scale, 0));
            }
            // Метры: деления сетки вдоль осей и длина каждой стены.
            using (var tick = new Font("Segoe UI", 7.5f))
            {
                for (double x = Math.Ceiling(minX); x <= maxX + 1e-9; x += 1)
                {
                    PointF p = Project3D(new Point3D(x, minY, 0), cx, cy, scale, 0);
                    g.DrawString(F(x) + " м", tick, Brushes.SlateGray, p.X - 10, p.Y + 3);
                }
                for (double y = Math.Ceiling(minY) + 1; y <= maxY + 1e-9; y += 1)
                {
                    PointF p = Project3D(new Point3D(minX, y, 0), cx, cy, scale, 0);
                    g.DrawString(F(y) + " м", tick, Brushes.SlateGray, p.X - 34, p.Y - 4);
                }
            }
            using (var wallFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var wallBrush = new SolidBrush(Color.FromArgb(46, 80, 120)))
                for (int i = 0; i < currentRoom.Corners.Count; i++)
                {
                    Point2D a = currentRoom.Corners[i], b = currentRoom.Corners[(i + 1) % currentRoom.Corners.Count];
                    PointF m = Project3D(new Point3D((a.X + b.X) / 2, (a.Y + b.Y) / 2, wallH), cx, cy, scale, 0);
                    g.DrawString($"{a.DistanceTo(b):0.00} м", wallFont, wallBrush, m.X - 18, m.Y - 16);
                }

            // РЎС‚РµРЅС‹: РїРѕР»СѓРїСЂРѕР·СЂР°С‡РЅС‹Рµ Р±РѕРєРѕРІС‹Рµ РїР°РЅРµР»Рё.
            for (int i = 0; i < currentRoom.Corners.Count; i++)
            {
                Point2D a = currentRoom.Corners[i], b = currentRoom.Corners[(i + 1) % currentRoom.Corners.Count];
                Fill3D(g, new[] { v(a, 0), v(b, 0), v(b, wallH), v(a, wallH) }, cx, cy, scale, 0,
                    Color.FromArgb(42, 110, 145, 180), Color.FromArgb(130, 139, 158), 1.2f);
            }

            // РњРµР±РµР»СЊ РєР°Рє РѕР±СЉС‘РјРЅС‹Рµ Р±Р»РѕРєРё РїРѕ РєРѕРЅС‚СѓСЂСѓ.
            foreach (var furniture in currentFurniture)
            {
                var low = furniture.Polygon.Select(p => v(p, 0.02)).ToList();
                var high = furniture.Polygon.Select(p => v(p, 1.15)).ToList();
                Fill3D(g, high, cx, cy, scale, 0, Color.FromArgb(190, 196, 207), Color.FromArgb(105, 119, 139), 1.8f);
                for (int i = 0; i < low.Count; i++)
                {
                    int j = (i + 1) % low.Count;
                    Fill3D(g, new[] { low[i], low[j], high[j], high[i] }, cx, cy, scale, 0,
                        Color.FromArgb(155, 181, 190, 204), Color.FromArgb(112, 127, 147), 1f);
                }
                PointF label = Project3D(high[0], cx, cy, scale, 0);
                using (var f = new Font("Segoe UI", 8, FontStyle.Bold))
                    g.DrawString($"{furniture.Name} {SizeText(furniture.Polygon)}", f, Brushes.DarkSlateGray, label.X + 4, label.Y - 14);
            }

            // РќРѕР¶РєРё Рё РІРµСЂС…РЅСЏСЏ РїРѕРІРµСЂС…РЅРѕСЃС‚СЊ РіР»Р°РґРёР»СЊРЅРѕР№ РґРѕСЃРєРё.
            var boardCorners = currentBoard.GetCorners().ToList();
            foreach (var p in boardCorners)
            {
                PointF top = Project3D(new Point3D(p.X, p.Y, currentBoard.Height), cx, cy, scale, 0);
                PointF bottom = Project3D(new Point3D(p.X, p.Y, 0.08), cx, cy, scale, 0);
                using (var leg = new Pen(Color.FromArgb(92, 107, 126), 3f)) g.DrawLine(leg, top, bottom);
            }
            Fill3D(g, boardCorners.Select(p => new Point3D(p.X, p.Y, currentBoard.Height)), cx, cy, scale, 0,
                Color.FromArgb(190, 111, 178, 224), Color.FromArgb(39, 111, 174), 2.2f);

            // РћРґРµР¶РґР° РєР°Рє РѕС‚РґРµР»СЊРЅР°СЏ 3D-РїРѕРІРµСЂС…РЅРѕСЃС‚СЊ.
            if (currentGarment != null && currentGarment.Points.Count >= 3)
            {
                bool turnedOver = currentGarment.IsTurnedOver;
                var garment = currentGarment.Points.Select(p => new Point3D(p.Position.X, p.Position.Y,
                    p.Position.Z + (turnedOver ? currentGarment.Thickness : 0))).ToList();
                Fill3D(g, garment, cx, cy, scale, 0,
                    turnedOver ? Color.FromArgb(190, 170, 125, 190) : Color.FromArgb(175, 62, 169, 137),
                    turnedOver ? Color.FromArgb(75, 43, 91) : Color.FromArgb(25, 115, 91), 2f);
                double labelX = currentGarment.Points.Average(p => p.Position.X);
                double labelY = currentGarment.Points.Average(p => p.Position.Y);
                double labelZ = currentGarment.Points.Average(p => p.Position.Z) + (turnedOver ? currentGarment.Thickness : 0);
                PointF sideLabel = Project3D(new Point3D(labelX, labelY, labelZ), cx, cy, scale, 0);
                string sideText = turnedOver ? "ИЗНАНКА" : "ЛИЦЕВАЯ";
                using (var sideFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                {
                    SizeF labelSize = g.MeasureString(sideText, sideFont);
                    using (var sideBrush = new SolidBrush(turnedOver ? Color.FromArgb(65, 38, 77) : Color.FromArgb(15, 77, 60)))
                        g.DrawString(sideText, sideFont, sideBrush, sideLabel.X - labelSize.Width / 2, sideLabel.Y - labelSize.Height / 2);
                }
                foreach (var seam in currentGarment.Seams)
                {
                    var a = currentGarment.Points.FirstOrDefault(p => p.Name.Equals(seam.FirstName, StringComparison.OrdinalIgnoreCase));
                    var b = currentGarment.Points.FirstOrDefault(p => p.Name.Equals(seam.SecondName, StringComparison.OrdinalIgnoreCase));
                    if (a != null && b != null)
                    {
                        using (var pen = new Pen(seam.IsFolded ? Color.OrangeRed : Color.FromArgb(20, 105, 82), 2.5f))
                        {
                            pen.DashStyle = seam.IsFolded ? System.Drawing.Drawing2D.DashStyle.Dash : System.Drawing.Drawing2D.DashStyle.Solid;
                            g.DrawLine(pen, Project3D(a.Position, cx, cy, scale, 0), Project3D(b.Position, cx, cy, scale, 0));
                        }
                    }
                }
                foreach (var p in currentGarment.Points)
                {
                    PointF pt = Project3D(p.Position, cx, cy, scale, 0);
                    using (var brush = new SolidBrush(Color.FromArgb(22, 111, 88)))
                    { g.FillEllipse(brush, pt.X - 4, pt.Y - 4, 8, 8); }
                    using (var f = new Font("Segoe UI", 8, FontStyle.Bold)) g.DrawString(p.Name, f, Brushes.DarkSlateGray, pt.X + 6, pt.Y - 13);
                }
            }

            // Р РѕР·РµС‚РєРё РЅР° СЃС‚РµРЅР°С… Рё СЃРѕРµРґРёРЅРёС‚РµР»СЊРЅС‹Р№ РїСЂРѕРІРѕРґ РґРѕ РґРѕСЃРєРё.
            foreach (var outlet in currentCord.Outlets)
            {
                PointF pt = Project3D(outlet.Position, cx, cy, scale, 0);
                using (var brush = new SolidBrush(Color.FromArgb(224, 139, 53)))
                using (var pen = new Pen(Color.White, 1.5f))
                { g.FillEllipse(brush, pt.X - 6, pt.Y - 6, 12, 12); g.DrawEllipse(pen, pt.X - 6, pt.Y - 6, 12, 12); }
                using (var f = new Font("Segoe UI", 8, FontStyle.Bold)) g.DrawString(outlet.Name, f, Brushes.SaddleBrown, pt.X + 8, pt.Y - 14);
            }
            var boardCenter = currentBoard.PointAt(0, 0);
            // Гибкий шнур: кратчайший путь от розетки до утюга в обход мебели.
            var cordPath = new CordRouter(currentRoom, currentFurniture).BestRoute(currentCord, boardCenter);
            if (cordPath != null)
            {
                bool enough = cordPath.Length <= currentCord.Length + 1e-8;
                var pts = cordPath.Points.Select(p => Project3D(p, cx, cy, scale, 0)).ToArray();
                using (var cable = new Pen(enough ? Color.FromArgb(219, 144, 56) : Color.Crimson, 2.2f))
                { cable.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash; if (pts.Length > 1) g.DrawLines(cable, pts); }
            }

            // РЈС‚СЋРі вЂ” РѕР±СЉС‘РјРЅС‹Р№ РєРѕСЂРїСѓСЃ СЃ СЂСѓС‡РєРѕР№ РЅР° РїРѕРІРµСЂС…РЅРѕСЃС‚Рё РґРѕСЃРєРё.
            double ia = currentBoard.Angle * Math.PI / 180.0;
            Point3D IronPoint(double lx, double ly) => new Point3D(
                boardCenter.X + lx * Math.Cos(ia) - ly * Math.Sin(ia),
                boardCenter.Y + lx * Math.Sin(ia) + ly * Math.Cos(ia), currentBoard.Height + 0.07);
            var ironShape = new[] { IronPoint(-0.22, -0.13), IronPoint(0.20, -0.13), IronPoint(0.29, 0), IronPoint(0.20, 0.13), IronPoint(-0.22, 0.13) };
            Fill3D(g, ironShape, cx, cy, scale, 0, Color.FromArgb(215, 54, 91, 135), Color.FromArgb(28, 54, 83), 1.6f);
            PointF ironLabel = Project3D(IronPoint(0, 0), cx, cy, scale, 0);
            using (var f = new Font("Segoe UI", 7, FontStyle.Bold)) g.DrawString("УТЮГ", f, Brushes.White, ironLabel.X - 13, ironLabel.Y - 4);

            // Табличка с размерами в метрах.
            var legend = new List<(string text, Color color)>
            {
                ("Комната " + SizeText(currentRoom.Corners), Color.FromArgb(46, 80, 120)),
                ($"Доска {currentBoard.Length:0.00} × {currentBoard.Width:0.00} м, высота {currentBoard.Height:0.00} м", Color.FromArgb(39, 111, 174)),
            };
            if (currentGarment != null && currentGarment.Points.Count > 0)
                legend.Add(("Одежда " + SizeText(currentGarment.Points.Select(p => (Point2D)p.Position).ToList()), Color.FromArgb(25, 115, 91)));
            if (cordPath != null)
                legend.Add(($"Шнур {cordPath.Length:0.00} из {currentCord.Length:0.00} м", cordPath.Length <= currentCord.Length + 1e-8 ? Color.SaddleBrown : Color.Crimson));
            else
                legend.Add(("Шнуру некуда пройти", Color.Crimson));
            legend.Add(($"Утюг достаёт на {currentIron.Length:0.00} м", Color.FromArgb(28, 54, 83)));
            legend.Add(("1 клетка пола = 1 м", Color.SlateGray));
            using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            {
                float lh = 18, w = legend.Max(l => g.MeasureString(l.text, f).Width) + 20;
                using (var bg = new SolidBrush(Color.FromArgb(225, 255, 255, 255)))
                using (var border = new Pen(Color.FromArgb(210, 220, 232)))
                { g.FillRectangle(bg, 10, 10, w, legend.Count * lh + 12); g.DrawRectangle(border, 10, 10, w, legend.Count * lh + 12); }
                for (int i = 0; i < legend.Count; i++)
                    using (var br = new SolidBrush(legend[i].color))
                        g.DrawString(legend[i].text, f, br, 20, 16 + i * lh);
            }

            using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                g.DrawString("ЛКМ: камера  •  ПКМ: поворот одежды  •  колесо: масштаб", f, Brushes.SlateGray, 12, sceneView.Height - 25);
        }
    }
}
