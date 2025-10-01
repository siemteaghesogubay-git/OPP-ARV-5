using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP_ARV_5
{
  public class Animal
    {

        public string Name { get; set; }
        public int Age { get; set; }
        public string Color { get; set; }
        public double Weight { get; set; }
        public string Sex { get; set; }
        public int Legs { get; set; }







        // Konstruktor med defaultvärden//
        public Animal()
        {
            Name = "";
            Age = 0;
            Color = "";
            Weight = 0.0;
            Sex = "Unknown";
            Legs = 0;
        }




        // Gemensamma metoder//



        public void Eat()
        {
            Console.WriteLine($"{Name} is eating.");


        }



        public void Sleep()
        {
            Console.WriteLine($"{Name} is sleeping.");
        }



        public void Drink()
        {
            Console.WriteLine($"{Name} is drinking.");
        }




        public void Play()
        {
            Console.WriteLine($"{Name} is playing.");
        }



        // Metod som kan   ändras genom   overrideas i subklasser//
        public virtual void MakeSound()
        {
            Console.WriteLine($"{Name} makes a sound.");
        }
    }
}
