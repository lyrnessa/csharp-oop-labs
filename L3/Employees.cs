namespace L3
{
    /// <summary>
    /// Container class for storing multiple Employee objects.
    /// Provides methods to add, sort, and remove employees.
    /// </summary>
    class EmployeesContainer
    {
        const int CMax = 100; // Maximum number of employees allowed in the container
        private Employee[] Employees; // Array to store Employee objects

        /// <summary>
        /// Gets the current number of employees in the container.
        /// </summary>
        public int countEmployees { get; private set; }

        /// <summary>
        /// Constructor. Initializes the container and allocates memory for employees.
        /// </summary>
        public EmployeesContainer()
        {
            countEmployees = 0;
            Employees = new Employee[CMax];
        }

        /// <summary>
        /// Indexer to get or set an Employee by index.
        /// </summary>
        /// <param name="i">Index of the employee</param>
        /// <returns>Employee object at the specified index</returns>
        public Employee this[int i]
        {
            get { return Employees[i]; }
            set { Employees[i] = value; }
        }

        /// <summary>
        /// Adds a new employee to the container.
        /// </summary>
        /// <param name="ob">Employee object to add</param>
        public void Add(Employee ob)
        {
            if (countEmployees < CMax)
            {
                Employees[countEmployees++] = ob;
            }
        }

        /// <summary>
        /// Sorts the employees in ascending order by surname, then by name.
        /// Uses the overloaded <= operator in Employee class.
        /// </summary>
        public void Sort()
        {
            for (int i = 0; i < countEmployees - 1; i++)
            {
                Employee min = Employees[i];
                int im = i;
                for (int j = i + 1; j < countEmployees; j++)
                    if (Employees[j] <= min)
                    {
                        min = Employees[j];
                        im = j;
                    }
                Employees[im] = Employees[i];
                Employees[i] = min;
            }
        }
    }
}
