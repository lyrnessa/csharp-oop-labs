namespace L9
{
    /// <summary>
    /// Class to store data for a single computer.
    /// </summary>
    class Computer
    {
        private string name;
        private double frequency;
        private int memory;
        private double price;
        private string manufacturer;
        /// <summary>
        /// Constructor with parameters to initialize a computer.
        /// </summary>
        /// <param name="name">Computer name.</param>
        /// <param name="frequency">CPU frequency in GHz.</param>
        /// <param name="memory">Memory size in GB.</param>
        /// <param name="price">Price of the computer.</param>
        /// <param name="manufacturer">Manufacturer name.</param>
        public Computer(string name, double frequency, int memory, double price, string manufacturer)
        {
            this.name = name;
            this.frequency = frequency;
            this.memory = memory;
            this.price = price;
            this.manufacturer = manufacturer;
        }
        /// <summary>
        /// Copy constructor to create a new computer as a copy of another.
        /// </summary>
        /// <param name="other">Computer object to copy from.</param>
        public Computer(Computer other)
        {
            name = other.name;
            frequency = other.frequency;
            memory = other.memory;
            price = other.price;
            manufacturer = other.manufacturer;
        }
        /// <summary>Returns the computer name.</summary>
        public string GetName() { return name; }

        /// <summary>Returns the CPU frequency of the computer.</summary>
        public double GetFrequency() { return frequency; }

        /// <summary>Returns the memory size of the computer.</summary>
        public int GetMemory() { return memory; }

        // <summary>Returns the price of the computer.</summary>
        public double GetPrice() { return price; }

        /// <summary>Returns the manufacturer of the computer.</summary>
        public string GetManufacturer() { return manufacturer; }

        /// <summary>Sets the computer name.</summary>
        /// <param name="n">New computer name.</param>
        public void SetName(string n) { name = n; }

        /// <summary>Sets the computer name.</summary>
        /// <param name="n">New computer name.</param>
        public void SetFrequency(double f) { frequency = f; }

        /// <summary>Sets the memory size of the computer.</summary>
        /// <param name="m">New memory size in GB.</param>
        public void SetMemory(int m) { memory = m; }

        /// <summary>Sets the price of the computer.</summary>
        /// <param name="p">New price.</param>
        public void SetPrice(double p) { price = p; }

        /// <summary>Sets the manufacturer of the computer.</summary>
        /// <param name="ma">New manufacturer name.</param>
        public void SetManufacturer(string ma) { manufacturer = ma; }
    }
}