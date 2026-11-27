using System;

namespace Lab32_Variant7
{
    public class Vector : IComparable<Vector>
    {
        public string LineColor { get; set; }
        public double X { get; set; }
        public double Y { get; set; }

        public Vector(string lineColor, double x, double y)
        {
            LineColor = lineColor;
            X = x;
            Y = y;
        }

        public double GetLength()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        public void IncreaseBySegment(double segment)
        {
            double length = GetLength();
            if (length == 0)
            {
                X += segment;
                return;
            }
            double scale = (length + segment) / length;
            X *= scale;
            Y *= scale;
        }

        public string GetInfo()
        {
            return $"Вектор [Колір: {LineColor}, Координати: ({X:F2}; {Y:F2}), Довжина: {GetLength():F2}]";
        }

        public int CompareTo(Vector? other)
        {
            if (other == null) return 1;
            return GetLength().CompareTo(other.GetLength());
        }
    }
}