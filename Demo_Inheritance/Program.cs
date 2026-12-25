namespace Demo_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Cat c1 = new Cat();

            c1.sound();
            c1.walk();

            Animal a1 = new Cat();
            a1.sound();
            a1.walk();

        }
        public class Animal
        {
            public virtual void sound()
            {
                Console.WriteLine("Animal sound");
            }

            public virtual void walk()
            {
                Console.WriteLine("Animal walks");
            }

        }



        public class Cat : Animal
        {
            public override void sound()
            {
                Console.WriteLine("Meow");
            }
            public override void walk()
            {
                Console.WriteLine("Cat Walk");
            }
        }
    }
}
