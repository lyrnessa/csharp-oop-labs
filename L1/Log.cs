namespace Lab9
{
    /// <summary>
    /// Class to store data for a single log
    /// </summary>
    class Log
    {
        private double length;
        private double diameter;

        /// <summary>Constructor with parameters to initialize log</summary>
        public Log(double length, double diameter)
        {
            this.length = length;
            this.diameter = diameter;
        }

        /// <summary>Returns log length</summary>
        public double GetLogLength() { return length; }

        /// <summary>Returns log diameter</summary>
        public double GetLogDiameter() { return diameter; }

        /// <summary>Sets log length</summary>
        public void SetLogLength(double ll) { length = ll; }

        /// <summary>Sets log diameter</summary>
        public void SetLogDiameter(double d) { diameter = d; }
    }

}
