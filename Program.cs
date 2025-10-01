namespace OPP_ARV_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Här ropar jag på metoden makesound från alla tre barnklasserna//



            //Dog klassen//
            Dog dog = new Dog();
            dog.MakeSound();

            //chihuahua klassen//



            Chihuahua chihuahua = new Chihuahua();
            chihuahua.MakeSound();

            //Cat klassen//



            Cat cat = new Cat();
            cat.MakeSound();


            //Bird klassen//




            Bird bird = new Bird();
            bird.MakeSound();

        }
    }
}
