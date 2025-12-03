using StaticDemo.Models;
namespace StaticDemo
{
    //============================================================
    // Author: Aref Mourtada
    // Date: October 2025
    // Topic: Static in OOP
    // Description: 
    //   - Explore static members in non-static classes
    //   - Explore static classes
    //============================================================
    internal class Program
    {
        //Data members  //Program class variables
        static int GlobalClassDataMember;
        int GlobalInstanceDataMember;

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Static Cookie Factory");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");

            #region Static members in a class
            Console.WriteLine("Hello Static members in Non-Static Classes!\n");

            Console.WriteLine($"Lets start baking - count = {Cookie.GetCount()}");
            //Changing my cookie company settings :) using static Properties
            Cookie.Brand = "PIII - Section 1";
            Cookie.Shape = "Star";
            Console.WriteLine($"Band name: {Cookie.Brand}");
            //Constants are treated like Static members: accesses by class name
            Console.WriteLine($"This company was founded in {Cookie.YEAR}");

            Console.WriteLine($"Number of cookies baked so far: {Cookie.Count}");

            //creating some yummy cookies
            Console.WriteLine("Lets bake some cookies");
            Cookie aref = new Cookie(1, "Chocolate Chip");
            Cookie matthew = new Cookie(3, "Peanut butter");
            Cookie vasken = new Cookie(5, "Powdered SugarChocolate");
            Cookie Abdul = new Cookie(1, "Brownie");
            Cookie Elnara = new Cookie(1, "White Chocolate");


            //Display my cookies
            Console.WriteLine("Already created cookie objects: ");
            Console.WriteLine(aref);
            Console.WriteLine(matthew);
            Console.WriteLine(vasken);
            Console.WriteLine(Abdul);
            Console.WriteLine(Elnara);


            Console.WriteLine($"Number of cookies baked so far (before cooking instant ones): {Cookie.Count}");
            //Cookie._count = 0;  //made it private to avoid invalid state 
            //Cookie.Count = 0;  //Cannot set the count (has a private set)


            //Bake some new cookies
            //Create a cookie object inside a method. Cookie object will not be returned (no pointer to it)
            BakeANewCookie("Felipe");
            BakeANewCookie("Carlos");
            BakeANewCookie("Anne");
            BakeANewCookie("Justin");
            Console.WriteLine($"Number of cookies baked so far (after baking instant ones): {Cookie.Count}");

            System.GC.Collect();
            System.GC.WaitForPendingFinalizers();

            // Force the garbage collector to look for objects that need to be released from memory
            System.GC.Collect();
            //Thread.Sleep(10000); //we can put the thread to sleep, but we can wait for the garbage collector
            System.GC.WaitForPendingFinalizers();

            Console.WriteLine($"Final count of cookies after calling garbage collector = {Cookie.Count}");
            
            //To access instance data\method members in a static method, pass an instance
            Cookie.StaticMethodToAccessInstanceMembers(aref);
            #endregion

            #region Part 2: static classes
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("Static classes: all members are static and are accessed by class name only\n");
            //We cannot create an object of a static class.
            //BakingCalculator bc = new BakingCalculator();

            Console.WriteLine("Hello Static Classes!");
            
            Console.WriteLine(BakingCalculator.BAKING_TIME);
            Console.WriteLine(BakingCalculator.MeasuringUnit);

            BakingCalculator.SugarConversionRate = 0.9;

            Console.WriteLine($"10 grams of sugar = {BakingCalculator.GramsToTeaspoons(10)} spoons");

            //Built-in Static Classes: Console, Math, File.. and many other
            //Console c = new Console(); //Will give an error.
            //Always use the class name to access member of static classes. Examples:
            double number = Math.Floor(123.456);
            File.Exists("FileName.txt");

            #endregion

            #region Part 3: Program Class
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("Explore static in the Program class.\n" +
                "Main is static and can only access static members.\n" +
                "That is why you have been creating static methods and variables in PI & PII\n");
            //Program static members
            Program.GlobalClassDataMember = 10;    //Program has access to golbalVariable 
            GlobalClassDataMember = 100;

            Program.BakeANewCookie("Alex"); //or
            BakeANewCookie("Alex");

            ProgramClassMethod();
            Program.ProgramClassMethod();

            //Main is static, so we can call it
            //Program.Main(args); //do not want to call it so the stack will not over flow

            //Cannot call none static members 
            //ProgramInstanceMethod();
            //GlobalInstanceDataMember = 10;

            //Any member not marked as static require an instance:
            Program p = new Program(); //you can create an object of the program class if needed.
            p.GlobalInstanceDataMember = 10; //p has access to instanceVariable only 
            p.ProgramInstanceMethod(); //InstanceMethod

            
            #endregion
        }

        /// <summary>
        /// A method to demonstrate an object created and then release from the HEAP
        /// </summary>
        /// <param name="name">name of the student getting the new cookie :)</param>

        private static void BakeANewCookie(string name)
        {
            Cookie cookie = new Cookie(1, "Chocolate Chip");
            Console.WriteLine($"Baking a new cookie for {name} - {cookie}");
            Console.WriteLine($"Count for the cooking in the instant base method is {Cookie.Count}");
        }

        static void ProgramClassMethod()
        {
            Console.WriteLine("This method is owned the class");
        }

        void ProgramInstanceMethod()
        {
            Console.WriteLine("this method is owned by the instance");
        }
    }
}
