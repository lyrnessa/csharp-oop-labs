using System.IO;
using System;
/// <summary>
/// Coordinates the execution of the program by managing file input,
/// initializing data structures, calculating results, and producing formatted output
/// including individual worker data, production tables, summaries, and bank transfer reports.
/// </summary>
class Program
{
    const string dataFile = "L5_9.txt";
    const string resultFile = "Result_L5_9.txt";
    /// <summary>
    /// Main entry point of the program. 
    /// Reads data from file, prepares the workers system,
    /// calculates wages, and writes results to output file with summaries.
    /// </summary>
    static void Main(string[] args)
    {
        if (!File.Exists(dataFile))
        {
            Console.WriteLine("Data file not found.");
            return;
        }
        if (File.Exists(resultFile))
        {
            File.Delete(resultFile);
        }
        WorkersSystem system = null;
        decimal pricePerComp = 0.0m;
        Read(dataFile, ref system, out pricePerComp);

        system.UpdateWages(pricePerComp);

        Print(resultFile, system, "Worker information and calculated wages", "Production data in table format");
        PrintSummary(resultFile, system);

        int bankCount;
        string[] bankNames = UniqueBankNames(system, out bankCount);

        PrintOrdersPerBank(resultFile, system, bankNames, bankCount);
    }
    /// <summary>
    /// Reads initial data from a text file: number of workers, days, price per component,
    /// worker information, and production matrix.
    /// </summary>
    /// <param name="dataFile">Input file path</param>
    /// <param name="system">Output: filled WorkersSystem object</param>
    /// <param name="pricePerComp">Output: price per produced component</param>
    static void Read(string dataFile, ref WorkersSystem system, out decimal pricePerComp)
    {
        using (StreamReader fd = new StreamReader(dataFile))
        {
            string firstLine = fd.ReadLine();
            string[] parts = firstLine.Split(' ');

            int countWorkers = int.Parse(parts[0]);
            int countDays = int.Parse(parts[1]);
            pricePerComp = decimal.Parse(parts[2]);

            system = new WorkersSystem(countWorkers, countDays);

            for (int i = 0; i < countWorkers; i++)
            {
                string line = fd.ReadLine();
                parts = line.Split(' ');
                string surname = parts[0];
                string name = parts[1];
                string bankName = parts[2];
                string accountNumber = parts[3];

                Worker worker = new Worker(surname, name, bankName, accountNumber);
                system[i] = worker;
            }

            for (int i = 0; i < system.CountWorkers; i++)
            {
                string line = fd.ReadLine();
                parts = line.Split(' ');
                for (int j = 0; j < system.CountDays; j++)
                {
                    int produced = int.Parse(parts[j]);
                    system[i, j] = produced;
                }
            }
        }
    }
    /// <summary>
    /// Prints the list of workers to a file in table format,
    /// including personal and financial data.
    /// </summary>
    /// <param name="fileName">Output file path</param>
    /// <param name="system">The system containing all workers</param>
    /// <param name="note">Optional section title</param>
    static void Print1D(string fileName, WorkersSystem system, string note = "")
    {
        using (StreamWriter writer = new StreamWriter(fileName, true))
        {
            string line = new string('-', 80);
            writer.WriteLine();
            writer.WriteLine(note);
            writer.WriteLine(line);
            writer.WriteLine(" No.  Surname     Name        Bank        Account Number     Components  Wage (€)");
            writer.WriteLine(line);

            for (int i = 0; i < system.CountWorkers; i++)
            {
                writer.WriteLine("{0,3:d}. {1}", i + 1, system[i].ToString());
            }

            writer.WriteLine(line);
            writer.WriteLine();
        }
    }
    /// <summary>
    /// Prints the 2D production matrix (components produced per day per worker)
    /// with row and column indexing.
    /// </summary>
    /// <param name="fileName">Output file path</param>
    /// <param name="system">The system containing production data</param>
    /// <param name="note">Optional section title</param>
    static void Print2D(string fileName, WorkersSystem system, string note = "")
    {
        using (StreamWriter writer = new StreamWriter(fileName, true))
        {
            writer.WriteLine(note + $" (Workers: {system.CountWorkers}, Days: {system.CountDays})");

            writer.Write("      ");
            for (int d = 0; d < system.CountDays; d++)
            {
                writer.Write("{0,4}", d + 1); // Day 1, Day 2, ...
            }
            writer.WriteLine();

            for (int i = 0; i < system.CountWorkers; i++)
            {
                writer.Write("{0,4:d}.", i + 1);
                for (int j = 0; j < system.CountDays; j++)
                {
                    writer.Write("{0,4}", system[i, j]);
                }
                writer.WriteLine();
            }

            writer.WriteLine();
        }
    }
    /// <summary>
    /// Writes both the 1D list of workers and the 2D production matrix to the same file.
    /// </summary>
    /// <param name="fileName">Output file path</param>
    /// <param name="system">The WorkersSystem to be displayed</param>
    /// <param name="note1">Header for 1D data section</param>
    /// <param name="note2">Header for 2D data section</param>
    static void Print(string fileName, WorkersSystem system, string note1 = "", string note2 = "")
    {
        Print1D(fileName, system, note1);
        Print2D(fileName, system, note2);
    }
    /// <summary>
    /// Writes a summary to the output file including the most productive worker(s)
    /// and the least productive day(s) based on total components produced.
    /// </summary>
    /// <param name="fileName">Output file path</param>
    /// <param name="system">The system containing analysis data</param>
    static void PrintSummary(string fileName, WorkersSystem system)
    {
        int maxComponents;
        Worker[] topWorkers = system.GetMostProductiveWorker(out maxComponents);

        int minTotal;
        int[] leastDays = system.GetLeastProductedComponentsDay(out minTotal);

        using (StreamWriter writer = new StreamWriter(fileName, true))
        {
            writer.WriteLine(new string('-', 60));
            writer.WriteLine("Summary of Analysis");
            writer.WriteLine(new string('-', 60));

            writer.WriteLine("\nMost productive worker(s):");
            for (int i = 0; i < topWorkers.Length; i++)
            {
                writer.WriteLine($"{topWorkers[i].Name} {topWorkers[i].Surname} - {maxComponents} components");
            }

            writer.Write("\nLeast productive day(s): ");
            for (int i = 0; i < leastDays.Length; i++)
            {
                writer.Write($"Day {leastDays[i] + 1}");
                if (i < leastDays.Length - 1)
                    writer.Write(", ");
            }
            writer.WriteLine($" (Total components: {minTotal})");
        }
    }
    /// <summary>
    /// Scans all workers and returns an array of unique bank names used for salary transfers.
    /// </summary>
    /// <param name="system">The WorkersSystem to be scanned for bank names</param>
    /// <param name="bankCount">Output: number of unique banks found</param>
    /// <returns>Array of unique bank names</returns>
    static string[] UniqueBankNames(WorkersSystem system, out int bankCount)
    {
        string[] bankNames = new string[100]; // enough room
        bankCount = 0;

        for (int i = 0; i < system.CountWorkers; i++)
        {
            string bank = system[i].BankName;
            bool exists = false;

            for (int j = 0; j < bankCount; j++)
            {
                if (bankNames[j] == bank)
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                bankNames[bankCount++] = bank;
            }
        }

        return bankNames;
    }
    /// <summary>
    /// Prints salary transfer orders grouped by bank with surname, name,
    /// account number, and wage for each worker.
    /// </summary>
    /// <param name="fileName">Output file path</param>
    /// <param name="system">Workers data including wages</param>
    /// <param name="bankNames">Unique bank names collected from the system</param>
    /// <param name="bankCount">Number of unique banks</param>
    static void PrintOrdersPerBank(string fileName, WorkersSystem system, string[] bankNames, int bankCount)
    {
        using (StreamWriter writer = new StreamWriter(fileName, true))
        {
            writer.WriteLine();
            writer.WriteLine("=== Orders List Per Bank ===");

            for (int i = 0; i < bankCount; i++)
            {
                string bank = bankNames[i];
                writer.WriteLine($"\nBank: {bank}");
                writer.WriteLine(new string('-', 50));

                for (int j = 0; j < system.CountWorkers; j++)
                {
                    Worker w = system[j];
                    if (w.BankName == bank)
                    {
                        writer.WriteLine($"{w.Surname,-10} {w.Name,-10} {w.AccountNumber,-15} €{w.TotalWage:F2}");
                    }
                }
            }
        }
    }
}
