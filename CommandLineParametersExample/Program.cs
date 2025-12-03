namespace CommandLineParametersExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Args!");

            //Console.WriteLine($"Args array size = {args.Length}");

            //for (int i = 0; i < args.Length; i++)
            //{
            //    Console.WriteLine($"args_index:{i} - args_value: {args[i]} ");
            //}

            //return;

            /* Use of args
             * args empty >> ask user
             * args == 1 >> run command based on choice
             * args > 1 > error message
             * 
             */

            if (args.Length > 1 )
            {
                Console.WriteLine("Program only accept 1 argument 1 or 2");
                return;
            }

            string choice = string.Empty;

            //No args
            if(args.Length == 0)
            {
                Console.WriteLine(">>> Choose option 1 or option 2 from the menu <<<<<");
                choice = Console.ReadLine();
            }
            else
            {
                choice = args[0];
            }



            if (choice == "1")
            {
                DoTask1();
            }
            else if (choice == "2")
            {
                DoTask2();
            }
            else
            {
                Console.WriteLine("Error: Menu has only option 1 or 2");
            }
        }

        static void DoTask1()
        {
            Console.WriteLine("Execution task 1 ..... ");
        }

        static void DoTask2()
        {
            Console.WriteLine("Execution task 2 ..... ");
        }
    }
}
