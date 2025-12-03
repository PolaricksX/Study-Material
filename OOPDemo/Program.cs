using OOPDemo.Models;

namespace OOPDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Student student = new Student();
            
            student = new Student(12346);
            Student student2 = new Student(123,"Alex","Sall");
            Student student3 = new Student(123,"Alex","Sall", "CS");
            Student student1 = student;

            //student._id = 1;
            //student._grades[0] = 100;

            //double[] grades = new double[10];
            //grades[0] = 100;

            Student studentX = new Student()
            {
                FirstName = "Ben",
                LastName = "Dan",
                Address = "John Abbott College",
                Program = "CS",
                GPA = 3.5,
            };

            //Get 
            Console.WriteLine(student1.GetFirstName());
            Console.WriteLine(student1.FirstName);

            //Set
            student1.SetLastName("ABC");
            student1.LastName = "ABC"; 


        }
    }

    //Example in the program file
    class Class1
    {

    }
}
