//Note the use of a namespace
using Interfaces_Demo.Interfaces;
using Interfaces_Demo.Models;

namespace Interfaces_Demo
{
    internal class GeometryApp
    {
        private const int SIZE = 20;
        private Point2D[] points;
        private Line[] lines;
        private Square[] squares;

        private Random random;

        public GeometryApp()
        {
            points = new Point2D[SIZE];
            lines = new Line[SIZE];
            squares = new Square[SIZE];
            random = new Random();
        }

        /* Requirements:
             * Points: Find the average distance from center, furthest point, its index and object.
             * Lines: Find the average length of a line, longest line, its index and object.
             * Squares: Find the average area of square, largest area, its index and object.
             */
        public void ProcessPoints()
        {
            // fill with random points
            for (int i = 0; i < SIZE; i++)
                points[i] = new Point2D(random.Next(200) - 100, random.Next(200) - 100);

            //Average distance from origin
            Console.WriteLine($"Average distance from origin = {CalculateAverage(points):0.00}");

            //Maximum distance from origin
            Console.WriteLine($"Maximum distance from origin = {FindMax(points):0.00}");
            //Index of point with max distance from origin
            int maxPointDisatnceIndex = FindMaxIndex( points );
            Console.WriteLine($"point with max distance from origin: " +
                $"x= {points[maxPointDisatnceIndex].X} - y = {points[maxPointDisatnceIndex].Y}");
            //Point with max distance from origin (object)
            Point2D maxPoint = FindMaxObject(points) as Point2D;
            if( maxPoint != null )
            {
                Console.WriteLine($"Point with max distance = {maxPoint.X},{maxPoint.Y}");
            }
            //Get All Values (in a string format)
        }



        public void ProcessSquares()
        {
            // fill with random squares
            for (int i = 0; i < SIZE; i++)
                squares[i] = new Square(random.Next(200));

            //Average areas of squares
            Console.WriteLine($"Average areas of squares = {CalculateAverage(squares):0.00}");
            //Maximum square area

            //Index maximum square area

            //maximum square area (object)
            Square maxSquare = FindMaxObject(points) as Square;
            if( maxSquare != null )
            {
                Console.WriteLine($"maximum square area (object) - Side={maxSquare.Side},Area={maxSquare.Area()}");
            }
            else
            {
                Console.WriteLine("maxSqaure was not a square object");
            }

            //Get All Values (in a string format)
        }

        public void ProcessLines()
        {
            //...
        }

        public double CalculateAverage(INumeric[] shapes)
        {
            if (shapes.Length == 0)
                throw new ArgumentException("Cannot compute average for an empty array");

            double sum = 0.0;
            foreach (INumeric value in shapes)
            {
                sum += value.GetDoubleValue();
            }

            return sum / points.Length;
        }

        public double FindMax(INumeric[] shapes)
        {
            if (shapes.Length == 0)
                throw new ArgumentException("Cannot compute average for an empty array");

            double max = shapes[0].GetDoubleValue();
            foreach (INumeric value in shapes)
            {
                if(value.GetDoubleValue() > max)
                    max = value.GetDoubleValue();
            }

            return max;
        }
        public int FindMaxIndex(INumeric[] shapes)
        {
            if (shapes.Length == 0)
                throw new ArgumentException("Cannot compute average for an empty array");

            double max = shapes[0].GetDoubleValue();
            int index = 0;
            for (int i = 0; i < shapes.Length; i++)
            {
                if (shapes[i].GetDoubleValue() > max)
                {
                    max = shapes[i].GetDoubleValue();
                    index = i;
                }
            }

            return index;
        }

        public INumeric FindMaxObject(INumeric[] shapes)
        {
            if (shapes.Length == 0)
                throw new ArgumentException("Cannot compute average for an empty array");

            INumeric max = shapes[0];
            foreach (INumeric value in shapes)
            {
                if (value.GetDoubleValue() > max.GetDoubleValue())
                    max = value;
            }

            return max;
        }
    }
}
/*
 public double CalculateAveragePointDistanceFromCenter()
        {
            if (points.Length == 0)
                throw new ArgumentException("Cannot compute average for an empty array");

            double sum = 0.0;
            foreach (Point2D value in points)
            {
                sum += value.Distance();
            }

            return sum / points.Length;
        }
*/
