using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP_ARV_5
{
    internal class Cat: Animal

    {

        // Särskild egenskap för Cat klassen

        public bool IsIndoor { get; set; } = true;

        public Cat()
        {
            Name = "Kitty";
            Age = 8;
            Color = "White";
            Weight = 10;
            Sex = "Female";
            Legs = 4;
            IsIndoor = true;
        }




        //särskild metod för Cat klassen//

        public void Scratch()
        {
            Console.WriteLine($"{Name} is scratching.");
        }






        public override void MakeSound()
        {
            Console.WriteLine($"{Name} meows.");
        }
    }
}

