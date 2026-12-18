namespace L3
{
    /// <summary>
    /// Represents a collection of bank transfers grouped by banks.
    /// Each bank has its own TransfersContainer for storing multiple Transfer objects.
    /// </summary>
    class BankTransfers
    {
        const int CMax = 10; // Maximum number of different banks allowed

        /// <summary>
        /// Names of the banks.
        /// </summary>
        public string[] BankNames;

        /// <summary>
        /// Array of TransfersContainer, one for each bank.
        /// </summary>
        public TransfersContainer[] TransfersPerBank;

        /// <summary>
        /// Actual number of banks currently stored.
        /// </summary>
        public int countBanks;

        /// <summary>
        /// Constructor: initializes bank names and transfer containers.
        /// </summary>
        public BankTransfers()
        {
            countBanks = 0;
            BankNames = new string[CMax];
            TransfersPerBank = new TransfersContainer[CMax];

            for (int i = 0; i < CMax; i++)
            {
                TransfersPerBank[i] = new TransfersContainer(); // Initialize empty container for each bank
            }
        }

        /// <summary>
        /// Returns the index of a bank in the BankNames array.
        /// </summary>
        /// <param name="bank">Bank name to search for</param>
        /// <returns>Index if found, -1 otherwise</returns>
        public int GetBankIndex(string bank)
        {
            for (int i = 0; i < countBanks; i++)
            {
                if (BankNames[i] == bank)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Adds a transfer to the correct bank container.
        /// If the bank is new, it is added to BankNames and a new TransfersContainer is created.
        /// </summary>
        /// <param name="bank">Bank name</param>
        /// <param name="account">Account number</param>
        /// <param name="amount">Transfer amount</param>
        public void AddTransfer(string bank, string account, double amount)
        {
            // Find index of the bank
            int idx = GetBankIndex(bank);

            // If bank does not exist yet, add it
            if (idx == -1)
            {
                idx = countBanks++;
                BankNames[idx] = bank;
                TransfersPerBank[idx] = new TransfersContainer();
            }

            // Add transfer to the bank's container
            TransfersPerBank[idx].Add(new Transfer(bank, account, amount));
        }
    }
}
