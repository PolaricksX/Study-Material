using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Variables
            string inputFile = "./Data/input.txt"; 
            string outputFile = "./Data/output.csv";
            int maxNumberOfLines = 25;

            //Array for saving data
            int[] data; //Not to initialize - Function will do it = new int[25]; //25 magic number

            //int[] code = new int[] { 9, 104, 111, 99, 111, 108, 97, 116, 101 }; //???

            //Logic starting

            //Processing args
            //Args lenghth is 3
            //args[0] is maxNumberOfLines should be int
            //args[1] and args[2] strings for the input and output

            //Args length is 0 use default values
            //Error to all other values

            try
            {
                if (args.Length == 3)
                {
                    //arg[0] number of lines
                    maxNumberOfLines = int.Parse(args[0]); //parse might throw exception
                    //args[1] input file
                    inputFile = args[1];
                    //args[2] output file
                    outputFile = args[2];
                }
                else if (args.Length != 0)
                {
                    throw new Exception($"Error is the number of arugements.");
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error is processing ergs:{ex.Message}" +
                    $"\nHere is an example: .\\Lab0.exe 30 c:\\input.txt c:\\output.txt");
                return;
            }

                try
                {
                    //Step 1: Get data from File
                    data = ReadDataFromFile(inputFile, maxNumberOfLines);

                    //Step 2: Processing my data: Create one method to find max, min and average.
                    //merge to place in one function 
                    (int max, int min, double average) = CalculateSats(data);

                    //Step 3: Output
                    string results = GenerateOutput(data, max, min, average);

                    //Step 4: Writing to file
                    WriteDataToFile(outputFile, inputFile, results);

                    //Output to console to the user
                    for (int i = 0; i < data.Length; i++)
                    {
                        Console.WriteLine("Number is: " + data[i]);
                    }
                    Console.WriteLine("Done writing!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lab App. Error: {ex.Message}");
                }
           
        }

        static int[] ReadDataFromFile(string inputFile, int maxSizeofData)
        {
            int numberOfLines = 0;
            int[] data = new int[maxSizeofData];
            string line;
            //Reading Data from File: try-catch - file exist - close the stream
            try
            {
                if(!File.Exists(inputFile))
                    throw new FileNotFoundException($"The provided file {inputFile} cannot be found. Please check and start the program again");

                using (StreamReader inputReader = new StreamReader(inputFile))
                {
                    //2 conditions
                    // line = inputReader.ReadLine()) != null >> making sure I stop at EOF
                    // c <= 25 making sure I read only 25 lines
                    int value;
                    while ((line = inputReader.ReadLine()) != null && numberOfLines < maxSizeofData) //c <= 25 >> 25 not included
                    {
                        //Solution 1: do not skip wrong input
                        //data[numberOfLines++] = int.Parse(line); //parse vs try parse

                        //Solution 2: skip corrupt data. 
                        if (int.TryParse(line, out value))
                        {
                            data[numberOfLines++] = value;
                        }
                        else
                            Debug.WriteLine($"Value is skipped. Error in line number {numberOfLines+1}");
                    }
                }

                if (numberOfLines < maxSizeofData)
                {
                    //Console.WriteLine("Not enough numbers in the input file!!");
                    //return; //end of execution
                    throw new Exception("Not enough numbers in the input file!!");
                }

                return data;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in reading from file: {ex.Message}");
            }
        }

        static (int max, int min, double average) CalculateSats(int[] data)
        {
            if (data.Length == 0)
                throw new Exception($"Error in calculating stats. Data is empty");

            int max = data[0];
            int min = data[0];
            int sum = data[0];

            for (int i = 1; i < data.Length; i++)
            {
                if (data[i] > max) max = data[i];
                if (data[i] < min) min = data[i];
                sum += data[i];
            }

            double average = sum / data.Length;

            return (max, min, average);

            //try
            //{
            //    int max = data[0];
            //    int min = data[0];
            //    int sum = data[0];

            //    for (int i = 1; i < data.Length; i++)
            //    {
            //        if (data[i] > max) max = data[i];
            //        if (data[i] < min) min = data[i];
            //        sum += data[i];
            //    }

            //    double average = sum / data.Length;

            //    return (max, min, average);
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception($"Error in Caluclating stats. Error message {ex.Message}");
            //}
        }

        static string GenerateOutput(int[] data, int maxValue, int minValue, double average)
        {
            StringBuilder sb = new StringBuilder();
            foreach (int number in data)
            {
                sb.Append($"{number},");
            }

            sb.AppendLine($"Max= {maxValue}, Min= {minValue}, Average={average:F2}");

            return sb.ToString();
            
        }

        static void WriteDataToFile(string outputFile, string inputFile, string results)
        {
            try
            {
                File.AppendAllText(outputFile, $"Processed file: {inputFile} - Result: {results}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error writing to file: {ex.Message}");
            }
        }

    }
}
