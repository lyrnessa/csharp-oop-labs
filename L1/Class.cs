namespace Lab9
{
    /// <summary>
    /// Class to store data for a single plank
    /// </summary>
    class Plank
    {
        private int type;
        private double length;
        private double width;
        private string treeType;

        /// <summary>
        /// Constructor with parameters to initialize a plank
        /// </summary>
        public Plank(int type, double length, double width, string treeType)
        {
            this.type = type;
            this.length = length;
            this.width = width;
            this.treeType = treeType;
        }

        /// <summary>Returns plank type number</summary>
        public int GetTypeNumber() { return type; }

        /// <summary>Returns plank length</summary>
        public double GetLength() { return length; }

        /// <summary>Returns plank width</summary>
        public double GetWidth() { return width; }

        /// <summary>Returns tree type of plank</summary>
        public string GetTreeType() { return treeType; }

        /// <summary>Sets plank type number</summary>
        public void SetTypeNumber(int t) { type = t; }

        /// <summary>Sets plank length</summary>
        public void SetLength(double l) { length = l; }

        /// <summary>Sets plank width</summary>
        public void SetWidth(double w) { width = w; }

        /// <summary>Sets tree type of plank</summary>
        public void SetTreeType(string tt) { treeType = tt; }
    }
}
