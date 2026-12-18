using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Text;
using System.Linq;

namespace L5
{
    /// <summary>
    /// Program that processes a text file to find words that start and end with the same letter.
    /// For each line, identifies words with the largest number of different letters among matching words
    /// and moves them to the beginning of the line. Results are written to separate output files.
    /// </summary>
    class Program
    {
        const string CFd = "L3_9T.txt";
        const string CFa = "Analysis.txt";
        const string CFr = "Results.txt";

        static void Main(string[] args)
        {
            if (!File.Exists(CFd)) return;

            if (File.Exists(CFr)) File.Delete(CFr);
            if (File.Exists(CFa)) File.Delete(CFa);

            string delimeters = "[\\s,.;:!?()\n\\-]+";
            try
            {
                Process(CFd, delimeters, CFr, CFa);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error occurred: {e.Message}");
                Console.WriteLine($"Stack trace: {e.StackTrace}");
            }
        }

        /// <summary>
        /// Counts the number of unique letters in a word (case-insensitive).
        /// </summary>
        /// <param name="word">The word to analyze</param>
        /// <returns>Number of distinct letters in the word</returns>
        static int CountDifferentLetters(string word)
        {
            return word.ToLower().Distinct().Count();
        }

        /// <summary>
        /// Checks if a word starts and ends with the same letter (case-insensitive).
        /// </summary>
        /// <param name="word">The word to check</param>
        /// <returns>True if first and last letters match, false otherwise</returns>
        static bool Match(string word)
        {
            if (string.IsNullOrEmpty(word)) return false;
            return char.ToLower(word[0]) == char.ToLower(word[word.Length - 1]);
        }

        /// <summary>
        /// Moves a single-letter word to the front of the line, preserving its following delimiter.
        /// Uses searchStart to skip already-moved content at the beginning.
        /// </summary>
        /// <param name="line">Original line</param>
        /// <param name="word">Single letter word to move</param>
        /// <param name="searchStart">Position to start searching from (updated after move)</param>
        /// <returns>Modified line with letter at front</returns>
        static string MoveSingleLetterToFront(string line, string word, ref int searchStart)
        {
            if (string.IsNullOrWhiteSpace(word) || string.IsNullOrWhiteSpace(line))
                return line;

            if (word.Length != 1) //not needed
                return line;

            char targetLetter = word[0];
            int start = -1;

            for (int i = searchStart; i < line.Length; i++)
            {
                if (char.ToLower(line[i]) == char.ToLower(targetLetter))
                {
                    bool isWordStart = (i == 0) || !char.IsLetter(line[i - 1]); //returns true if its the first letter or the char after it isnt letter
                    bool isWordEnd = (i == line.Length - 1) || !char.IsLetter(line[i + 1]); //if last letter --

                    if (isWordStart && isWordEnd)
                    {
                        start = i;
                        break;
                    }
                }
            }

            if (start == -1) return line;

            int delimiterEnd = start + 1;
            while (delimiterEnd < line.Length && !char.IsLetter(line[delimiterEnd])) //capture delimiters after it
            {
                delimiterEnd++;
            }

            string letterWithDelimiters = line.Substring(start, delimiterEnd - start); //extract letter with delimiters
            string remaining = line.Remove(start, delimiterEnd - start); //remove it from original line

            searchStart = searchStart + letterWithDelimiters.Length; //update searchStart

            return letterWithDelimiters + remaining; // returns edited line
        }

        /// <summary>
        /// Moves a multi-letter word to the front of the line, preserving its following delimiter.
        /// Uses searchStart to skip already-moved content at the beginning.
        /// </summary>
        /// <param name="line">Original line</param>
        /// <param name="word">Word to move</param>
        /// <param name="searchStart">Position to start searching from (updated after move)</param>
        /// <returns>Modified line with word at front</returns>
        static string MoveWordToFront(string line, string word, ref int searchStart)
        {
            if (string.IsNullOrEmpty(word) || string.IsNullOrEmpty(line))
                return line;

            int start = searchStart;

            while (start < line.Length)
            {
                int found = line.IndexOf(word, start);
                if (found == -1) return line; //word not found

                bool isWordStart = (found == 0) || !char.IsLetter(line[found - 1]); //check if char before is not letter or start of the line
                bool isWordEnd = (found + word.Length >= line.Length) ||
                                 !char.IsLetter(line[found + word.Length]); //check if char after is not letter or end of the line

                if (isWordStart && isWordEnd)
                {
                    start = found; //save position
                    break;
                }

                start = found + 1; //check further
            }

            if (start >= line.Length) return line; // past eof reached without finding

            int delimiterEnd = start + word.Length; //include the word
            while (delimiterEnd < line.Length && !char.IsLetter(line[delimiterEnd])) //capture delimiters after it
            {
                delimiterEnd++;
            }

            string wordWithDelimiter = line.Substring(start, delimiterEnd - start); //extract word with delimiters
            string newLine = line.Remove(start, delimiterEnd - start); //remove it from original line

            searchStart = searchStart + wordWithDelimiter.Length; //update search position

            return newLine.Insert(0, wordWithDelimiter); //insert at front (edited line)
        }

        /// <summary>
        /// Processes the input file to find words starting and ending with the same letter.
        /// Moves words with the maximum number of different letters to the beginning of each line.
        /// Writes results to output file and analysis to analysis file in table format.
        /// </summary>
        /// <param name="file">Input file path</param>
        /// <param name="delimeters">Regex pattern for word delimiters</param>
        /// <param name="resultFile">Output file path for modified text</param>
        /// <param name="analysisFile">Output file path for analysis table</param>
        static void Process(string file, string delimeters, string resultFile, string analysisFile)
        {
            using (StreamWriter fra = new StreamWriter(analysisFile, true))
            using (StreamWriter fr = new StreamWriter(resultFile, true))
            using (StreamReader reader = new StreamReader(file, Encoding.UTF8))
            {
                string top = new string('-', 42);
                fra.WriteLine(top);
                fra.WriteLine($"| {"Line Number",-12} | {"Word",-22} |");
                fra.WriteLine(top);

                string line;
                int lineNr = 0;

                while ((line = reader.ReadLine()) != null)
                {
                    lineNr++;
                    string currentLine = line;
                    string[] words = Regex.Split(line, delimeters);

                    int maxDifferentLetters = 0;
                    foreach (string word in words) //find max different letters count
                    {
                        if (!string.IsNullOrEmpty(word) && Match(word))
                        {
                            int letterCount = CountDifferentLetters(word);
                            if (letterCount > maxDifferentLetters)
                            {
                                maxDifferentLetters = letterCount;
                            }
                        }
                    }

                    int searchStart = 0;
                    bool wordProcessed = false;

                    foreach (string word in words)
                    {
                        if (!string.IsNullOrEmpty(word) &&
                            Match(word) &&
                            CountDifferentLetters(word) == maxDifferentLetters)
                        {
                            if (word.Length == 1)
                            {
                                currentLine = MoveSingleLetterToFront(currentLine, word, ref searchStart);
                            }
                            else
                            {
                                currentLine = MoveWordToFront(currentLine, word, ref searchStart);
                            }

                            fra.WriteLine($"| {lineNr,-12} | {word,-22} |");
                            wordProcessed = true;
                        }
                    }

                    if (!wordProcessed) //no matching words found
                    {
                        fra.WriteLine($"| {lineNr,-12} | {"-",-22} |");
                    }
                    fra.WriteLine(top);

                    fr.WriteLine(currentLine);
                }
            }
        }
    }
}