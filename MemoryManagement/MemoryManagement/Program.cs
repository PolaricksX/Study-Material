namespace MemoryManagement
{
    //============================================================
    // Author: Aref Mourtada
    // Date: October 2025
    // Topic: Memory Management
    // Description: 
    //   App that demo memory usage in the run time stack and HEAP.
    //============================================================
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaring and Using Value Types
            int count;
            count = 10; //count cannot be used until a value is assigned to it.
            count++;
            int count2 = count; //copies the value of count to count2 in the run time stack

            //Create object without assignment
            new Employee();
            new Employee(20);
            Console.WriteLine(new Employee(100).Address.PostalCode);
            //Random r = new Random();
            int randomNumber = new Random().Next();

            //Create object with assignment
            Employee foo;
            //Initialize:
            //foo = null;
            foo = new Employee(10);
            foo.Salary = 10000;
            //Update address (object inside a class: pointer to an object from another object)
            foo.Address.StreetName = "St. Anne";
            foo.Address.PostalCode = "H8H1T1";

            Employee bundy = foo;//pointer to foo
            bundy.Salary = 2000;
            Employee tata = foo; //another pointer to foo
            tata.Salary = 100;
            tata = new Employee(123); //creating a new object and tata is pointing to it.
            tata = null; //removing pointer to the object created in the line above (the object will be cleaned by the garbage collector)
            bundy = null;

            //Examine how reference type variable behave
            Console.WriteLine($"\nFoo salary: {foo.Salary:C}");
            Promote(foo);
            Console.WriteLine($"Foo promoted salary: {foo.Salary:C}");
            

            //Examine how value type variable behave 
            Employee baz = new Employee(500);
            Console.WriteLine($"\nbaz salary: {baz.Salary:C}");
            Promote(baz.Salary);
            Console.WriteLine($"baz promoted salary: {baz.Salary:C}");

            //Examine how reference type variable behave (change of the reference in the function)
            Employee bar = new Employee(1234);
            Console.WriteLine($"\nbar salary: {bar.Salary:C}");
            PromoteV2(bar);
            Console.WriteLine($"bar promoted(V2) salary: {bar.Salary:C}");

            //Examine how value type variable behave with and without the use of "ref" & "out" keywords
            double localVariable = 500;
            Promote(localVariable);
            Console.WriteLine($"\nlocalVariable: {localVariable}");
            //Using value types as reference types
            Promote(ref localVariable);
            Console.WriteLine($"Reference localVariable: {localVariable}");
            //Promote(ref foo.Salary); //cannot pass data saved on heap using ref or out

            Console.WriteLine($"\nbar salary: {bar.Salary:C}");
            Promote(ref bar);
            Console.WriteLine("bar promoted(ref) Salary: " + bar.Salary.ToString("c"));


            //Strings are immutable: when changed a new reference is created. 
            //String will behave like value type variable even they are not.
            string name = "Alex";
            //string name = new string( "Alex");
            name = "Adam";
            //name = new string("Adam");
            name += " Ben";
            /* name = new string(name + " Ben");
             */
            name = "Alex";
            
            Console.WriteLine("\nname before: " + name);
            ChangeName(name);
            Console.WriteLine("name after: " + name);

            Console.WriteLine("\nname before (ref): " + name);
            ChangeName(ref name);
            Console.WriteLine("name after (ref): " + name);

            name = "Alex";
            string name2 = name;
            Console.WriteLine("\nname before: " + name);
            Console.WriteLine("name2 before: " + name2);
            name2 = "ben";
            Console.WriteLine("name after: " + name);
            Console.WriteLine("name2 after: " + name2);

            ref string name3 = ref name;      

            Console.WriteLine("\nname (before): " + name);
            Console.WriteLine("name3 (before): " + name3);
            name3 = "Ben";
            Console.WriteLine("name (after): " + name);
            Console.WriteLine("name3 (after): " + name3);
        }

        //Function to examine how reference type variable behave
        static void Promote(Employee e)
        {
            int increment = 100; //function local variable
            e.Salary += increment;
        }

        //Function to examine how value type variable behave
        static void Promote(double salary)
        {
            salary += 100;
        }

        //Function to examine how value type variable behave using the ref keyword
        static void Promote(ref double salary)
        {
            salary += 100;
        }

        static void Promote(ref Employee e)
        {
            e = new Employee(100000);
            e.Salary += 100;
        }

        //Function to examine how reference type variable behave when re-initialized in the function. 
        static void PromoteV2(Employee e)
        {
            e = new Employee(); //changing the pointer for the passed object.
            e.Salary += 100;
        }

        //Function to examine how a string variable behave
        static void ChangeName(string xyz)
        {
            Console.WriteLine($"Received Name: {xyz}");
            xyz = "new name";
            Console.WriteLine($"New Name in ChangeName method: {xyz}");
        }

        //Function to examine how a string variable behave using ref
        static void ChangeName(ref string xyz)
        {
            Console.WriteLine($"Received Name: {xyz}");
            xyz = "new name";
            Console.WriteLine($"New Name in ChangeName(ref) method: {xyz}");
        }
    }

    
}