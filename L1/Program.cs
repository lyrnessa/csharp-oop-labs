// TASK: Create a class Plank to store the variables for plank type (numerical representation), length and width. There
// are three types of planks in the store. Find which type of planks are the longest and which are the widest. If
// multiple such plank types exist, print types of all such planks.
// In class Plank add a variable to store tree type data (string: 1-oak, 2-pine, 3-birch). Create class Log log length and diameter data. How many planks of each type can be cut out from one log?
// to store
// In class Log implement Set() method that would allow to change the size of the log – length and diameter.
// Which blanks can be cut out the most if diameter of log is increased by x cm?

using System;
//using System.Linq;
namespace Lab9
{
    /// <summary>
    /// Primary class to execute calculations with logs and planks
    /// </summary>
    class Program
    {
        /// <summary>
        /// Reads plank data from keyboard
        /// </summary>
        /// <returns>Plank object with entered parameters</returns>
        static Plank InputPlank()
        {
            Console.Write("Enter type: ");
            int t = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter length (m): ");
            double l = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter width (m): ");
            double w = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter tree type: ");
            string tt = Console.ReadLine()!;

            return new Plank(t, l, w, tt);
        }

        /// <summary>
        /// Reads log data from keyboard
        /// </summary>
        /// <returns>Log object with entered parameters</returns>
        static Log InputLog()
        {
            Console.WriteLine("Input the log data:");
            Console.Write("Enter length (m): ");
            double l = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter diameter (m): ");
            double d = Convert.ToDouble(Console.ReadLine());

            return new Log(l, d);
        }

        /// <summary>
        /// Displays initial data of planks and log in table format
        /// </summary>
        /// <param name="p1">First plank</param>
        /// <param name="p2">Second plank</param>
        /// <param name="p3">Third plank</param>
        /// <param name="l1">Log</param>
        static void DisplayInitialData(Plank p1, Plank p2, Plank p3, Log l1)
        {
            Console.WriteLine("Initial plank data:");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("| Plank Type | Length(m) | Width (m) | Tree Type |");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("| {0,-10} | {1,10:f2} | {2,8:f2} | {3,-9} |", p1.GetTypeNumber(), p1.GetLength(), p1.GetWidth(), p1.GetTreeType());
            Console.WriteLine("| {0,-10} | {1,10:f2} | {2,8:f2} | {3,-9} |", p2.GetTypeNumber(), p2.GetLength(), p2.GetWidth(), p2.GetTreeType());
            Console.WriteLine("| {0,-10} | {1,10:f2} | {2,8:f2} | {3,-9} |", p3.GetTypeNumber(), p3.GetLength(), p3.GetWidth(), p3.GetTreeType());
            Console.WriteLine("-------------------------------------------");

            Console.WriteLine("Log data:");
            Console.WriteLine("---------------------------");
            Console.WriteLine("| Length (m) | Diameter (m) |");
            Console.WriteLine("---------------------------");
            Console.WriteLine("| {0,10:f2} | {1,12:f2} |", l1.GetLogLength(), l1.GetLogDiameter());
            Console.WriteLine("---------------------------");
        }

        /// <summary>
        /// Finds the maximum plank length among three planks
        /// </summary>
        /// <param name="p1">First plank</param>
        /// <param name="p2">Second plank</param>
        /// <param name="p3">Third plank</param>
        /// <returns>Maximum length</returns>
        static double FindLongest(Plank p1, Plank p2, Plank p3)
        {
            double MaxL = p1.GetLength();
            if (p2.GetLength() > MaxL) MaxL = p2.GetLength();
            if (p3.GetLength() > MaxL) MaxL = p3.GetLength();
            return MaxL;
        }

        /// <summary>
        /// Finds the maximum plank width among three planks
        /// </summary>
        /// <param name="p1">First plank</param>
        /// <param name="p2">Second plank</param>
        /// <param name="p3">Third plank</param>
        /// <returns>Maximum width</returns>
        static double FindWidest(Plank p1, Plank p2, Plank p3)
        {
            double MaxW = p1.GetWidth();
            if (p2.GetWidth() > MaxW) MaxW = p2.GetWidth();
            if (p3.GetWidth() > MaxW) MaxW = p3.GetWidth();
            return MaxW;
        }

        /// <summary>
        /// Prints info that given plank has the longest length
        /// </summary>
        /// <param name="p">Plank object</param>
        static void LongestDisplay(Plank p)
        {
            Console.WriteLine($"Type {p.GetTypeNumber()} has the longest planks");
        }

        /// <summary>
        /// Prints info that given plank has the widest width
        /// </summary>
        /// <param name="p">Plank object</param>
        static void WidestDisplay(Plank p)
        {
            Console.WriteLine($"Type {p.GetTypeNumber()} has the widest planks");
        }

        /// <summary>
        /// Reads value to increase log diameter
        /// </summary>
        /// <returns>Increase size in centimetres</returns>
        static double ChangeLog()
        {
            Console.Write("Size of increase (m): ");
            double x = Convert.ToDouble(Console.ReadLine());
            return x;
        }

        /// <summary>
        /// Calculates how many planks of given type can be cut from log
        /// </summary>
        /// <param name="p">Plank</param>
        /// <param name="l">Log</param>
        /// <returns>Number of planks</returns>
        static int PlankCount(Plank p, Log l)
        {
            double radius = l.GetLogDiameter() / 2.0;
            double plankArea = p.GetLength() * p.GetWidth();
            double logArea = 2 * Math.PI * radius * l.GetLogLength();
            int c = (int)(logArea / plankArea);
            return c;
            // int cc = (int)(2 * Math.PI * radius / p.GetWidth()) * (int)(l.GetLogLength() / p.GetLength()); //more precise solution
        }

        /// <summary>
        /// Finds and displays which plank type can be cut the most
        /// </summary>
        /// <param name="count1">Number of first plank type</param>
        /// <param name="count2">Number of second plank type</param>
        /// <param name="count3">Number of third plank type</param>
        /// <param name="p1">First plank</param>
        /// <param name="p2">Second plank</param>
        /// <param name="p3">Third plank</param>
        static void FindMaxPlanks(int count1, int count2, int count3, Plank p1, Plank p2, Plank p3)
        {
            int maxCount = Math.Max(count1, Math.Max(count2, count3));

            if (count1 == maxCount) Console.WriteLine($"Type {p1.GetTypeNumber()} planks can be cut out the most");
            if (count2 == maxCount) Console.WriteLine($"Type {p2.GetTypeNumber()} planks can be cut out the most");
            if (count3 == maxCount) Console.WriteLine($"Type {p3.GetTypeNumber()} planks can be cut out the most");
        }

        /// <summary>
        /// Calculates and prints how many planks of each type can be cut from log
        /// </summary>
        /// <param name="p1">First plank</param>
        /// <param name="p2">Second plank</param>
        /// <param name="p3">Third plank</param>
        /// <param name="l1">Log</param>
        /// <param name="message">Message before output</param>
        static void PrintPlankCounts(Plank p1, Plank p2, Plank p3, Log l1, string message)
        {
            int count1 = PlankCount(p1, l1);
            int count2 = PlankCount(p2, l1);
            int count3 = PlankCount(p3, l1);

            Console.WriteLine(message);
            Console.WriteLine($"{count1} of the {p1.GetTypeNumber()} type planks ({p1.GetTreeType()}) can be cut from one log");
            Console.WriteLine($"{count2} of the {p2.GetTypeNumber()} type planks ({p2.GetTreeType()}) can be cut from one log");
            Console.WriteLine($"{count3} of the {p3.GetTypeNumber()} type planks ({p3.GetTreeType()}) can be cut from one log");

            FindMaxPlanks(count1, count2, count3, p1, p2, p3);
        }
        /// <summary>
        /// Main entry point of the program
        /// </summary>
        /// <param name="args">Command line arguments</param>
        static void Main(string[] args)
        {
            Plank p1 = InputPlank();
            Plank p2 = InputPlank();
            Plank p3 = InputPlank();

            Log l1 = InputLog();

            DisplayInitialData(p1, p2, p3, l1);

            double MaxL = FindLongest(p1, p2, p3);
            double MaxW = FindWidest(p1, p2, p3);
            if (p1.GetLength() == MaxL) LongestDisplay(p1);
            if (p2.GetLength() == MaxL) LongestDisplay(p2);
            if (p3.GetLength() == MaxL) LongestDisplay(p3);
            if (p1.GetWidth() == MaxW) WidestDisplay(p1);
            if (p2.GetWidth() == MaxW) WidestDisplay(p2);
            if (p3.GetWidth() == MaxW) WidestDisplay(p3);

            PrintPlankCounts(p1, p2, p3, l1, "\nInitial plank cutting results:");

            double x = ChangeLog();
            l1.SetLogDiameter(l1.GetLogDiameter() + x);

            PrintPlankCounts(p1, p2, p3, l1, "\nAfter increasing diameter:");
        }
    }
}
