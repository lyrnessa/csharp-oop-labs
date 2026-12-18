namespace L3
{
    /// <summary>
    /// Container class for storing coefficients of a single employee.
    /// </summary>
    class CoefficientsContainer
    {
        const int CMax = 100; // Maximum number of coefficients allowed in the container
        private double[] ArrayOfCoefficients; // Array to store coefficient values

        /// <summary>
        /// Gets the current number of coefficients in the container.
        /// </summary>
        public int countCoefficients { get; private set; }

        /// <summary>
        /// Constructor. Initializes the container and allocates memory for coefficients.
        /// </summary>
        public CoefficientsContainer()
        {
            countCoefficients = 0;
            ArrayOfCoefficients = new double[CMax];
        }

        /// <summary>
        /// Indexer to get or set a coefficient by index.
        /// </summary>
        /// <param name="i">Index of the coefficient</param>
        /// <returns>Coefficient value at the specified index</returns>
        public double this[int i]
        {
            get { return ArrayOfCoefficients[i]; }
            set { ArrayOfCoefficients[i] = value; }
        }

        /// <summary>
        /// Adds a new coefficient to the container.
        /// </summary>
        /// <param name="coef">Coefficient value to add</param>
        public void Add(double coef)
        {
            if (countCoefficients < CMax)
            {
                ArrayOfCoefficients[countCoefficients++] = coef;
            }
        }
    }
}
