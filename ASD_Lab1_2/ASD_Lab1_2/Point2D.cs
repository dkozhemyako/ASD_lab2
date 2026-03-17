using System;

public class Point2D
{
    private readonly double x;
    private readonly double y;

    public double X
    {
        get { return x; }
    }

    public double Y
    {
        get { return y; }
    }

    public Point2D(double xCoordinate, double yCoordinate)
    {
        x = xCoordinate;
        y = yCoordinate;
    }

    public static double DistanceBetween(Point2D firstPoint, Point2D secondPoint)
    {
        double deltaX = firstPoint.X - secondPoint.X;
        double deltaY = firstPoint.Y - secondPoint.Y;

        return Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
    }

    public override string ToString()
    {
        return "(" + X.ToString("0.###") + ", " + Y.ToString("0.###") + ")";
    }
}