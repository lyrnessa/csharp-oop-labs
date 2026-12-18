namespace L3
{
    /// <summary>
    /// Represents a single bank transfer for an employee.
    /// Contains bank name, account number, and transfer amount.
    /// </summary>
    class Transfer
    {
        /// <summary>
        /// Name of the bank where the transfer will be made.
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// Employee's account number for the transfer.
        /// </summary>
        public string AccountNumber { get; set; }

        /// <summary>
        /// Amount of money to transfer. Can be 0 if no transfer.
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// Constructor to initialize a transfer with bank, account, and amount.
        /// </summary>
        /// <param name="bank">Bank name</param>
        /// <param name="account">Account number</param>
        /// <param name="amount">Transfer amount</param>
        public Transfer(string bank, string account, double amount)
        {
            BankName = bank;
            AccountNumber = account;
            Amount = amount;
        }
    }
}
