using System;
using System.Collections.Generic;
using System.Linq;

namespace YTYG
{
    public class Point2D
    {
        public double X { get; set; }
        public double Y { get; set; }
        public Point2D(double x, double y) { X = x; Y = y; }
        public double DistanceTo(Point2D other) =>
            Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2));
    }

    public sealed class Point3D : Point2D
    {
        public double Z { get; set; }
        public Point3D(double x, double y, double z) : base(x, y) { Z = z; }
        public double DistanceTo(Point3D other) =>
            Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2) + Math.Pow(Z - other.Z, 2));
    }

    public sealed class Room
    {
        public List<Point2D> Corners { get; }
        public Room(IEnumerable<Point2D> corners) { Corners = corners.ToList(); }
        public bool Contains(Point2D p)
        {
            bool inside = false;
            for (int i = 0, j = Corners.Count - 1; i < Corners.Count; j = i++)
            {
                var a = Corners[i]; var b = Corners[j];
                if (DistanceToSegment(p, a, b) < 1e-8) return true;
                if (((a.Y > p.Y) != (b.Y > p.Y)) &&
                    p.X < (b.X - a.X) * (p.Y - a.Y) / (b.Y - a.Y) + a.X) inside = !inside;
            }
            return inside;
        }
        public static double DistanceToSegment(Point2D p, Point2D a, Point2D b)
        {
            double dx = b.X - a.X, dy = b.Y - a.Y;
            double len = dx * dx + dy * dy;
            if (len < 1e-12) return p.DistanceTo(a);
            double t = Math.Max(0, Math.Min(1, ((p.X-a.X)*dx+(p.Y-a.Y)*dy)/len));
            return p.DistanceTo(new Point2D(a.X+t*dx, a.Y+t*dy));
        }
    }

    public sealed class Outlet
    {
        public string Name { get; set; }
        public Point3D Position { get; set; }
        public Outlet(string name, double x, double y, double height)
        { Name = name; Position = new Point3D(x, y, height); }
    }

    public sealed class Cord
    {
        public double Length { get; set; }
        public List<Outlet> Outlets { get; }
        public Cord(double length, IEnumerable<Outlet> outlets) { Length = length; Outlets = outlets.ToList(); }
        public bool CanReach(Point3D ironPosition) => Outlets.Any(o => o.Position.DistanceTo(ironPosition) <= Length + 1e-8);
    }

    public sealed class IroningBoard
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Height { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double Angle { get; set; }
        public IroningBoard(double x, double y, double height, double length, double width, double angle)
        { X=x; Y=y; Height=height; Length=length; Width=width; Angle=angle; }
        public Point2D ToLocal(Point2D p)
        {
            double a = -Angle * Math.PI / 180, dx=p.X-X, dy=p.Y-Y;
            return new Point2D(dx*Math.Cos(a)-dy*Math.Sin(a), dx*Math.Sin(a)+dy*Math.Cos(a));
        }
        public bool Contains(Point2D p)
        {
            var q=ToLocal(p);
            return Math.Abs(q.X)<=Length/2+1e-8 && Math.Abs(q.Y)<=Width/2+1e-8;
        }
        public Point3D PointAt(double localX, double localY) {
            double a=Angle*Math.PI/180;
            return new Point3D(X+localX*Math.Cos(a)-localY*Math.Sin(a),
                Y+localX*Math.Sin(a)+localY*Math.Cos(a), Height);
        }
        public IEnumerable<Point2D> GetCorners()
        {
            yield return PointAt(-Length/2,-Width/2);
            yield return PointAt(Length/2,-Width/2);
            yield return PointAt(Length/2,Width/2);
            yield return PointAt(-Length/2,Width/2);
        }
    }

    public sealed class Iron
    {
        public double Length { get; set; }
        public Iron(double length) { Length=length; }
        public bool CanReach(Point3D ironBase, Point3D target) => ironBase.DistanceTo(target) <= Length + 1e-8;
        public Point3D RotateOnCord(Point3D pivot, double angleDegrees)
        {
            double a=angleDegrees*Math.PI/180;
            return new Point3D(pivot.X+Length*Math.Cos(a), pivot.Y+Length*Math.Sin(a), pivot.Z);
        }
    }

    public sealed class GarmentPoint
    {
        public string Name { get; set; }
        public Point3D Position { get; set; }
        public GarmentPoint(string name, double x, double y, double z)
        { Name=name; Position=new Point3D(x,y,z); }
    }

    public sealed class Seam
    {
        public string FirstName { get; }
        public string SecondName { get; }
        public bool IsFolded { get; private set; }
        public Seam(string first, string second) { FirstName=first; SecondName=second; }
        public void Fold() { IsFolded=true; }
        public void Unfold() { IsFolded=false; }
    }

    public sealed class Garment
    {
        public List<GarmentPoint> Points { get; }
        public List<Seam> Seams { get; }
        public bool IsTurnedOver { get; private set; }
        public double Thickness { get; set; } = 0.02;
        public Garment(IEnumerable<GarmentPoint> points, IEnumerable<Seam> seams)
        { Points=points.ToList(); Seams=seams.ToList(); }
        public void TurnOver() { IsTurnedOver=!IsTurnedOver; }
        public void FoldAlongSeam(Seam seam)
        {
            var a=Points.FirstOrDefault(p=>p.Name.Equals(seam.FirstName,StringComparison.OrdinalIgnoreCase));
            var b=Points.FirstOrDefault(p=>p.Name.Equals(seam.SecondName,StringComparison.OrdinalIgnoreCase));
            if(a==null || b==null || a==b) throw new InvalidOperationException("Шов ссылается на несуществующие или одинаковые точки.");
            if(seam.IsFolded) return;
            foreach(var p in Points.Where(p=>p!=a && p!=b))
            {
                double dx=b.Position.X-a.Position.X, dy=b.Position.Y-a.Position.Y;
                double len=dx*dx+dy*dy;
                if(len<1e-12) throw new InvalidOperationException("Нельзя согнуть одежду по шву нулевой длины.");
                double t=((p.Position.X-a.Position.X)*dx+(p.Position.Y-a.Position.Y)*dy)/len;
                double px=a.Position.X+t*dx, py=a.Position.Y+t*dy;
                p.Position.X=2*px-p.Position.X; p.Position.Y=2*py-p.Position.Y;
            }
            seam.Fold();
        }
        public void UnfoldAlongSeam(Seam seam)
        {
            if(!seam.IsFolded) return;
            FoldAlongSeamInverse(seam);
            seam.Unfold();
        }
        private void FoldAlongSeamInverse(Seam seam)
        {
            var a=Points.First(p=>p.Name.Equals(seam.FirstName,StringComparison.OrdinalIgnoreCase));
            var b=Points.First(p=>p.Name.Equals(seam.SecondName,StringComparison.OrdinalIgnoreCase));
            double dx=b.Position.X-a.Position.X, dy=b.Position.Y-a.Position.Y, len=dx*dx+dy*dy;
            if(len<1e-12) throw new InvalidOperationException("Нельзя разогнуть одежду по шву нулевой длины.");
            foreach(var p in Points.Where(p=>p!=a && p!=b))
            {
                double t=((p.Position.X-a.Position.X)*dx+(p.Position.Y-a.Position.Y)*dy)/len;
                double px=a.Position.X+t*dx, py=a.Position.Y+t*dy;
                p.Position.X=2*px-p.Position.X; p.Position.Y=2*py-p.Position.Y;
            }
        }
    }

    public sealed class Furniture
    {
        public string Name { get; }
        public List<Point2D> Polygon { get; }
        public Furniture(string name, IEnumerable<Point2D> polygon) { Name=name; Polygon=polygon.ToList(); }
        public bool Contains(Point2D p) => new Room(Polygon).Contains(p);
    }

    public sealed class SimulationResult
    {
        public bool CanIron { get; set; }
        public List<string> Messages { get; } = new List<string>();
    }

    public sealed class IroningSimulation
    {
        public Room Room { get; }
        public Cord Cord { get; }
        public IroningBoard Board { get; }
        public Iron Iron { get; }
        public Garment Garment { get; }
        public List<Furniture> Furniture { get; }
        public IroningSimulation(Room room, Cord cord, IroningBoard board, Iron iron, Garment garment, IEnumerable<Furniture> furniture)
        { Room=room; Cord=cord; Board=board; Iron=iron; Garment=garment; Furniture=furniture.ToList(); }

        public void AddFurniture(Furniture furniture)
        {
            if(furniture == null) throw new ArgumentNullException(nameof(furniture));
            if(furniture.Polygon.Count < 3) throw new ArgumentException("У мебели должно быть не менее трёх углов.");
            Furniture.Add(furniture);
        }

        public bool CheckScenario() => Check().CanIron;

        public SimulationResult Check()
        {
            var result=new SimulationResult();
            if(Room.Corners.Count<3) { result.Messages.Add("В комнате должно быть не менее трёх углов."); return result; }
            if(Cord.Outlets.Count==0) { result.Messages.Add("Добавьте хотя бы одну розетку."); return result; }
            if(Garment.Points.Count==0) { result.Messages.Add("Добавьте точки одежды."); return result; }
            if(Board.Length<=0 || Board.Width<=0 || Iron.Length<0 || Cord.Length<0) { result.Messages.Add("Размеры доски, утюга и шнура заданы неверно."); return result; }
            foreach(var o in Cord.Outlets)
                if(!Room.Contains(o.Position)) result.Messages.Add("Розетка "+o.Name+" находится вне комнаты.");
            foreach(var p in Board.GetCorners())
                if(!Room.Contains(p)) result.Messages.Add("Гладильная доска выходит за границы комнаты.");
            foreach(var f in Furniture)
                if(f.Polygon.Count<3) result.Messages.Add("У мебели «"+f.Name+"» должно быть не менее трёх углов.");
            foreach(var p in Garment.Points)
                if(!Room.Contains(p.Position)) result.Messages.Add("Точка одежды "+p.Name+" находится вне комнаты.");
            if(result.Messages.Count>0) return result;

            // Положения утюга на доске, до которых дотягивается шнур в обход мебели.
            var router=new CordRouter(Room,Furniture);
            var ironSpots=new List<Point3D>();
            for(int ix=0;ix<=24;ix++)
            for(int iy=0;iy<=12;iy++)
            {
                var basePoint=Board.PointAt((ix/24.0-0.5)*Board.Length,(iy/12.0-0.5)*Board.Width);
                if(Furniture.Any(f=>f.Contains(basePoint))) continue;
                if(router.CanReach(Cord,basePoint)) ironSpots.Add(basePoint);
            }
            if(ironSpots.Count==0)
            {
                result.Messages.Add("Шнур не дотягивается до доски даже в обход мебели.");
                return result;
            }

            foreach(var p in Garment.Points)
            {
                if(Furniture.Any(f=>f.Contains(p.Position)))
                {
                    result.Messages.Add("Точка одежды "+p.Name+" пересекается с мебелью.");
                    continue;
                }
                for(int side=0;side<2;side++)
                {
                    // Утюг перемещается только по поверхности доски, по заранее найденным положениям.
                    var target=new Point3D(p.Position.X,p.Position.Y,p.Position.Z+(side==1?Garment.Thickness:0));
                    bool reachable=ironSpots.Any(s=>Iron.CanReach(s,target));
                    if(!reachable) result.Messages.Add("Точка "+p.Name+" недостижима с "+(side==0?"лицевой":"изнаночной")+" стороны.");
                }
            }
            result.CanIron=result.Messages.Count==0;
            if(result.CanIron) result.Messages.Add("Все точки одежды достижимы с гладильной доски. Проверены обе стороны (текущая сторона: "+(Garment.IsTurnedOver?"изнанка":"лицевая")+").");
            return result;
        }
    }
}