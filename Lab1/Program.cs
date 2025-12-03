using System.Diagnostics;

namespace Lab1
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Lab 1 - PIII");

            /* Test Datasets:
             * Use the following test datasets to call the methods you will create in the lab:
             */

            string[] testDataSet1_messages = { };
            string[] testDataSet2_messages = { "Alpha", "Romeo", "Echo", "Fox" };

            string[] testDataSet1_names = { "Alex", "Bella", "Daniela" };
            int[] testDataSet1_IDs = { 1111, 2222, 3333 };

            string[] testDataSet2_names = { "Sally", "Anita", "Adam", "Roger", "Ian" };
            int[] testDataSet2_IDs = { 1234, 5678, 4321, 5555 };

            string[] testDataSet3_names = { "Sam", "Bell", "Rose" };
            int[] testDataSet_number = { 1, 2, 2, 3, 4, 4, 5 };

            //2D Array
            int[,] array2dEmpty = new int[3, 2]; //3 rows and 2 columns
            int[,] array2dFilled =
                {
                    {1, 2},
                    {3, 4},
                    {5, 6}
                };

            int testData_baseNumber = 30;
            int testData_power1 = 100;
            int testData_power2 = 1000000000;

            //Test the created methods
            try
            {
                //1.A
                LogMessagesV1(testDataSet1_messages); //Will this work in your code
                LogMessagesV1(testDataSet2_messages);
                //1.B
                LogMessagesV2(testDataSet1_messages); //Will this work in your code
                LogMessagesV2(testDataSet2_messages);
                //1.C - 1.D - 1.E
                PrintArrayV1(testDataSet1_names);
                PrintArrayV2(testDataSet1_names);
                PrintArrayV3(testDataSet1_names);
                //1.F
                PrintReport(testDataSet1_names, testDataSet1_IDs);
                PrintReport(testDataSet2_names, testDataSet2_IDs); //Names and ID do not have the same size.
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exercise 1 Failed: {ex.Message}");
                //throw; //NEVER throw an exception in MAIN
            }

            try
            {
                //2.A
                PrintAllFullNames(testDataSet1_names);
                //2.B
                Console.WriteLine($"Calculate2DSum(array2dEmpty) = {Calculate2DSum(array2dEmpty)}");
                Console.WriteLine($"Calculate2DSum(array2dFilled) = {Calculate2DSum(array2dFilled)}");
                //2.C
                Console.WriteLine($"CountTriplets(3) = {CountTriplets(3)}"); //Output should be 27                 
                //2.D
                //int uniqueCount = CalculateUniqueCount(new int[] { 1, 5, 1, 5, 5, 2, 5, 3, 1, 3, 4 });
                //Console.Write("The number of unique elements is: {0} \n", uniqueCount);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exercise 2 Failed: {ex.Message}");
                //throw; //NEVER throw an exception in MAIN
            }


            //Exercise 3
            try
            {
                

                /* TEST Stopwatch with Exercise 3 
                 */
                int number = 30;
                int power = 10000;
                double value1;
                double value;

                //Call garbage collector to before starting the method to avoid it being called within
                System.GC.Collect();
                //Create and Start timer 
                Stopwatch timer = Stopwatch.StartNew();
                /* Note: To examine class methods, press on Ctrl button then hover mouse over class name, a link will be 
                 * provided, click on it to go the definition page.
                 */

                //Call function
                value1 = CalculatePower(number, power);
                //Stop timer
                timer.Stop();
                //Display time
                Console.WriteLine($"Power V1 output is {value1}.");
                Console.WriteLine($"Power V1 run time is: {timer.Elapsed}, Milliseconds # {timer.ElapsedMilliseconds} ");


                //or restart from 0 to test the second version
                timer.Restart();

                value = CalculatePowerBuiltIn(number, power);
                timer.Stop();
                Console.WriteLine($"Power V2 output is {value}.");
                Console.WriteLine($"Power V2 run time is: {timer.Elapsed}, Milliseconds # {timer.ElapsedMilliseconds} ");


                /* Additional functionalities for a Stopwatch object  */
                //Reset timer to 0
                //timer.Reset();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exercise 3 Failed: {ex.Message}");
                //throw; //NEVER throw an exception in MAIN
            }
        }

        //Use the following template to note your efficiency of the created methods

        /** Exercise# TEMPLATE
         * 1- Operations # ?
         * 2- O(?)
         * 3- Best case:  ?
         *    Worst case: ?
         */

        #region EXAMPLES of Efficiency Analysis to help you
        /** Exercise# sum_of_squares
         * 1- Operations # n+2
         * 2- O(n)
         * 3- Best case:  Not Applicable
         *    Worst case: NA
         */

        static int SumOfSquares(int n)
        {
            int total = 0;
            for (int i = 1; i <= n; i++)
                total += i * i;
            return total;
        }

        /** Exercise# CalculateValue 
         * 1- Operations # 2n+4
         * 2- O(n)
         * 3- Best case:  O(1) when the passed value of n = -10 (loop will not run at all)
         *    Worst case: O(n) when the loop will run depending on the value of n
         */

        static int CalculateValue(int n)
        {
            if (n == -10)
                return 0;

            int value = 1;
            int count = 0;
            while (value < 1000000)
            {
                value *= n;
                count++;
            }
            return count;
        }

        /** Exercise# sum_of_squares2 - CODE FROM SLIDES
         * 1- Operations # 1
         * 2- O(1)
         * 3- Best case:  Not Applicable
         *    Worst case: NA
         */

        static int SumOfSquares2(int n)
        {
            return (n * (n + 1) * (2 * n + 1)) / 6;
        }

        #endregion

        #region Exercise 1

        /** Exercise# 1.A
        * 1- Operations # 1
        * 2- O(1)
        * 3- Best case:  Not Applicable
        *    Worst case: NA
        */
        //public static void LogMessagesV1(string[] messages)
        //{
        //    Console.WriteLine(messages[0]); // 1 operation
        //}

        //Enhanced Version (Operations = 2 , O(1))
        public static void LogMessagesV1(string[] messages)
        {
            if (messages.Length < 1) //1 +
                throw new Exception("Exercise 1.A: array is empty");

            Console.WriteLine(messages[0]); //1
        }
        /** Exercise# 1.B
        * 1- Ops# 1+1+1 = 3 
        * 2- O(1)
        * 3- NA / Best: length < 2 | Worst: length 2 or more
        */
        public static void LogMessagesV2(string[] messages)
        {
            if (messages.Length < 2) // 1 +
                throw new Exception("Exercise 1.2: array does not have 2 items");

            Console.WriteLine(messages[0]); // 1 + 
            Console.WriteLine(messages[1]); // 1 
        }

        /** Exercise# 1.C
         * 1- Ops # n*1 = n
         * 2- O(n)
         * 3- NA
         */
        public static void PrintArrayV1(string[] names)
        {
            for (int i = 0; i < names.Length; i++) //n* 
            {
                Console.WriteLine(names[i]); //1
            }
        }

        /** Exercise# 1.D
         * 1- Ops # 1 + (n*1) + 1 = n + 2
         * 2- O(n)
         * 3- NA 
         */
        public static void PrintArrayV2(string[] names)
        {
            Console.WriteLine("*** START ***"); //1 + 

            for (int i = 0; i < names.Length; i++) //n * 
            {
                Console.WriteLine(names[i]); // 1
            }

            Console.WriteLine("*** END ***"); //1
        }

        /** Exercise# 1.E
         * 1- Ops # n + n = 2n 
         * 2- O(n)
         * 3- NA
         */
        public static void PrintArrayV3(string[] names)
        {
            for (int i = 0; i < names.Length; i++) //n * 1
            {
                Console.WriteLine(names[i]); //Printing names
            }

            for (int i = 0; i < names.Length; i++) //n * 1
            {
                Console.WriteLine(names[i].Length); //Printing length of each name
            }
        }

        /** Exercise# 1.F
         * 1- Ops # n + m + 1 (both are linear)
         * 2- O(n) n refers to the larger size array
         * 3- NA
         */
        public static void PrintReport(string[] names, int[] IDs)
        {
            for (int i = 0; i < names.Length; i++) //n*
            {
                Console.WriteLine(names[i]); //1
            }

            Console.WriteLine("--------------------------"); //1+

            for (int i = 0; i < IDs.Length; i++) //m*
            {
                Console.WriteLine(IDs[i]);//1
            }

            //NO NESTING: we cannot assume that the 2 arrays have the same size (no guaranty)
        }

        #endregion

        #region Exercise 2
        /** Exercise# 2.A
         * 1- Ops # 1+ 1*n + 1 + n*n*1 = n^2 + n + 2
         * 2- O(n^2) 
         * 3- NA
         */
        static void PrintAllFullNames(string[] names)
        {
            Console.Write("Names: "); //1 +
            for (int i = 0; i < names.Length; i++) //n* 
            {
                Console.Write($"{names[i]} "); //1
            }

            Console.WriteLine("\n\nFull Name Combinations:"); //1 +

            for (int i = 0; i < names.Length; i++) //n*
            {
                for (int j = 0; j < names.Length; j++) //n*
                {
                    Console.WriteLine($"{names[i]} {names[j]} "); //1
                }
            }
        }

        /** Exercise# 2.B
        * 1- Ops # 1 + m *n * 1 + 1 = 2 + m*n
        * 2- O(n^2) 
        * 3- NA: same note stated in previous exercises
        */
        public static double Calculate2DSum(int[,] numbers)
        {
            double sum = 0; //1 (int could be used as well)

            for (int r = 0; r < numbers.GetLength(0); r++) // m * 
                for (int c = 0; c < numbers.GetLength(1); c++) //n *
                    sum += numbers[r, c]; // 1

            return sum; //1
        }

        //Version 2
        public static double Calculate2DSumV2(int[,] numbers)
        {
            double sum = 0; //1 (int could be used as well)

            foreach (int n in numbers)  //TRICKY ....
                sum += n;

            return sum; //1
        }


        /** Exercise# 2.C
         * 1- Ops # 1 + n*n*n*1 + 1 = n^3 + 2 
         * 2- O(n^3) 
         * 3- NA
         */
        static int CountTriplets(int n)
        {
            int count = 0; //1
            for (int i = 0; i < n; i++) //n*
            {
                for (int j = 0; j < n; j++) //n*
                {
                    for (int k = 0; k < n; k++)//n*
                    {
                        count++;//1
                    }
                }
            }
            return count;//1
        }

        #endregion

        #region exercise 3

        /** Exercise# 3.A
        * 1- Ops # n + 2
        * 2- O(n) 
        * 3- NA
        */
        public static double CalculatePower(int baseNumber, int power)
        {
            double result = 1; //1
            for (int i = 0; i < power; i++) //n * 1 
            {
                result *= baseNumber;
            }
            return result; //1
        }


        /** Exercise# 3.B
         * 1- Ops # 1 
         * 2- O(1) (Math.Pow is proven mathematically to have a constant run time)
         * 3- NA
         */
        public static double CalculatePowerBuiltIn(int baseNumber, int power)
        {
            return Math.Pow(baseNumber, power); // 1
        }
        #endregion
    }
}
