using System;

namespace OOP_Demo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Using constructor (default)
            Animal a1 = new Animal();

            // Using constructor (parameterized)
            Dog d1 = new Dog("Rex", 3);

            // Encapsulation (using properties)
            d1.Name = "Rocky";

            // Polymorphism (override)
            Animal a2 = new Dog("Bella", 2);
            a2.MakeSound();  // Calls Dog version

            // Static members
            Console.WriteLine("Animals created: " + Animal.Counter);

            // Using base keyword
            d1.ShowInfo();

           

            Console.ReadLine();
        }
    }
}
