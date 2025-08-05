using System;

namespace Interfaces
{
    // Interface IMovable
    public interface IMovable
    {
        void Move();
    }

    // Additional interface to demonstrate multiple interface implementation
    public interface IStartable
    {
        void Start();
        void Stop();
    }

    // Class Car implementing IMovable and IStartable
    public class Car : IMovable, IStartable
    {
        private bool isRunning = false;

        public void Move()
        {
            if (isRunning)
            {
                Console.WriteLine("Car is moving");
            }
            else
            {
                Console.WriteLine("Car cannot move - engine is not running");
            }
        }

        public void Start()
        {
            isRunning = true;
            Console.WriteLine("Car engine started");
        }

        public void Stop()
        {
            isRunning = false;
            Console.WriteLine("Car engine stopped");
        }
    }

    // Class Bicycle implementing only IMovable
    public class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Bicycle is moving");
        }
    }

    // Additional class to demonstrate interface implementation
    public class Airplane : IMovable, IStartable
    {
        private bool isRunning = false;

        public void Move()
        {
            if (isRunning)
            {
                Console.WriteLine("Airplane is flying");
            }
            else
            {
                Console.WriteLine("Airplane cannot fly - engines are not running");
            }
        }

        public void Start()
        {
            isRunning = true;
            Console.WriteLine("Airplane engines started");
        }

        public void Stop()
        {
            isRunning = false;
            Console.WriteLine("Airplane engines stopped");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Interfaces Demo ===");

            // Create instances of Car and Bicycle
            Car car = new Car();
            Bicycle bicycle = new Bicycle();
            Airplane airplane = new Airplane();

            // Demonstrate Car functionality
            Console.WriteLine("Car Demo:");
            car.Move(); // Won't move initially
            car.Start();
            car.Move(); // Now it will move
            car.Stop();

            Console.WriteLine("\nBicycle Demo:");
            bicycle.Move();

            Console.WriteLine("\nAirplane Demo:");
            airplane.Move(); // Won't move initially
            airplane.Start();
            airplane.Move(); // Now it will move
            airplane.Stop();

            // Demonstrate polymorphism with interfaces
            Console.WriteLine("\n=== Interface Polymorphism Demo ===");
            IMovable[] movableObjects = { car, bicycle, airplane };

            Console.WriteLine("All movable objects:");
            foreach (IMovable obj in movableObjects)
            {
                obj.Move();
            }

            // Demonstrate multiple interface implementation
            Console.WriteLine("\n=== Multiple Interface Implementation Demo ===");
            IStartable[] startableObjects = { car, airplane };

            Console.WriteLine("Starting all engines:");
            foreach (IStartable obj in startableObjects)
            {
                obj.Start();
            }

            Console.WriteLine("\nMoving all objects after starting:");
            foreach (IMovable obj in movableObjects)
            {
                obj.Move();
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}