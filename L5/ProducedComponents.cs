/// <summary>
/// Represents a two-dimensional storage structure that holds the number of components
/// produced by each worker for each day. Provides indexed access to set or retrieve values.
/// </summary>
class ProducedComponents
{
    /// <summary>Maximum supported number of workers.</summary>
    private const int MaxWorkers = 100;

    /// <summary>Maximum supported number of days.</summary>
    private const int MaxDays = 31;

    /// <summary>Two-dimensional array to store components produced per worker per day.</summary>
    private int[,] components;

    /// <summary>Actual number of workers currently stored.</summary>
    public int CountWorkers { get; private set; }

    /// <summary>Actual number of days currently stored.</summary>
    public int CountDays { get; private set; }

    /// <summary>
    /// Initializes the production table for a specified number of workers and days.
    /// </summary>
    /// <param name="countWorkers">The number of workers (rows).</param>
    /// <param name="countDays">The number of days (columns).</param>
    public ProducedComponents(int countWorkers, int countDays)
    {
        CountWorkers = countWorkers;
        CountDays = countDays;
        components = new int[MaxWorkers, MaxDays];
    }

    /// <summary>
    /// Indexer to access or modify the number of components produced by a specific worker on a specific day.
    /// </summary>
    /// <param name="workerIndex">Index of the worker (row).</param>
    /// <param name="dayIndex">Index of the day (column).</param>
    /// <returns>Number of components produced.</returns>
    public int this[int workerIndex, int dayIndex]
    {
        get { return components[workerIndex, dayIndex]; }
        set { components[workerIndex, dayIndex] = value; }
    }
}