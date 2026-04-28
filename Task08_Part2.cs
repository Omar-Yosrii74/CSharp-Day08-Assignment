using System;
using System.Collections.Generic;

// ══════════════════════════════════════════════════════════
//  TASK 08 – PART 02  (Coding Section)
// ══════════════════════════════════════════════════════════

// ──────────────────────────────────────────────────────────
#region Shape Series – IShapeSeries, SquareSeries, CircleSeries
// ──────────────────────────────────────────────────────────

public interface IShapeSeries
{
    int CurrentShapeArea { get; set; }
    void GetNextArea();
    void ResetSeries();
}

public class SquareSeries : IShapeSeries
{
    private int _side = 0;
    public int CurrentShapeArea { get; set; } = 0;

    public void GetNextArea()
    {
        _side++;
        CurrentShapeArea = _side * _side;
    }

    public void ResetSeries()
    {
        _side = 0;
        CurrentShapeArea = 0;
    }
}

public class CircleSeries : IShapeSeries
{
    private int _radius = 0;
    public int CurrentShapeArea { get; set; } = 0;

    public void GetNextArea()
    {
        _radius++;
        CurrentShapeArea = (int)(Math.PI * _radius * _radius);
    }

    public void ResetSeries()
    {
        _radius = 0;
        CurrentShapeArea = 0;
    }
}

#endregion

// ──────────────────────────────────────────────────────────
#region Shape class with IComparable – Sort by Area
// ──────────────────────────────────────────────────────────

public class Shape : IComparable<Shape>
{
    public string Name { get; set; }
    public double Area { get; set; }

    public Shape(string name, double area)
    {
        Name = name;
        Area = area;
    }

    public int CompareTo(Shape other) => Area.CompareTo(other.Area);

    public override string ToString() => $"{Name,-12} Area = {Area:F2}";
}

#endregion

// ──────────────────────────────────────────────────────────
#region GeometricShape abstract class – Triangle & Rectangle
// ──────────────────────────────────────────────────────────

public abstract class GeometricShape
{
    public double Dimension1 { get; set; }
    public double Dimension2 { get; set; }

    protected GeometricShape(double d1, double d2)
    {
        Dimension1 = d1;
        Dimension2 = d2;
    }

    public abstract double CalculateArea();
    public abstract double Perimeter { get; }

    public override string ToString() =>
        $"{GetType().Name}: Area={CalculateArea():F2}, Perimeter={Perimeter:F2}";
}

public class Triangle : GeometricShape
{
    public Triangle(double @base, double height) : base(@base, height) { }

    public override double CalculateArea() => 0.5 * Dimension1 * Dimension2;

    // Perimeter approximation using right-triangle hypotenuse
    public override double Perimeter =>
        Dimension1 + Dimension2 + Math.Sqrt(Dimension1 * Dimension1 + Dimension2 * Dimension2);
}

public class RectangleShape : GeometricShape
{
    public RectangleShape(double length, double width) : base(length, width) { }

    public override double CalculateArea() => Dimension1 * Dimension2;

    public override double Perimeter => 2 * (Dimension1 + Dimension2);
}

#endregion

// ──────────────────────────────────────────────────────────
#region SelectionSort
// ──────────────────────────────────────────────────────────

public static class Sorter
{
    public static void SelectionSort(int[] numbers)
    {
        int n = numbers.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int minIdx = i;
            for (int j = i + 1; j < n; j++)
                if (numbers[j] < numbers[minIdx])
                    minIdx = j;

            int temp = numbers[minIdx];
            numbers[minIdx] = numbers[i];
            numbers[i] = temp;
        }
    }
}

#endregion

// ──────────────────────────────────────────────────────────
#region Factory Pattern – ShapeFactory
// ──────────────────────────────────────────────────────────

public static class ShapeFactory
{
    public static GeometricShape CreateShape(string shapeType, double dim1, double dim2)
    {
        switch (shapeType.ToLower())
        {
            case "rectangle": return new RectangleShape(dim1, dim2);
            case "triangle":  return new Triangle(dim1, dim2);
            default: throw new ArgumentException("Unknown shape type: " + shapeType);
        }
    }
}

#endregion

// ══════════════════════════════════════════════════════════
class Program
{
    // ── Helper: print ten shapes for any series ────────────
    static void PrintTenShapes(IShapeSeries series)
    {
        series.ResetSeries();
        for (int i = 1; i <= 10; i++)
        {
            series.GetNextArea();
            Console.WriteLine($"  Shape {i,2}: Area = {series.CurrentShapeArea}");
        }
    }

    static void Main()
    {
        // ── 1. Shape Series ────────────────────────────────
        Console.WriteLine("=== Square Series ===");
        PrintTenShapes(new SquareSeries());

        Console.WriteLine("\n=== Circle Series ===");
        PrintTenShapes(new CircleSeries());

        // ── 2. Sort Shapes by Area ─────────────────────────
        Console.WriteLine("\n=== Shapes Sorted by Area ===");
        Shape[] shapes =
        {
            new Shape("Square",    25.0),
            new Shape("Circle",    78.54),
            new Shape("Rectangle", 40.0),
            new Shape("Triangle",  15.0),
            new Shape("Circle",    12.57),
            new Shape("Square",     9.0)
        };

        Array.Sort(shapes);
        foreach (var s in shapes)
            Console.WriteLine("  " + s);

        // ── 3. GeometricShape Hierarchy ────────────────────
        Console.WriteLine("\n=== Geometric Shapes ===");
        GeometricShape[] geoShapes =
        {
            new RectangleShape(8, 5),
            new Triangle(6, 4),
            new RectangleShape(3, 3),
            new Triangle(10, 7)
        };

        foreach (var g in geoShapes)
            Console.WriteLine("  " + g);

        // ── 4. SelectionSort on shape areas ───────────────
        Console.WriteLine("\n=== SelectionSort on Shape Areas ===");
        int[] areas = new int[geoShapes.Length];
        for (int i = 0; i < geoShapes.Length; i++)
            areas[i] = (int)geoShapes[i].CalculateArea();

        Console.WriteLine("  Before: " + string.Join(", ", areas));
        Sorter.SelectionSort(areas);
        Console.WriteLine("  After:  " + string.Join(", ", areas));

        // ── 5. Factory Pattern ─────────────────────────────
        Console.WriteLine("\n=== Factory Pattern ===");
        string[] types  = { "rectangle", "triangle", "rectangle", "triangle" };
        double[] dims1  = { 10, 5, 7, 3 };
        double[] dims2  = { 4,  8, 7, 9 };

        for (int i = 0; i < types.Length; i++)
        {
            GeometricShape shape = ShapeFactory.CreateShape(types[i], dims1[i], dims2[i]);
            Console.WriteLine("  " + shape);
        }
    }
}
