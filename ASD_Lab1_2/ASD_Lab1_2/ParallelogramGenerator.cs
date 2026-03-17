using System;

public class ParallelogramGenerator
{
    public Parallelogram CreateRandom(Random randomGenerator)
    {
        double minCoordinate = -50.0;
        double maxCoordinate = 50.0;

        int maxAttempts = 1000;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Point2D a = new Point2D(
                NextDouble(randomGenerator, minCoordinate, maxCoordinate),
                NextDouble(randomGenerator, minCoordinate, maxCoordinate)
            );

            double uX = NextDouble(randomGenerator, -20.0, 20.0);
            double uY = NextDouble(randomGenerator, -20.0, 20.0);

            double vX = NextDouble(randomGenerator, -20.0, 20.0);
            double vY = NextDouble(randomGenerator, -20.0, 20.0);

            double crossProduct = uX * vY - uY * vX;
            if (Math.Abs(crossProduct) <= 1e-9)
                continue;

            Point2D b = new Point2D(a.X + uX, a.Y + uY);
            Point2D d = new Point2D(a.X + vX, a.Y + vY);
            Point2D c = new Point2D(a.X + uX + vX, a.Y + uY + vY);

            return new Parallelogram(a, b, c, d);
        }

        throw new Exception("Failed to generate a valid parallelogram after many attempts.");
    }

    private double NextDouble(Random randomGenerator, double minValue, double maxValue)
    {
        return minValue + randomGenerator.NextDouble() * (maxValue - minValue);
    }
}