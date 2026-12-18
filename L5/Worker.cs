/// <summary>
/// Stores a worker's personal information, bank transfer details, and calculated wage data.
/// </summary>
class Worker
{
    /// <summary>Worker's surname.</summary>
    public string Surname { get; set; }

    /// <summary>Worker's name.</summary>
    public string Name { get; set; }

    /// <summary>Name of worker's bank.</summary>
    public string BankName { get; set; }

    /// <summary>Bank account number for wage transfer.</summary>
    public string AccountNumber { get; set; }

    /// <summary>Total number of components produced by the worker.</summary>
    public int TotalComponentsMade { get; set; }

    /// <summary>Calculated wage based on components and unit price.</summary>
    public decimal TotalWage { get; set; }

    /// <summary>
    /// Creates a new worker with all required initial data.
    /// </summary>
    /// <param name="surname">Surname of the worker.</param>
    /// <param name="name">Name of the worker.</param>
    /// <param name="bankName">Bank name.</param>
    /// <param name="accountNumber">Account number.</param>
    public Worker(string surname, string name, string bankName, string accountNumber)
    {
        Surname = surname;
        Name = name;
        BankName = bankName;
        AccountNumber = accountNumber;
        TotalComponentsMade = 0;
        TotalWage = 0;
    }

    /// <summary>
    /// Returns worker info as a formatted line for table display.
    /// </summary>
    /// <returns>Formatted string with worker details.</returns>
    public override string ToString()
    {
        string line = string.Format("{0,-10} {1,-10} {2,-12} {3,-15} {4,5} components, wage: €{5:F2}",
                             Name, Surname, BankName, AccountNumber, TotalComponentsMade, TotalWage);
        return line;
    }

    /// <summary>
    /// Compares two workers by number of components produced (greater than).
    /// </summary>
    public static bool operator >(Worker w1, Worker w2)
    {
        return w1.TotalComponentsMade > w2.TotalComponentsMade;
    }

    /// <summary>
    /// Compares two workers by number of components produced (less than).
    /// </summary>
    public static bool operator <(Worker w1, Worker w2)
    {
        return w1.TotalComponentsMade < w2.TotalComponentsMade;
    }
}