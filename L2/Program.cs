using System;

namespace L9
{
    /// <summary>
    /// Main program for handling computer collections in shopping houses.
    /// </summary>
    class Program
    {
        const int CMaxSize = 100;
        // const string CFd1 = "L2-91.txt";
        // const string CFd2 = "L2-92.txt";
        const string CFd1 = "L2-91G.txt";
        const string CFd2 = "L2-92G.txt";
        const string CResults = "Results.txt";

        /// <summary>
        /// Reads computer data from a text file into an array.
        /// </summary>
        /// <param name="fv">File path of the input text file.</param>
        /// <param name="C">Array to store computer objects.</param>
        /// <param name="n">Number of computers read.</param>
        /// <param name="shoppingHouse">Name of the shopping house read from the file.</param>
        static void Read(string fv, Computer[] C, out int n, out string shoppingHouse)
        {
            string name;
            int memory;
            double frequency;
            double price;
            string manufacturer;

            n = 0;

            using (StreamReader reader = new StreamReader(fv))
            {
                string line;
                line = reader.ReadLine()!;
                shoppingHouse = line;

                string[] parts;
                while ((line = reader.ReadLine()!) != null && n < CMaxSize)
                {
                    parts = line.Split(';');
                    Console.WriteLine("line `{0}`", line);
                    name = parts[0];
                    frequency = double.Parse(parts[1]);
                    memory = int.Parse(parts[2]);
                    price = double.Parse(parts[3]);
                    manufacturer = parts[4].Trim();
                    C[n++] = new Computer(name, frequency, memory, price, manufacturer);
                }
            }
        }
        /// <summary>
        /// Prints the computer collection to the results file in a table format.
        /// </summary>
        /// <param name="file">Results file path.</param>
        /// <param name="header">Header for the table.</param>
        /// <param name="name">Shopping house name.</param>
        /// <param name="C">Array of computers.</param>
        /// <param name="n">Number of computers to print.</param>
        static void PrintInitial(string file, string header, string name, Computer[] C, int n)
        {
            using (StreamWriter writer = new StreamWriter(file, true))
            {
                writer.WriteLine(header);
                writer.WriteLine(name);
                writer.WriteLine("------------------------------------------------------------------");
                writer.WriteLine("| Name | CPU frequency | Memory Size (GB) | Price | Manufacturer |");
                writer.WriteLine("------------------------------------------------------------------");
                for (int i = 0; i < n; i++)
                {
                    writer.WriteLine("| {0,12} | {1, 10:f2} | {2, 10:d} | {3, 10:f2} | {4,12} |",
                                        C[i].GetName(),
                                        C[i].GetFrequency(),
                                        C[i].GetMemory(),
                                        C[i].GetPrice(),
                                        C[i].GetManufacturer());
                }
                writer.WriteLine("------------------------------------------------------------------");
                writer.WriteLine();
            }
        }
        /// <summary>
        /// Returns the computer with the maximum price in the array.
        /// </summary>
        /// <param name="C">Array of computers.</param>
        /// <param name="n">Number of computers in the array.</param>
        /// <returns>Computer with maximum price.</returns>
        static Computer MaxPrice(Computer[] C, int n)
        {
            Computer maxPrice = C[0];
            for (int i = 1; i < n; i++)
            {
                if (C[i].GetPrice() > maxPrice.GetPrice())
                    maxPrice = C[i];
                else if (C[i].GetPrice() == maxPrice.GetPrice())
                    maxPrice = C[i];
            }
            return maxPrice;
        }
        /// <summary>
        /// Returns the computer with the maximum memory in the array.
        /// </summary>
        /// <param name="C">Array of computers.</param>
        /// <param name="n">Number of computers.</param>
        /// <returns>Computer with largest memory.</returns>
        static Computer MaxMemory(Computer[] C, int n)
        {
            Computer mostMemory = C[0];
            for (int i = 0; i < n; i++)
            {
                if (C[i].GetMemory() > mostMemory.GetMemory())
                {
                    mostMemory = C[i];
                }
            }
            return mostMemory;
        }
        /// <summary>
        /// Counts the number of computers with CPU frequency higher than the given computer.
        /// </summary>
        /// <param name="C">Array of computers.</param>
        /// <param name="mostMemory">Computer to compare CPU frequency against.</param>
        /// <param name="n">Number of computers.</param>
        /// <returns>Count of computers with higher CPU frequency.</returns>
        static int NumCPU(Computer[] C, Computer mostMemory, int n)
        {
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (C[i].GetFrequency() > mostMemory.GetFrequency())
                {
                    count++;
                }
            }
            return count;
        }
        /// <summary>
        /// Doubles memory size for computers of the specified manufacturer.
        /// </summary>
        /// <param name="n">Number of computers in the array.</param>
        /// <param name="C">Array of computers.</param>
        /// <param name="m">Manufacturer to double memory for.</param>
        static void MemorySizeIncrease(int n, Computer[] C, string m)
        {
            for (int i = 0; i < n; i++)
            {
                if (C[i].GetManufacturer() == m)
                {
                    int current = C[i].GetMemory();
                    C[i].SetMemory(current * 2);
                }
            }
        }
        /// <summary>
        /// Prints a single result line to the results file.
        /// </summary>
        /// <param name="message">Message to write.</param>
        static void PrintResult(string message)
        {
            using (StreamWriter fr = new StreamWriter(CResults, true))
            {
                fr.WriteLine(message);
            }
        }
        /// <summary>
        /// Compares two shopping houses to find which sells the computer with largest memory.
        /// </summary>
        /// <param name="maxMemory1">Maximum memory in first shop.</param>
        /// <param name="maxMemory2">Maximum memory in second shop.</param>
        /// <param name="shoppingHouse1">First shopping house name.</param>
        /// <param name="shoppingHouse2">Second shopping house name.</param>
        static void FindShoppingHouse(int maxMemory1, int maxMemory2, string shoppingHouse1, string shoppingHouse2)
        {
            using (StreamWriter fr = new StreamWriter(CResults, true))
            {
                if (maxMemory1 > maxMemory2)
                {
                    fr.WriteLine($"{shoppingHouse1} sells the computer with the largest memory.");
                }
                else if (maxMemory2 > maxMemory1)
                {
                    fr.WriteLine($"{shoppingHouse2} sells the computer with the largest memory.");
                }
                else
                {
                    fr.WriteLine($"Both shopping houses ({shoppingHouse1} and {shoppingHouse2}) sell computers with the same largest memory size.");
                }
            }
        }
        /// <summary>
        /// Creates a collection of computers whose CPU frequency is within the specified range.
        /// </summary>
        /// <param name="C">Source array of computers.</param>
        /// <param name="n">Number of computers in the source array.</param>
        /// <param name="A">Array to store selected computers.</param>
        /// <param name="nr">Number of selected computers (ref).</param>
        /// <param name="c1">Lower bound of CPU frequency range.</param>
        /// <param name="c2">Upper bound of CPU frequency range.</param>
        static void CreateFrequencyRangeCollection(Computer[] C, int n, Computer[] A, ref int nr, double c1, double c2)
        {
            for (int i = 0; i < n; i++)
            {
                if (C[i].GetFrequency() >= c1 && C[i].GetFrequency() <= c2)
                {
                    A[nr++] = new Computer(C[i]);
                }
            }
        }
        /// <summary>
        /// Main execution: reads data, computes statistics, updates memory, and writes results.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        static void Main(string[] args)
        {
            using (StreamWriter writer = new StreamWriter(CResults, false)) { }

            int n1, n2;
            string shoppingHouse1, shoppingHouse2;

            Computer[] C1 = new Computer[CMaxSize];
            Read(CFd1, C1, out n1, out shoppingHouse1);

            Computer[] C2 = new Computer[CMaxSize];
            Read(CFd2, C2, out n2, out shoppingHouse2);

            PrintInitial(CResults, "Initial Data", shoppingHouse1, C1, n1);
            PrintInitial(CResults, "", shoppingHouse1, C1, n1);

            Computer maxPrice = MaxPrice(C1, n1);
            PrintResult($"Most expensive computer is {maxPrice.GetName()} ({maxPrice.GetPrice():f2})");
            C1[n1++] = new Computer(maxPrice);

            Computer mostMemory1 = MaxMemory(C1, n1);
            int n_cpu = 0;
            n_cpu = NumCPU(C1, mostMemory1, n1);
            PrintResult($"{n_cpu} computers have a higher CPU frequency than {mostMemory1.GetName()}.");

            Console.WriteLine("Input the manufacturer");
            string m = Console.ReadLine()!;


            MemorySizeIncrease(n1, C1, m);
            MemorySizeIncrease(n2, C2, m);
            PrintInitial(CResults, $"After double memory increase of {m} computers: ", shoppingHouse1, C1, n1);
            PrintInitial(CResults, "", shoppingHouse2, C2, n2);

            Computer mostMemory2 = MaxMemory(C2, n2);
            FindShoppingHouse(mostMemory1.GetMemory(), mostMemory2.GetMemory(), shoppingHouse1, shoppingHouse2);

            Computer[] A = new Computer[CMaxSize];
            int nr = 0;

            Console.WriteLine("Input the starting value and ending value of a range");
            double c1 = Double.Parse(Console.ReadLine()!);
            double c2 = Double.Parse(Console.ReadLine()!);

            if (c1 >= c2)
            {
                CreateFrequencyRangeCollection(C1, n1, A, ref nr, c1, c2);
                CreateFrequencyRangeCollection(C2, n2, A, ref nr, c1, c2);
                PrintInitial(CResults, $"Computers in the selected frequency range [{c1}, {c2}]:", "Combined Collection", A, nr);
            }
            else PrintResult("Wrong input: The range has no logic");
            //if collection is empty check
        }
    }
}
