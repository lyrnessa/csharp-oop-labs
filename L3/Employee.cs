namespace L3
{
    /// <summary>
    /// Represents a single employee with name, bank details, and project contribution coefficients.
    /// </summary>
    class Employee
    {
        /// <summary>Employee's surname</summary>
        public string Surname { get; set; }

        /// <summary>Employee's name</summary>
        public string Name { get; set; }

        /// <summary>Bank name for transfer</summary>
        public string BankName { get; set; }

        /// <summary>Bank account number for transfer</summary>
        public string AccountNumber { get; set; }

        /// <summary>Container for storing contribution coefficients per project</summary>
        private CoefficientsContainer Coefficients;

        /// <summary>
        /// Constructor initializing employee details
        /// </summary>
        public Employee(string surname, string name, string bank, string account)
        {
            this.Surname = surname;
            this.Name = name;
            this.BankName = bank;
            this.AccountNumber = account;
            Coefficients = new CoefficientsContainer();
        }

        /// <summary>
        /// Adds a contribution coefficient for a project
        /// </summary>
        /// <param name="coef">Contribution as double</param>
        public void AddCoefficient(double coef)
        {
            this.Coefficients.Add(coef);
        }

        /// <summary>
        /// Returns the number of coefficients stored
        /// </summary>
        public int CoefficientsCount
        {
            get
            {
                return Coefficients.countCoefficients;
            }
        }

        /// <summary>
        /// Indexer to access a specific coefficient
        /// </summary>
        public double this[int i]
        {
            get { return Coefficients[i]; }
        }

        /// <summary>
        /// Returns formatted string of employee details and coefficients
        /// </summary>
        public override string ToString()
        {
            string line;
            line = string.Format("{0,-12} {1,-9} {2,-10} {3,-10}", Surname, Name, BankName, AccountNumber);
            line += " ";
            for (int i = 0; i < Coefficients.countCoefficients; i++)
            {
                line += string.Format("{0,6:F2}", this[i]) + " "; // properly formatted double with 2 decimals
            }
            return line;
        }

        /// <summary>
        /// Overloaded operator <= for sorting by surname then name (ascending)
        /// </summary>
        public static bool operator <=(Employee employee1, Employee employee2)
        {
            int p = string.Compare(employee1.Surname, employee2.Surname, StringComparison.CurrentCulture);
            int v = string.Compare(employee1.Name, employee2.Name, StringComparison.CurrentCulture);
            return (p < 0 || (p == 0 && v < 0));
        }

        /// <summary>
        /// Overloaded operator >= for sorting by surname then name (descending)
        /// </summary>
        public static bool operator >=(Employee employee1, Employee employee2)
        {
            int p = string.Compare(employee1.Surname, employee2.Surname, StringComparison.CurrentCulture);
            int v = string.Compare(employee1.Name, employee2.Name, StringComparison.CurrentCulture);
            return (p > 0 || (p == 0 && v > 0));
        }

        /// <summary>
        /// Overloaded operator ! can be used to check if the employee has a coefficient less than 9
        /// (you might use it for filtering high performers)
        /// </summary>
        public static bool operator !(Employee c1)
        {
            for (int i = 0; i < c1.Coefficients.countCoefficients; i++)
            {
                if (c1.Coefficients[i] < 9)
                    return true; // returns true if any coefficient < 9
            }
            return false;
        }
    }
}
