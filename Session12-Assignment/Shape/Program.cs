namespace Shape
{
    internal class Program
    {
        
        public interface IShape
        {
            double Area { get; }
            void DisplayShapeInfo();
        }

        public interface ICircle : IShape { }

        public interface IRectangle : IShape { }

        public class Circle : ICircle
        {
            public double Radius { get; set; }

            public Circle(double radius)
            {
                Radius = radius;
            }

            public double Area => Math.PI * Radius * Radius;

            public void DisplayShapeInfo()
            {
                Console.WriteLine($"Circle with radius {Radius} has area: {Area:F2}");
            }
        }

        public class Rectangle : IRectangle
        {
            public double Width { get; set; }
            public double Height { get; set; }

            public Rectangle(double width, double height)
            {
                Width = width;
                Height = height;
            }

            public double Area => Width * Height;

            public void DisplayShapeInfo()
            {
                Console.WriteLine($"Rectangle {Width} x {Height} has area: {Area:F2}");
            }
        }

        static void Main(string[] args)
        {
            ICircle circle = new Circle(5);
            circle.DisplayShapeInfo();

            IRectangle rectangle = new Rectangle(4, 6);
            rectangle.DisplayShapeInfo();
        }
    }
}
