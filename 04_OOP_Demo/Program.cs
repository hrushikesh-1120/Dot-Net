using System.Threading.Channels;
using static _04_OOP_Demo.Program;

namespace _04_OOP_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter choice : 1.MySQL 2.Oracle 3.MSSql\n");
                int choiceDB = Convert.ToInt32(Console.ReadLine());

                DatabaseFactory factory = new DatabaseFactory();
                IDataBase someDbObject = factory.GetSomeDatabase(choiceDB);

                Console.WriteLine("Enter operation : 1.Insert 2.Update 3.Delete\n");
                int choiceOP = Convert.ToInt32(Console.ReadLine());

                switch (choiceOP) {
                    case 1:
                        someDbObject.Insert();
                        break;
                    case 2:
                        someDbObject.Update();
                        break;
                    case 3:
                        someDbObject.Delete();
                        break;
                    default:
                        Console.WriteLine("Invalid Db operation choice");
                        break;

                } 

                        Console.WriteLine("\nDo you want to Continue ? Y/N :");
                        string contChoice = Console.ReadLine().ToLower();
                        if(contChoice == "n")
                        {
                            break;
                        }
            } 
        }

        public interface IDataBase
        {
            void Insert();
            void Update();
            void Delete();
                
        }
        public class DatabaseFactory {
            public IDataBase GetSomeDatabase(int op)
            {
                IDataBase obj = null;
                switch (op)
                {
                    case 1:
                        obj = new MySQL();
                        break;

                    case 2:
                        obj = new Oracle();
                        break;

                    case 3:
                        obj = new MSSql();
                        break;

                    default:
                        Console.WriteLine("Enter valid choice !!! ");
                        break;
                }
                return obj;
            }
        }




        public class MySQL : IDataBase
        {
            public void Insert()
            {
                Console.WriteLine("Insert to MySQL.");
            }
            public void Update()
            {
                Console.WriteLine("Update in MySQL.");
            }
            public void Delete()
            {
                Console.WriteLine("Delete from MySQL.");
            }

        }

        public class Oracle : IDataBase
        {
            public void Insert()
            {
                Console.WriteLine("Insert to Oracle.");
            }
            public void Update()
            {
                Console.WriteLine("Update in Oracle.");
            }
            public void Delete()
            {
                Console.WriteLine("Delete from Oracle.");
            }
        }
            public class MSSql : IDataBase
            {
                public void Insert()
                {
                    Console.WriteLine("Insert to MSSql.");
                }
                public void Update()
                {
                    Console.WriteLine("Update in MSSql.");
                }
                public void Delete()
                {
                    Console.WriteLine("Delete from MSSql.");
                }
            }
        }
    }
