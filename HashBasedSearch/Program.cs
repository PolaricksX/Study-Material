namespace HashBasedSearch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Hash Based Structures!");
            Console.WriteLine("*****************************************");
            Console.WriteLine("Example: Course Registration - HashSet\n");

            /*  Example of HashSet:
             *  
             *  HashSet is data structure that can only have unique items
             *  
             *  Scenario: You were asked to track the list of courses registered by each student.
             *  The student can be registered in any course only once. The student should not be able to register twice. 
             */

            //HashSet is an ideal structure to track the register courses (unique courses)
            //Note that a HashSet is generic like a list: define type on declaration. 
            HashSet<string> coursesRegistered = new HashSet<string>();

            //Lets register PIII course: using the Add method in HashSet call.
            coursesRegistered.Add("4203P6");

            //Add returns true\false to indicate if the item is added to the HashSet
            //Using a turnery operator, lets see the output to register another course
            Console.WriteLine("Try to register: 4205P6");
            Console.WriteLine($"4205P6 is {(coursesRegistered.Add("4205P6") ? "" : "not")} registered to the student");
            //Let test registering it again...
            Console.WriteLine($"4205P6 is {(coursesRegistered.Add("4205P6") ? "" : "not")} registered to the student");

            //Adding several other courses
            coursesRegistered.Add("4201P6");
            coursesRegistered.Add("4202T3");
            coursesRegistered.Add("4201T4");
            coursesRegistered.Add("4202P6");
            coursesRegistered.Add("4203D5");


            //Check all course you registered in 
            //NOTE: a HashSet can not guarantee the order of items added
            Console.WriteLine("*****************************************");
            Console.WriteLine("Hello student :). You are registered in the following courses: ");
            foreach (string course in coursesRegistered)
                Console.WriteLine(course);

            //Search for a course in the HashSet
            Console.WriteLine("\nAm I registered in 4205P6???");
            //using Contains method
            if (coursesRegistered.Contains("4205P6"))
                Console.WriteLine("You are registered in 4205P6");
            else
                Console.WriteLine("You are not registered in 4205P6");
            //The same using turnery operators
            Console.WriteLine($"You are {(coursesRegistered.Contains("4205P6") ? "" : "not")} registered in 4205P6");


            /*  Dictionary:
             *  
             *  Dictionary is data structure that contains items in pairs of Key,Value
             *  Keys must be unique
             *  
             *  Example 1:
             *  Scenario: You were asked to track student of year. The college informs you that you can have 1 student 
             *  per year. 
             *  This an ideal example to use Dictionary:
             *  Each year there could be one student awarded the student of year, so the year needs to be unique.
             *  A student can the student of year in different year.
             *  
             *  The key would the year (year has one entry)
             *  The value will be the student name. 
             *  
             */
            Console.WriteLine("*****************************************");
            Console.WriteLine("Example 1: Student of the Year\n");
            Dictionary<int, string> studentOfTheYear = new Dictionary<int, string>();

            //Filling my dictionary
            studentOfTheYear.Add(2020, "Ken Adams");
            studentOfTheYear.Add(2021, "Sally Booman");
            studentOfTheYear.Add(2022, "Adam Thomas");
            studentOfTheYear.Add(2023, "Ben Stanley");
            studentOfTheYear.Add(2024, "May Heaven");
            //Key must be unique
            //studentOfTheYear.Add(2024, "Tom Jerry"); //will throw an exception

            //How to be safe when adding to a dictionary
            //  1. Using the ContainKey
            if (!studentOfTheYear.ContainsKey(2024))
                studentOfTheYear.Add(2024, "Tom Jerry");
            //  2. Or by using TryAdd
            studentOfTheYear.TryAdd(2024, "Tom Jerry");

            //Accessing Data in a dictionary

            //Searching: find my value
            Console.WriteLine($"Student of 2024 is {studentOfTheYear[2024]}");
            //
            //Console.WriteLine($"Student of 2025 is {studentOfTheYear[2025]}"); // will throw an exception

            //to be safe us ContainKey
            if (studentOfTheYear.ContainsKey(2025))
            {
                Console.WriteLine($"Student of 2025 is {studentOfTheYear[2025]}");
            }

            //Or use TryGet
            string output;
            Console.WriteLine($"Student of 2024 {(studentOfTheYear.TryGetValue(2024, out output) ? output : "key not found")}");
            Console.WriteLine($"Student of 2025 {(studentOfTheYear.TryGetValue(2025, out output) ? output : "key not found")}");

            //Accessing all keys in a dictionary
            foreach (int key in studentOfTheYear.Keys)
            {
                Console.WriteLine($"Student of year {key} is {studentOfTheYear[key]}");
            }
            //getting all key and value
            foreach (KeyValuePair<int, string> student in studentOfTheYear)
            {
                Console.WriteLine(student);
            }

            Console.WriteLine("*****************************************");
            Console.WriteLine("Example 2: Students and Grades\n");
            /*  Example 2:
             *  Scenario: You were asked to track each student and their grades.
             *  
             *  Using a dictionary is ideal at the students should be unique. 
             *  The grades will be the values
             *  
             */
            Dictionary<string, List<double>> studentGrades = new Dictionary<string, List<double>>();

            studentGrades.Add("Adam", new List<double> { 95.5, 88.5, 89, 100 });
            studentGrades.Add("Dan", new List<double> { 60, 55.5, 22.5, 0 });
            studentGrades.Add("Rana", new List<double> { 75, 99, 88, 77, 45 });
            studentGrades.Add("Sally", new List<double> { 87, 78, 88, 73, 99 });


            //Access the students and their grades.
            foreach (var (key, value) in studentGrades)
            {
                Console.WriteLine($"Student name: {key}");
                foreach (double grade in value)
                {
                    Console.WriteLine($"\t{grade}");
                }
            }
        }
    }
}
