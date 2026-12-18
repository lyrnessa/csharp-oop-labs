using System.Globalization;
using System.IO;

namespace L3
{
    /// <summary>
    /// Main program for calculating project bonuses, total bonuses, employees below average,
    /// and generating bank transfers for a research faculty.
    /// </summary>
    class Program
    {
        const string CFd = "U9.txt"; // Input data file
        const string CFr = "U9Rez.txt"; // Output result file

        static void Main(string[] args)
        {
            int bonus1, bonus2, bonus3, bonus4; // Project bonus amounts
            int projectCount = 4; // Total number of projects

            // Delete previous results file if exists
            if (File.Exists(CFr)) File.Delete(CFr);

            // Create container for employees
            EmployeesContainer employees = new EmployeesContainer();

            // Read data from file into EmployeesContainer
            Read(CFd, ref employees, out bonus1, out bonus2, out bonus3, out bonus4);

            // Print initial employee data to results file
            Print("Initial Data", CFr, employees);

            int employeeCount = employees.countEmployees; // Total number of employees

            // Calculate sum of coefficients per project
            // double[] sumCoef = SumCoefficients(employees, projectCount, employeeCount);

            // Array of bonus amounts for each project
            int[] bonusAmounts = { bonus1, bonus2, bonus3, bonus4 };

            // Calculate bonuses for each employee per project
            double[,] bonuses = CalculateBonuses(employees, bonusAmounts, projectCount, employeeCount);

            // Calculate total bonus for each employee
            double[] totalBonuses = CalculateTotalBonuses(bonuses, employeeCount, projectCount);

            // Print bonuses table
            PrintBonuses("Bonuses", CFr, employees, bonuses, projectCount, employeeCount, totalBonuses);

            // Calculate average total bonus
            double average = Average(employeeCount, totalBonuses);

            // Create container of employees below average
            EmployeesContainer belowAverage = EmployeesBelowAverage(employees, average, employeeCount, totalBonuses);

            // Sort employees below average by surname and name
            belowAverage.Sort();

            // Print employees below average
            Print("Employees below average", CFr, belowAverage);

            // Create bank transfers for employees with positive total bonus
            BankTransfers banks = CreateBankTransfers(employees, totalBonuses);

            // Print bank transfers to result file
            PrintBankTransfers("Bank Transfers", CFr, banks);
        }

        /// <summary>
        /// Reads employee data from input file and fills EmployeesContainer.
        /// First line contains project bonuses; subsequent lines contain employee info and coefficients.
        /// </summary>
        static void Read(string file, ref EmployeesContainer employees, out int bonus1, out int bonus2, out int bonus3, out int bonus4)
        {
            using (StreamReader reader = new StreamReader(file))
            {
                string line;

                // Read first line for project bonuses
                string[] bonusParts = reader.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                bonus1 = int.Parse(bonusParts[0]);
                bonus2 = int.Parse(bonusParts[1]);
                bonus3 = int.Parse(bonusParts[2]);
                bonus4 = int.Parse(bonusParts[3]);

                // Read employee lines
                while ((line = reader.ReadLine()!) != null)
                {
                    string[] parts = line.Split(';');
                    string surname = parts[0];
                    string name = parts[1];
                    string bank = parts[2];
                    string account = parts[3];

                    // Read coefficients for all projects
                    string[] coefficients = parts[4].Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    Employee employee = new Employee(surname, name, bank, account);
                    foreach (string c in coefficients)
                    {
                        double coefficient = double.Parse(c);
                        employee.AddCoefficient(coefficient);
                    }

                    // Add employee to container
                    employees.Add(employee);
                }
            }
        }

        /// <summary>
        /// Prints initial employee data to the results file.
        /// </summary>
        static void Print(string header, string file, EmployeesContainer employees)
        {
            string top =
            "-------------------------------------------------------\r\n"
            + " Surname     Name      Bank     Account      Coefficients  \r\n"
            + "----------------------------------------------------------";

            using (StreamWriter fr = new StreamWriter(file, true))
            {
                fr.WriteLine(header);
                fr.WriteLine(top);

                for (int i = 0; i < employees.countEmployees; i++)
                {
                    fr.WriteLine("{0}", employees[i].ToString());
                }

                fr.WriteLine("---------------------------------------------------------\r\n");
            }
        }

        /// <summary>
        /// Calculates bonuses per project for each employee based on their contribution.
        /// </summary>
        static double[,] CalculateBonuses(EmployeesContainer employees, int[] bonusAmounts, int projectCount, int employeeCount)
        {
            double[,] bonuses = new double[employeeCount, projectCount];

            for (int proj = 0; proj < projectCount; proj++)
            {
                for (int i = 0; i < employeeCount; i++)
                {
                    bonuses[i, proj] = employees[i][proj] * bonusAmounts[proj];
                }
            }

            return bonuses;
        }

        /// <summary>
        /// Calculates total bonuses for each employee by summing project bonuses.
        /// </summary>
        static double[] CalculateTotalBonuses(double[,] bonuses, int employeeCount, int projectCount)
        {
            double[] totalBonuses = new double[employeeCount];

            for (int i = 0; i < employeeCount; i++)
            {
                double total = 0.0;
                for (int j = 0; j < projectCount; j++)
                {
                    total += bonuses[i, j];
                }
                totalBonuses[i] = total;
            }

            return totalBonuses;
        }

        /// <summary>
        /// Prints the bonus table for each employee including project bonuses and total bonus.
        /// Replaces 0 values with "No" for clarity.
        /// </summary>
        static void PrintBonuses(string header, string file, EmployeesContainer employees, double[,] bonuses, int projectCount, int employeeCount, double[] totalBonuses)
        {
            using (StreamWriter writer = new StreamWriter(file, true))
            {
                writer.WriteLine(header);
                writer.WriteLine("------------------------------------------------------------");

                // Header row
                writer.Write("Surname       Name        ");
                for (int j = 0; j < projectCount; j++)
                {
                    writer.Write($"P{j + 1} Bonus   ");
                }
                writer.WriteLine("Total");
                writer.WriteLine("------------------------------------------------------------");

                // Data rows
                for (int i = 0; i < employeeCount; i++)
                {
                    writer.Write($"{employees[i].Surname,-13} {employees[i].Name,-10} ");

                    for (int j = 0; j < projectCount; j++)
                    {
                        if (bonuses[i, j] == 0)
                            writer.Write($"{"No",9} ");
                        else
                            writer.Write($"{bonuses[i, j],9:0.00} ");
                    }

                    if (totalBonuses[i] == 0)
                        writer.WriteLine($"{"No",9}");
                    else
                        writer.WriteLine($"{totalBonuses[i],9:0.00}");
                }

                writer.WriteLine("------------------------------------------------------------\n");
            }
        }

        /// <summary>
        /// Calculates average total bonus across all employees.
        /// </summary>
        static double Average(int employeeCount, double[] totalBonuses)
        {
            double sum = 0.0;
            for (int i = 0; i < employeeCount; i++)
                sum += totalBonuses[i];
            return sum / employeeCount;
        }

        /// <summary>
        /// Creates a container of employees who earned less than the average bonus.
        /// </summary>
        static EmployeesContainer EmployeesBelowAverage(EmployeesContainer employees, double average, int employeeCount, double[] totalBonuses)
        {
            EmployeesContainer belowAvg = new EmployeesContainer();

            for (int i = 0; i < employeeCount; i++)
            {
                if (totalBonuses[i] < average)
                    belowAvg.Add(employees[i]);
            }

            belowAvg.Sort(); // Sort by surname and name

            return belowAvg;
        }

        /// <summary>
        /// Creates bank transfers for employees with positive total bonuses.
        /// </summary>
        static BankTransfers CreateBankTransfers(EmployeesContainer employees, double[] totalBonuses)
        {
            BankTransfers banks = new BankTransfers();

            for (int i = 0; i < employees.countEmployees; i++)
            {
                if (totalBonuses[i] > 0)
                {
                    banks.AddTransfer(
                        employees[i].BankName,
                        employees[i].AccountNumber,
                        totalBonuses[i]
                    );
                }
            }

            return banks;
        }

        /// <summary>
        /// Prints bank transfers grouped by bank.
        /// Replaces 0 amounts with "No amount".
        /// </summary>
        static void PrintBankTransfers(string header, string file, BankTransfers banks)
        {
            using (StreamWriter writer = new StreamWriter(file, true))
            {
                writer.WriteLine(header);
                writer.WriteLine("----------- Bank Transfers -----------");

                for (int i = 0; i < banks.countBanks; i++)
                {
                    writer.WriteLine($"Bank: {banks.BankNames[i]}");
                    writer.WriteLine("Account Number -> Amount");

                    banks.TransfersPerBank[i].SortByAccount(); // Optional sorting

                    for (int j = 0; j < banks.TransfersPerBank[i].countTransfers; j++)
                    {
                        Transfer t = banks.TransfersPerBank[i][j];
                        if (t.Amount == 0)
                        {
                            writer.WriteLine("{0,-22} {1,15}", t.AccountNumber, "No amount");
                        }
                        else
                        {
                            writer.WriteLine("{0,-22} {1,15:F2}", t.AccountNumber, t.Amount);
                        }
                    }

                    writer.WriteLine("------------------------------------");
                }
            }
        }
    }
}
