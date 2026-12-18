/// <summary>
/// Represents a fixed-size one-dimensional container for storing Worker objects.
/// Provides functionality to add new workers and access them via indexer.
/// </summary>
class WorkerContainer
{
    /// <summary>Maximum number of workers allowed in the container.</summary>
    private const int CMaxWorkers = 100;

    /// <summary>Array used to store Worker objects.</summary>
    private Worker[] workers;

    /// <summary>Current number of workers in the container.</summary>
    public int CountWorkers { get; private set; }

    /// <summary>
    /// Initializes the worker container and prepares storage for up to 100 workers.
    /// </summary>
    /// <param name="countWorkers">Initial number of workers to set (default is 0).</param>
    public WorkerContainer(int countWorkers = 0)
    {
        CountWorkers = countWorkers;
        workers = new Worker[CMaxWorkers];
    }

    /// <summary>
    /// Indexer for accessing a worker at a given index.
    /// </summary>
    /// <param name="index">Index of the worker.</param>
    /// <returns>The Worker object at the specified index.</returns>
    public Worker this[int index]
    {
        get { return workers[index]; }
        set { workers[index] = value; }
    }

    /// <summary>
    /// Adds a new worker to the container if space is available.
    /// </summary>
    /// <param name="worker">Worker to add.</param>
    public void AddWorker(Worker worker) //deep copy needed
    {
        if (CountWorkers < CMaxWorkers)
        {
            workers[CountWorkers++] = worker;
        }
    }
}