using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp64
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pet pet = new Pet(1234, "Dino", "Labrador", "Male", true);
            Pet pet2 = new Dog(1234, "Dino", "Labrador", "Male", true, true, false);

            Console.WriteLine(pet);
            Console.WriteLine(pet2);
            Console.WriteLine("is-guard: " + ((Dog)pet2).IsGuard());

            Console.WriteLine("---------------------------------");

            Pet[] pets = new Pet[]
            {
            new Dog(1236, "Dino", "Labrador", "Male", true, true, true),
            new Dog(1237, "Rino", "Pincher", "Female", false, false, true),
            new Cat(1237, "Rino", "Siami", "Female", false, true),

            };

            for (int i = 0; i < pets.Length; i++)
            {
                Console.WriteLine(pets[i]);
            }

            Console.WriteLine("---------------------------------");

            for (int i = 0; i < pets.Length; i++)
            {
                if (pets[i] is Dog && ((Dog)pets[i]).IsGuard())
                    Console.WriteLine(pets[i]);
            }

            Console.WriteLine("---------------------------------");

            for (int i = 0; i < pets.Length; i++)
            {
                if (pets[i] is Cat && ((Cat)pets[i]).IsMehusan() == false)
                    Console.WriteLine(pets[i]);
            }
            Console.ReadLine();
        }
    }
}

