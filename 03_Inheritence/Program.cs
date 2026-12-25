namespace _03_Inheritence
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            baseClass b1 = new derivedClass();
            derivedClass b2 = new derivedClass();

            b1.Show();
            b1.Greet("Nishant");
            Console.WriteLine( );

            b2.Show();
            b2.Greet("Omkar");
            Console.WriteLine();

            b1.foo();
            b2.foo();


        }
        public class baseClass
        {
            public void Show()
            {
                Console.WriteLine("Show method from Base Class");
            }

            public virtual void Greet(string name)
            {
                Console.WriteLine($"Hello, you are {name}");
            }

            public virtual void foo()
            {
                Console.WriteLine("Foo from base.");
            }
        }

        public class derivedClass : baseClass
        {
            public new void Show()
            {
                Console.WriteLine("Show from Derived Class");
            }
            public override void Greet(string name)
            {
                Console.WriteLine($"Good morning {name}.");
            }
            public void foo()
            {
                Console.WriteLine("Foo from Derived.");
            }

        }
    }
}
