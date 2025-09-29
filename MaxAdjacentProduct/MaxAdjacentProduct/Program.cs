using System;
using System.Linq;   // Needed for input validation (char.IsDigit with LINQ)

namespace MaxAdjacentProduct
{
    /// <summary>
    /// Finds the maximum product of four consecutive digits in the given numeric string.
    /// </summary>
    public class MaximumAdjacent
    {
        /// <param name="input">The input string containing digits.</param>
        /// <returns>
        /// The maximum product of any four adjacent digits in the string.
        /// </returns>
        /// <remarks>
        /// Example:
        /// Input: "1234568987"
        /// Output: 4032 (from 8*9*8*7)
        /// </remarks>
        /// <exception cref="ArgumentException">
        /// Thrown when the input string is null, less than 4 characters long,
        /// or contains non-digit characters.
        /// </exception>
        public int FindMaxProduct(string input)
        {
            // Input validation moved here
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Input cannot be empty or whitespace.");

            if (input.Length < 4)
                throw new ArgumentException("Input must be at least 4 digits long.");

            if (!input.All(char.IsDigit))
                throw new ArgumentException("Input must contain only digits.");

            int maxProduct = 0; // Set to 0 to handle cases like "0000"

            // Iterate through each possible group of 4 digits
            for (int index = 0; index <= input.Length - 4; index++)
            {
                int product = 1;

                for (int index2 = index; index2 < index + 4; index2++)
                {
                    int digit = input[index2] - '0'; // Convert char to int
                    product *= digit;
                }

                if (product > maxProduct)
                {
                    maxProduct = product;
                }
            }

            return maxProduct;
        }
    }

    /// <summary>
    /// The entry point of the application. Reads input from the user
    /// and computes the maximum product of 4 adjacent digits.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method where execution begins.
        /// </summary>
        /// <param name="args">Command-line arguments (not used).</param>
        static void Main(string[] args)
        {
            Console.Write("Enter a numeric string: ");
            string input = Console.ReadLine();

            // Validate input before processing
            if (string.IsNullOrWhiteSpace(input) || input.Length < 4 || !input.All(char.IsDigit))
            {
                throw new ArgumentException("Input must be at least 4 digits long and contain only numbers.");
            }

            MaximumAdjacent obj = new MaximumAdjacent();
            int result = obj.FindMaxProduct(input);

            Console.WriteLine($"The maximum product is: {result}");
        }
    }
}
























/*using System;
using System.Linq;   // Needed for input validation (char.IsDigit with LINQ)

namespace MaxAdjacentProduct
{
    /// <summary>
    /// Finds the maximum product of four consecutive digits in the given numeric string.
    /// </summary>
   public class MaximumAdjacent
    {
      
        /// <param name="input">The input string containing digits.</param>
        /// <returns>
        /// The maximum product of any four adjacent digits in the string.
        /// </returns>
        /// <remarks>
        /// Example:
        /// Input: "1234568987"
        /// Output: 4032 (from 8*9*8*7)
        /// </remarks>
        /// <exception cref="ArgumentException">
        /// Thrown when the input string is null, less than 4 characters long,
        /// or contains non-digit characters.
        /// </exception>
        public int FindMaxProduct(string input)
        {
            int maxProduct = 1;

            // Iterate through each possible group of 4 digits
            for (int index = 0; index <= input.Length - 4; index++)
            {
                int product = 1;

                for (int index2 = index; index2 < index + 4; index2++)
                {
                    int digit = input[index2] - '0'; // Convert char to int
                    product *= digit;
                }

                if (product > maxProduct)
                {
                    maxProduct = product;
                }
            }

            return maxProduct;
        }
    }

    /// <summary>
    /// The entry point of the application. Reads input from the user
    /// and computes the maximum product of 4 adjacent digits.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method where execution begins.
        /// </summary>
        /// <param name="args">Command-line arguments (not used).</param>
        static void Main(string[] args)
        {
            Console.Write("Enter a numeric string: ");
            string input = Console.ReadLine();

            // Validate input before processing
            if (string.IsNullOrWhiteSpace(input) || input.Length < 4 || !input.All(char.IsDigit))
            {
                throw new ArgumentException("Input must be at least 4 digits long and contain only numbers.");
            }

            MaximumAdjacent obj = new MaximumAdjacent();
            int result = obj.FindMaxProduct(input);

            Console.WriteLine($"The maximum product is: {result}");
        }
    }
}
*/