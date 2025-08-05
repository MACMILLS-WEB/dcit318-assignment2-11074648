using System;

namespace InheritanceAndMethodOverriding
{
    // Base class Animal
    public class Animal
    {
        // Virtual method that can be overridden by derived classes
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }

    // Derived class Dog
    public class Dog : Animal
    {
        // Override the MakeSound method
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }

    // Derived class Cat
    public class Cat : Animal
    {
        // Override the MakeSound method
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Inheritance and Method Overriding Demo ===");

            // Create instances of Animal, Dog, and Cat
            Animal animal = new Animal();
            Dog dog = new Dog();
            Cat cat = new Cat();

            // Call MakeSound method on each instance
            Console.WriteLine("Animal says:");
            animal.MakeSound();

            Console.WriteLine("Dog says:");
            dog.MakeSound();

            Console.WriteLine("Cat says:");
            cat.MakeSound();

            // Demonstrate polymorphism
            Console.WriteLine("\n=== Polymorphism Demo ===");
            Animal[] animals = { new Animal(), new Dog(), new Cat() };

            foreach (Animal a in animals)
            {
                a.MakeSound();
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}