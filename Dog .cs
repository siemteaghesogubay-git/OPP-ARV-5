using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP_ARV_5
{
    public class Dog : Animal
    {


        public string Breed { get; set; }  //  Särskild egenskap för Dog klassen



        public Dog()
        {
            Name = "Buddy";
            Age = 0;
            Color = "Brown";
            Weight = 40;
            Sex = "Male";
            Legs = 4;
            Breed = "Labrador";
        }




        public void Fetch()
        {
            Console.WriteLine($"{Name} is fetching the ball.");
        }









        public override void MakeSound()
        {
            Console.WriteLine($"{Name} barks.");
        }
    }




    class Chihuahua : Dog
    {
        // Särskild egenskap för Chihuahua klassen

        public bool IsNervous { get; set; } = true;




        public Chihuahua()

        {



            Name = "Tiny";
            Age = 0;
            Color = "Tan";
            Weight = 5;
        }





        //särskild metod för Chihuahua klassen




        public void Shake()  // Ny metod
        {
            Console.WriteLine($"{Name} is shaking nervously.");
        }



        public override void MakeSound()
        {
            Console.WriteLine($"{Name} yaps.");
        }
    }
}
