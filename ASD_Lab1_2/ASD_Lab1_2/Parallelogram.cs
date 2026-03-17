using System;

public class Parallelogram
{
    private readonly Point2D vertexA;
    private readonly Point2D vertexB;
    private readonly Point2D vertexC;
    private readonly Point2D vertexD;

    public Point2D A { get { return vertexA; } }
    public Point2D B { get { return vertexB; } }
    public Point2D C { get { return vertexC; } }
    public Point2D D { get { return vertexD; } }

    public Parallelogram(Point2D a, Point2D b, Point2D c, Point2D d)
    {
        vertexA = a;
        vertexB = b;
        vertexC = c;
        vertexD = d;

        if (!IsValid())
            throw new ArgumentException("Invalid parallelogram (area is zero or vertices are incorrect).");
    }

    public double Area()
    {
        double vectorABx = vertexB.X - vertexA.X;
        double vectorABy = vertexB.Y - vertexA.Y;

        double vectorADx = vertexD.X - vertexA.X;
        double vectorADy = vertexD.Y - vertexA.Y;

        double crossProduct = vectorABx * vectorADy - vectorABy * vectorADx;
        double area = Math.Abs(crossProduct);

        return area;
    }

    public double Perimeter()
    {
        double sideAB = Point2D.DistanceBetween(vertexA, vertexB);
        double sideAD = Point2D.DistanceBetween(vertexA, vertexD);

        return 2 * (sideAB + sideAD);
    }

    private bool IsValid()
    {
        double area = Area();
        return area > 1e-9; //0.000000001
    }

    public override string ToString()
    {
        return "Parallelogram: A=" + vertexA + ", B=" + vertexB + ", C=" + vertexC + ", D=" + vertexD +
               ", P=" + Perimeter().ToString("0.###") + ", S=" + Area().ToString("0.###");
    }
}