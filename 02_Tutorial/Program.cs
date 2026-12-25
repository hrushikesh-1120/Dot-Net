using _02_Tutorial.Logics;

namespace _02_Tutorial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Emp obj = new Emp();

            int sum = obj.add(25, 5);
            int sub = obj.sub(25, 5);
            int mul = obj.mul(25, 5);

            Console.WriteLine($"Sum of two numbers is {sum}");
            Console.WriteLine($"Diff of two numbers is {sub}");
            Console.WriteLine($"Prod of two numbers is {mul}");
        }
    }
}
