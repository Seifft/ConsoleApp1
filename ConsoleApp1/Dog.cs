using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace OOP_Demo
{
    // Inheritance
    // Implements Interface + Overrides Virtual
    public sealed class Dog : Animal
    {
        // Using "base" to call parent constructor
        public Dog(string name, int age) : base(name, age)
        {
        }

        // Overriding parent method (Polymorphism)
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} says: Woof!");
        }

        // Using THIS keyword
        public void ShowInfo()
        {
            Console.WriteLine($"Dog -> Name: {this.Name}, Age: {this.Age}");
            base.ShowInfo(); // calling parent method
        }

    }
}
