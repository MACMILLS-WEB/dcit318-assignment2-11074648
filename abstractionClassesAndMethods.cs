using System;

namespace AbstractionClassesAndMethods
{
    // Abstract base class Shape
    public abstract class Shape
    {
        // Abstract method that must be implemented by derived classes
        public abstract double GetArea();

        // Virtual method that can be optionally overridden
        public virtual void DisplayInfo()
        {
            Console.WriteLine("Area: {0:F2}", GetArea());
        }
    }

    // Derived class Circle
    public class Circle : Shape
    {
        private double radius;

        public Circle(double radius)
        {
            this.radius = radius;
        }

        // Implementation of the abstract method GetArea
        public override double GetArea()
        {
            return Math.PI * radius * radius;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Circle with radius {0}:", radius);
            base.DisplayInfo();
        }
    }

    // Derived class Rectangle
    public class Rectangle : Shape
    {
        private double width;
        private double height;

        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }

        // Implementation of the abstract method GetArea
        public override double GetArea()
        {
            return width * height;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Rectangle with width {0} and height {1}:", width, height);
            base.DisplayInfo();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Abstract Classes and Methods Demo ===");

            // Create instances of Circle and Rectangle
            Circle circle = new Circle(5.0);
            Rectangle rectangle = new Rectangle(4.0, 6.0);

            // Display their areas
            Console.WriteLine("Shape Areas:");
            circle.DisplayInfo();
            rectangle.DisplayInfo();

            // Demonstrate polymorphism with abstract classes
            Console.WriteLine("\n=== Polymorphism with Abstract Classes ===");
            Shape[] shapes = { new Circle(3.0), new Rectangle(2.5, 4.0) };

            foreach (Shape shape in shapes)
            {
                shape.DisplayInfo();
                Console.WriteLine();
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}