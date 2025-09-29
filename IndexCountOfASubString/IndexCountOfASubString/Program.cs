

/*1.Take two strings as input and check whether the second string is a sub-string of the first or
 * not. If yes, print the number of times occurred in S1 and print the index positions where the string appeared]

 
i/p : S1 = “abcdabcabd”
        S2 = “ab”
o/p: No.of times occurred = 3
        Index positions = 0 4 7
*/


using System;

namespace IndexCountOfASubString
{
    /// <summary>
    /// This class contains logic to check whether the 
    /// second string is a sub-string of the first or not
    /// </summary>
    public class CheckSubStringOrNot
    {
        /// <summary>
        /// Finds the positions where input2 occurs inside input1.
        /// </summary>
        /// <param name="input1">The main string in which to search.</param>
        /// <param name="input2">The substring to search for.</param>
        /// <param name="count">The number of occurrences found (returned by this method).</param>
        /// <returns>Total number of times the substring occurred.</returns>
        public int checkSubstringIndexPositions(string? input1, string? input2, int count) // parameters nullable
        {
            if (string.IsNullOrEmpty(input1) || string.IsNullOrEmpty(input2))
                throw new ArgumentException("Input cannot be null or empty");

            count = 0;
            Console.Write("Index positions : ");

            for (int index1 = 0; index1 <= input1.Length - input2.Length; index1++)
            {
                string tempStorage = "";

                for (int index2 = index1; index2 < index1 + input2.Length; index2++)
                {
                    tempStorage = tempStorage + input1[index2];
                }

                if (tempStorage.Equals(input2))      // check whether both are equal or not
                {
                    Console.Write(index1 + " ");
                    count++;
                }
            }
            return count;
        }
    }

    /// <summary>
    /// Main program class.
    /// </summary>
    class Program
    {
        public static void Main()
        {
            string input1 = Console.ReadLine();
            string input2 = Console.ReadLine();

            int count = 0;

            CheckSubStringOrNot obj = new CheckSubStringOrNot();

            count = obj.checkSubstringIndexPositions(input1, input2, count);
            if (count > 0)
                Console.WriteLine($"\nNo. of times occurred = {count}");
            else
                Console.WriteLine("Substring not found.");
        }
    }
}





/*
using System;

namespace IndexCountOfASubString
{
    /// <summary>
    /// This class contains logic to check whether the 
    /// second string is a sub-string of the first or not
    /// </summary>
    public class CheckSubStringOrNot
    {
        /// <summary>
        /// Finds the positions where input2 occurs inside input1.
        /// </summary>
        /// <param name="input1">The main string in which to search.</param>
        /// <param name="input2">The substring to search for.</param>
        /// <param name="count">The number of occurrences found (returned by this method).</param>
        /// <returns>Total number of times the substring occurred.</returns>
        public int checkSubstringIndexPositions(string? input1, string? input2, int count) // parameters nullable
        {
            if (input1 == null || input2 == null)
                throw new ArgumentNullException("input cannot be null");

            if (input2.Length == 0)
                throw new ArgumentException("Substring cannot be empty");

            count = 0;
            Console.Write("Index positions : ");

            for (int index1 = 0; index1 <= input1.Length - input2.Length; index1++)
            {
                string tempStorage = "";

                for (int index2 = index1; index2 < index1 + input2.Length; index2++)
                {
                    tempStorage = tempStorage + input1[index2];
                }

                if (tempStorage.Equals(input2))      // check whether both are equal or not
                {
                    Console.Write(index1 + " ");
                    count++;
                }
            }
            return count;
        }
    }

    /// <summary>
    /// Main program class.
    /// </summary>
    class Program
    {
        public static void Main()
        {
            string input1 = Console.ReadLine();
            string input2 = Console.ReadLine();

            int count = 0;

            CheckSubStringOrNot obj = new CheckSubStringOrNot();

            count = obj.checkSubstringIndexPositions(input1, input2, count);
            if (count > 0)
                Console.WriteLine($"\nNo. of times occurred = {count}");
            else
                Console.WriteLine("Substring not found.");
        }
    }
}

/*
using System;

namespace assignement1
{
    class Question1
    {
        public static void Main(string[] args)
        {
            string str1 = Console.ReadLine();
            string str2 = Console.ReadLine();
            bool b = str1.Contains(str2);
            if (b)
            {
                int count = 0;
                int index = 0;

                while ((index = str1.IndexOf(str2, index)) != -1)
                {
                    Console.WriteLine(index + " ");
                    count++;
                    index++;
                }

                if (count > 0)
                {
                    Console.WriteLine($"No. of times that substring occurred ={count} ");
                }
                else
                {
                    Console.WriteLine("substring not found.");
                }
            }
        }
    }
}

*/