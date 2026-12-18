/// <summary>
/// Represents the main container that stores worker information (1D) and their production data (2D).
/// Provides logic for managing wages, productivity analysis, and data access.
/// </summary>
class WorkersSystem
{
    private WorkerContainer workerContainer;
    private ProducedComponents producedComponents;

    /// <summary>
    /// Initializes the WorkersSystem with the specified number of workers and days.
    /// </summary>
    /// <param name="countWorkers">Number of workers in the system</param>
    /// <param name="countDays">Number of days of recorded production</param>
    public WorkersSystem(int countWorkers, int countDays)
    {
        workerContainer = new WorkerContainer(countWorkers);
        producedComponents = new ProducedComponents(countWorkers, countDays);
    }

    /// <summary>
    /// Gets the current number of workers in the system.
    /// </summary>
    public int CountWorkers
    {
        get { return workerContainer.CountWorkers; }
    }

    /// <summary>
    /// Gets the number of recorded days.
    /// </summary>
    public int CountDays
    {
        get { return producedComponents.CountDays; }
    }

    /// <summary>
    /// Indexer for accessing individual workers.
    /// </summary>
    /// <param name="index">Index of worker</param>
    /// <returns>Worker at specified index</returns>
    public Worker this[int index]
    {
        get { return workerContainer[index]; }
        set { workerContainer[index] = value; }
    }

    /// <summary>
    /// Indexer for accessing production data for a worker on a specific day.
    /// </summary>
    /// <param name="workerIndex">Worker index</param>
    /// <param name="dayIndex">Day index</param>
    /// <returns>Number of components produced</returns>
    public int this[int workerIndex, int dayIndex]
    {
        get { return producedComponents[workerIndex, dayIndex]; }
        set { producedComponents[workerIndex, dayIndex] = value; }
    }

    /// <summary>
    /// Recalculates wages and total components produced for each worker.
    /// </summary>
    /// <param name="pricePerComponent">Price paid per component produced.</param>
    public void UpdateWages(decimal pricePerComponent)
    {
        for (int i = 0; i < CountWorkers; i++)
        {
            int total = 0;
            for (int j = 0; j < CountDays; j++)
            {
                total += this[i, j];
            }

            this[i].TotalComponentsMade = total;
            this[i].TotalWage = total * pricePerComponent;
        }
    }

    /// <summary>
    /// Finds all workers with the highest component output.
    /// Uses overloaded '>' operator to compare workers.
    /// </summary>
    /// <param name="maxComponents">Outputs the maximum number of components produced.</param>
    /// <returns>Array of workers with the highest component output.</returns>
    public Worker[] GetMostProductiveWorker(out int maxComponents) //worker container - not optimal
    {
        Worker best = this[0];
        for (int i = 1; i < CountWorkers; i++)
        {
            if (this[i] > best)
            {
                best = this[i];
            }
        }
        maxComponents = best.TotalComponentsMade;

        Worker[] temp = new Worker[CountWorkers];
        int count = 0;

        for (int i = 0; i < CountWorkers; i++)
        {
            if (this[i].TotalComponentsMade == maxComponents)
            {
                temp[count++] = this[i];
            }
        }

        Worker[] result = new Worker[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = temp[i];
        }

        return result;
    }

    /// <summary>
    /// Determines the day(s) with the least total components produced.
    /// </summary>
    /// <param name="minTotal">Outputs the minimum total components produced in a day.</param>
    /// <returns>Array of day indices (0-based) that had the least production.</returns>
    public int[] GetLeastProductedComponentsDay(out int minTotal)
    {
        minTotal = int.MaxValue;
        int[] leastProductiveDays = new int[CountDays];
        int count = 0;

        for (int day = 0; day < CountDays; day++)
        {
            int daySum = 0;
            for (int worker = 0; worker < CountWorkers; worker++)
            {
                daySum += this[worker, day];
            }
            if (daySum < minTotal)
            {
                minTotal = daySum;
                count = 0;
                leastProductiveDays[count++] = day;
            }
            else if (daySum == minTotal)
            {
                leastProductiveDays[count++] = day;
            }
        }

        int[] result = new int[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = leastProductiveDays[i];
        }
        return result;
    }
}