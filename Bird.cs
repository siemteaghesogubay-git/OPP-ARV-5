using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP_ARV_5
{
    public class Bird : Animal

    {
        //särskild egenskap för Bird klassen//
        public bool CanFly { get; set; }
        public Bird()
        {
            Name = "Tweety";
            Age = 2;
            Color = "Yellow";
            Weight = 1;
            CanFly = true;


        }

        //särskild metod för Bird klassen//
        public void Fly()
        {
            if (CanFly)
            {
                Console.WriteLine($"{Name} is flying.");
            }
            else
            {
                Console.WriteLine($"{Name} cannot fly.");
            }
        }
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} chirps.");
        }
    }
}
