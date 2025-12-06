using System;
using System.Collections.Generic;
using System.Text;


namespace OOP_Demo
{
    // Abstraction (general idea of animals)
    public class Animal
    {
        // Static Member
        public static int Counter = 0;

        // Instance Members
        public string Name { get; set; }
        public int Age { get; set; }

        // Default Constructor
        public Animal()
        {
            Counter++;
        }

        // Parameterized Constructor
        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
            Counter++;
        }

        // Virtual Method (for overriding)
        public virtual void MakeSound()
        {
            Console.WriteLine("Animal makes sound");
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }

        
        ~Animal()
        {
            
        }
    }
}
