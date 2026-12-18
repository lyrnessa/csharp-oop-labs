namespace L3
{
    /// <summary>
    /// Container class to store multiple Transfer objects.
    /// Implements a fixed-size array and provides indexing, adding, and sorting methods.
    /// </summary>
    class TransfersContainer
    {
        const int CMax = 100; // Maximum number of transfers that can be stored

        private Transfer[] Transfers; // Array to store Transfer objects

        /// <summary>
        /// Actual number of transfers currently in the container
        /// </summary>
        public int countTransfers { get; private set; }

        /// <summary>
        /// Constructor: initializes the array and sets count to 0
        /// </summary>
        public TransfersContainer()
        {
            countTransfers = 0;
            Transfers = new Transfer[CMax];
        }

        /// <summary>
        /// Indexer to access or modify transfers at a given index
        /// </summary>
        public Transfer this[int i]
        {
            get { return Transfers[i]; }
            set { Transfers[i] = value; }
        }

        /// <summary>
        /// Adds a new Transfer to the container if there is space
        /// </summary>
        /// <param name="t">Transfer object to add</param>
        public void Add(Transfer t)
        {
            if (countTransfers < CMax)
                Transfers[countTransfers++] = t;
        }

        /// <summary>
        /// Sorts transfers in the container by AccountNumber in ascending order.
        /// Uses Selection Sort to satisfy project requirements.
        /// </summary>
        public void SortByAccount()
        {
            for (int i = 0; i < countTransfers - 1; i++)
            {
                Transfer min = Transfers[i];
                int im = i;
                for (int j = i + 1; j < countTransfers; j++)
                {
                    // Compare account numbers using string comparison
                    if (string.Compare(Transfers[j].AccountNumber, min.AccountNumber, StringComparison.CurrentCulture) < 0)
                    {
                        min = Transfers[j];
                        im = j;
                    }
                }
                // Swap
                Transfers[im] = Transfers[i];
                Transfers[i] = min;
            }
        }
    }
}
