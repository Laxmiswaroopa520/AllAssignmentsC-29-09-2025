using System;
using System.Linq;

namespace AdditionOfTwoFloats
{
    /// <summary>
    /// Provides functionality to convert float numbers to binary (IEEE 754)
    /// and perform addition using binary representation.
    /// </summary>
    public class FloatAddition
    {
        /// <summary>
        /// Converts a float value to its 32-bit IEEE 754 binary representation.
        /// </summary>
        /// <param name="value">The float value to convert.</param>
        /// <returns>32-bit binary string representing the float.</returns>
        public string FloatToBinary(float value)
        {
            int signBit = value < 0 ? 1 : 0;
            float absoluteValue = Math.Abs(value);

            if (absoluteValue == 0)
            {
                return new string('0', 32);
            }

            int exponent = 0;

            while (absoluteValue >= 2.0f)
            {
                absoluteValue /= 2.0f;
                exponent++;
            }

            while (absoluteValue < 1.0f)
            {
                absoluteValue *= 2.0f;
                exponent--;
            }

            int biasedExponent = exponent + 127;

            absoluteValue -= 1.0f;

            string mantissaBits = "";
            for (int index = 0; index < 23; index++)
            {
                absoluteValue *= 2;
                if (absoluteValue >= 1.0f)
                {
                    mantissaBits += "1";
                    absoluteValue -= 1.0f;
                }
                else
                {
                    mantissaBits += "0";
                }
            }

            string exponentBits = Convert.ToString(biasedExponent, 2).PadLeft(8, '0');

            return signBit.ToString() + exponentBits + mantissaBits;
        }

        /// <summary>
        /// Converts a 32-bit IEEE 754 binary string back to a float using BitConverter.
        /// </summary>
        public float BinaryToFloat(string binary)
        {
            if (binary.Length != 32)
                throw new ArgumentException("Binary string must be 32 bits long.");

            byte[] bytes = new byte[4];

            for (int i = 0; i < 4; i++)
            {
                string byteString = binary.Substring(i * 8, 8);
                bytes[i] = Convert.ToByte(byteString, 2);
            }

            if (BitConverter.IsLittleEndian)
                Array.Reverse(bytes);

            return BitConverter.ToSingle(bytes, 0);
        }

        /// <summary>
        /// Extracts the exponent, mantissa, and sign from a 32-bit IEEE 754 binary string.
        /// </summary>
        public void ExtractExponentMantisa(string binary, out int exponent, out float mantissa, out int sign)
        {
            sign = binary[0] == '1' ? -1 : 1;

            string exponentBits = binary.Substring(1, 8);
            exponent = Convert.ToInt32(exponentBits, 2) - 127;

            string mantissaBits = binary.Substring(9, 23);
            mantissa = 1; // implicit leading 1         

            for (int index = 0; index < mantissaBits.Length; index++)
            {
                if (mantissaBits[index] == '1')
                {
                    mantissa += (float)Math.Pow(2, -(index + 1));
                }
            }
        }

        /// <summary>
        /// Adds two float numbers using IEEE 754 binary representation.
        /// </summary>
        public float Add(float float1, float float2)
        {
            // Convert floats to binary
            string binary1 = FloatToBinary(float1);
            string binary2 = FloatToBinary(float2);

            // Extract exponent, mantissa, and sign
            ExtractExponentMantisa(binary1, out int exponent1, out float mantissa1, out int sign1);
            ExtractExponentMantisa(binary2, out int exponent2, out float mantissa2, out int sign2);

            // Align exponents
            if (exponent1 > exponent2)
            {
                mantissa2 /= (float)Math.Pow(2, exponent1 - exponent2);
                exponent2 = exponent1;
            }
            else if (exponent2 > exponent1)
            {
                mantissa1 /= (float)Math.Pow(2, exponent2 - exponent1);
                exponent1 = exponent2;
            }

            // Add mantissas according to sign
            float resultMantissa = sign1 * mantissa1 + sign2 * mantissa2;
            int resultSign = resultMantissa >= 0 ? 1 : -1;
            resultMantissa = Math.Abs(resultMantissa);

            // Normalize result
            int resultExponent = exponent1;
            while (resultMantissa >= 2) { resultMantissa /= 2; resultExponent++; }
            while (resultMantissa < 1 && resultMantissa != 0) { resultMantissa *= 2; resultExponent--; }

            return resultSign * resultMantissa * (float)Math.Pow(2, resultExponent);
        }

        /// <summary>
        /// Main program demonstrating float to binary conversion, addition, and binary back to float.
        /// </summary>
        public static void Main()
        {
            FloatAddition obj = new FloatAddition();

            Console.Write("Enter float number 1: ");
            float number1 = float.Parse(Console.ReadLine());
            string binary1 = obj.FloatToBinary(number1);
            obj.ExtractExponentMantisa(binary1, out int exponent1, out float mantissa1, out int signBit1);
            Console.WriteLine($"1st Binary: {binary1}  Exponent: {exponent1}  Mantissa: {mantissa1}  Sign: {signBit1}");

            Console.Write("Enter float number 2: ");
            float number2 = float.Parse(Console.ReadLine());
            string binary2 = obj.FloatToBinary(number2);
            obj.ExtractExponentMantisa(binary2, out int exponent2, out float mantissa2, out int signBit2);
            Console.WriteLine($"2nd Binary: {binary2}  Exponent: {exponent2}  Mantissa: {mantissa2}  Sign: {signBit2}");

            float result = obj.Add(number1, number2);
            Console.WriteLine($"\nResult of addition: {result}");
            Console.WriteLine($"Resultant binary: {obj.FloatToBinary(result)}");

            float reconstructed = obj.BinaryToFloat(obj.FloatToBinary(result));
            Console.WriteLine($"Reconstructed float from binary: {reconstructed}");
        }
    }
}






























/*
using System;

namespace AdditionOfTwoFloats
{
    /// <summary>
    /// Provides functionality to convert float numbers to binary (IEEE 754)
    /// and perform addition using binary representation.
    /// </summary>
    public class FloatAddition
    {
        /// <summary>
        /// Converts a float value to its 32-bit IEEE 754 binary representation.
        /// </summary>
        /// <param name="value">The float value to convert.</param>
        /// <returns>32-bit binary string representing the float.</returns>
        public string FloatToBinary(float value)
        {
            // Determine the sign (0 = positive, 1 = negative)
            int signBit = value < 0 ? 1 : 0;            // determining the sign 0=+ve,1=-ve
            float absoluteValue = Math.Abs(value);

            // Handle special case for zero
            if (absoluteValue == 0)
            {
                return new string('0', 32);             // 32-bit zero
            }

            int exponent = 0;                           // Normalize the float to get exponent and fractional part

            while (absoluteValue >= 2.0f)               // Bring the number into range [1.0, 2.0)
            {
                absoluteValue /= 2.0f;
                exponent++;
            }

            while (absoluteValue < 1.0f)
            {
                absoluteValue *= 2.0f;
                exponent--;
            }

            int biasedExponent = exponent + 127;        // Apply IEEE 754 bias for single-precision (127)

            absoluteValue = absoluteValue - 1.0f;       // 1.4375 → mantissa = 0.4375..Build mantissa (fractional part after removing leading 1)

            string mantissaBits = "";
            for (int index = 0; index < 23; index++)
            {
                absoluteValue *= 2;
                if (absoluteValue >= 1.0f)
                {
                    mantissaBits += "1";
                    absoluteValue -= 1.0f;
                }
                else
                {
                    mantissaBits += "0";
                }
            }

            // Convert exponent to binary string (8 bits)
            string exponentBits = Convert.ToString(biasedExponent, 2).PadLeft(8, '0');

            // Combine everything into a 32-bit IEEE 754 string
            return signBit.ToString() + exponentBits + mantissaBits;
        }

        /// <summary>
        /// Extracts the exponent, mantissa, and sign from a 32-bit IEEE 754 binary string.
        /// </summary>
        /// <param name="binary">The 32-bit binary string.</param>
        /// <param name="exponent">Output exponent after removing bias.</param>
        /// <param name="mantissa">Output mantissa (with implicit leading 1).</param>
        /// <param name="sign">Output sign (1 for positive, -1 for negative).</param>
        public void ExtractExponentMantisa(string binary, out int exponent, out float mantissa, out int sign)
        {
            sign = binary[0] == '1' ? -1 : 1;

            string exponentBits = binary.Substring(1, 8);
            exponent = Convert.ToInt32(exponentBits, 2) - 127;              // suppose 129-127=2 actual exponent

            string mantissaBits = binary.Substring(9, 23);
            mantissa = 1; // implicit 1         //value=(−1)sign×1.fraction×2exponent    1.4375

            //the leading 1.before the fractional bits.        //This is called the implicit leading 1 (or hidden bit).     
            for (int index = 0; index < mantissaBits.Length; index++)
            {
                if (mantissaBits[index] == '1')
                {
                    mantissa = mantissa + (float)Math.Pow(2, -(index + 1));         //1+0.4375==1.4375
                }
            }
        }

        /// <summary>
        /// Adds two float numbers using IEEE 754 binary representation.
        /// </summary>
        /// <param name="a">First float number.</param>
        /// <param name="b">Second float number.</param>
        /// <returns>Result of the addition as float.</returns>
        public float Add(float a, float b)
        {
            // Convert floats to binary
            string binA = FloatToBinary(a);
            string binB = FloatToBinary(b);

            // Extract exponent, mantissa, and sign
            ExtractExponentMantisa(binA, out int e1, out float m1, out int s1);
            ExtractExponentMantisa(binB, out int e2, out float m2, out int s2);

            // Align exponents
            if (e1 > e2)
            {
                m2 /= (float)Math.Pow(2, e1 - e2);
                e2 = e1;
            }
            else if (e2 > e1)
            {
                m1 /= (float)Math.Pow(2, e2 - e1);
                e1 = e2;
            }

            // Add mantissas according to signs
            float resultMantissa = s1 * m1 + s2 * m2;
            int resultSign = resultMantissa >= 0 ? 1 : -1;
            resultMantissa = Math.Abs(resultMantissa);

            // Normalize result
            int resultExponent = e1;
            while (resultMantissa >= 2) { resultMantissa /= 2; resultExponent++; }
            while (resultMantissa < 1 && resultMantissa != 0) { resultMantissa *= 2; resultExponent--; }

            // Compute final float value
            return resultSign * resultMantissa * (float)Math.Pow(2, resultExponent);
        }

        /// <summary>
        /// Main program that takes two float numbers as input, converts them to binary,
        /// performs addition using binary operations, and displays the result.
        /// </summary>
        public static void Main()
        {
            FloatAddition obj = new FloatAddition(); 

            Console.Write("Enter float number 1: ");
            float number1 = float.Parse(Console.ReadLine());
            string binary1 = obj.FloatToBinary(number1);
            obj.ExtractExponentMantisa(binary1, out int exponent1, out float mantissa1, out int sign1);
            Console.WriteLine($"1st Binary value: {binary1}  Exponent: {exponent1}  Mantissa: {mantissa1}  Sign: {sign1}");

            Console.Write("Enter float number 2: ");
            float number2 = float.Parse(Console.ReadLine());
            string binary2 = obj.FloatToBinary(number2);
            obj.ExtractExponentMantisa(binary2, out int exponent2, out float mantissa2, out int sign2);
            Console.WriteLine($"2nd Binary value: {binary2}  Exponent: {exponent2}  Mantissa: {mantissa2}  Sign: {sign2}");

            
            float result = obj.Add(number1, number2);

            Console.WriteLine($"\nResult of addition: {result}");
            Console.WriteLine($"\nThat resultant binary value is: {obj.FloatToBinary(result)}");
        }
    }
}
*/




































/*
 *using System;
namespace AdditionOfTwoFloats
{
    /// <summary>
    /// Provides functionality to convert float numbers to binary (IEEE 754)
    /// and perform addition using binary representation.
    /// </summary>
    public class FloatAddition
    {
        /// <summary>
        /// Converts a float value to its 32-bit IEEE 754 binary representation.
        /// </summary>
        /// <param name="value">The float value to convert.</param>
        /// <returns>32-bit binary string representing the float.</returns>
        public string FloatToBinary(float value)
        {
                                                        // Determine the sign (0 = positive, 1 = negative)
            int signBit = value < 0 ? 1 : 0;            // determining the sign 0=+ve,1=-ve
            float absoluteValue = Math.Abs(value);

                                                             // Handle special case for zero
            if (absoluteValue == 0)
            {                                               // 
                return new string('0', 32);             // 32-bit zero
            }

            int exponent = 0;                           // Normalize the float to get exponent and fractional part

            while (absoluteValue >= 2.0f)               // Bring the number into range [1.0, 2.0)
            {
                absoluteValue /= 2.0f;
                exponent++;
            }

            while (absoluteValue < 1.0f)
            {
                absoluteValue *= 2.0f;
                exponent--;
            }

            int biasedExponent = exponent + 127;        // Apply IEEE 754 bias for single-precision (127)

            absoluteValue =absoluteValue- 1.0f;         // 1.4375 → mantissa = 0.4375..Build mantissa (fractional part after removing leading 1)

            string mantissaBits = "";
            for (int index = 0; index < 23; index++)
            {
                absoluteValue *= 2;
                if (absoluteValue >= 1.0f)
                {
                    mantissaBits += "1";
                    absoluteValue -= 1.0f;
                }
                else
                {
                    mantissaBits += "0";
                }
            }

                                                                                                 // Convert exponent to binary string (8 bits)
            string exponentBits = Convert.ToString(biasedExponent, 2).PadLeft(8, '0');

                                                                                                        // Combine everything into a 32-bit IEEE 754 string
            return signBit.ToString() + exponentBits + mantissaBits;
        }

        /// <summary>
        /// Extracts the exponent, mantissa, and sign from a 32-bit IEEE 754 binary string.
        /// </summary>
        /// <param name="binary">The 32-bit binary string.</param>
        /// <param name="exponent">Output exponent after removing bias.</param>
        /// <param name="mantissa">Output mantissa (with implicit leading 1).</param>
        /// <param name="sign">Output sign (1 for positive, -1 for negative).</param>
        public void ExtractExponentMantisa(string binary, out int exponent, out float mantissa, out int sign)
        {
            sign = binary[0] == '1' ? -1 : 1;

            string exponentBits = binary.Substring(1, 8);
            exponent = Convert.ToInt32(exponentBits, 2) - 127;              // suppose 129-127=2 actual exponent

            string mantissaBits = binary.Substring(9, 23);
            mantissa = 1; // implicit 1         //value=(−1)sign×1.fraction×2exponent    1.4375

            //the leading 1.before the fractional bits.        //This is called the implicit leading 1 (or hidden bit).     
            for (int index = 0; index < mantissaBits.Length; index++)
            {
                if (mantissaBits[index] == '1')
                {
                    mantissa = mantissa + (float)Math.Pow(2, -(index + 1));         //1+0.4375==1.4375
                }
            }
        }

        /// <summary>
        /// Main program that takes two float numbers as input, converts them to binary,
        /// performs addition using binary operations, and displays the result.
        /// </summary>
        public static void Main()
        {
            FloatAddition obj = new FloatAddition(); // create instance to call instance methods

            Console.Write("Enter float number 1: ");
            float number1 = float.Parse(Console.ReadLine());
            string binary1 = obj.FloatToBinary(number1);
            obj.ExtractExponentMantisa(binary1, out int exponent1, out float mantissa1, out int sign1);
            Console.WriteLine($"1st Binary value: {binary1}  Exponent: {exponent1}  Mantissa: {mantissa1}  Sign: {sign1}");

            Console.Write("Enter float number 2: ");
            float number2 = float.Parse(Console.ReadLine());
            string binary2 = obj.FloatToBinary(number2);
            obj.ExtractExponentMantisa(binary2, out int exponent2, out float mantissa2, out int sign2);
            Console.WriteLine($"2nd Binary value: {binary2}  Exponent: {exponent2}  Mantissa: {mantissa2}  Sign: {sign2}");

            // Make exponents equal
            if (exponent1 > exponent2)
            {
                mantissa2 =mantissa2/ (float)Math.Pow(2, exponent1 - exponent2);
                exponent2 = exponent1;
            }
            else if (exponent2 > exponent1)
            {
                mantissa1 =mantissa1/ (float)Math.Pow(2, exponent2 - exponent1);
                exponent1 = exponent2;
            }

            // Add mantissas
            float resultMantissa = sign1 * mantissa1 + sign2 * mantissa2;
            int resultSign = resultMantissa >= 0 ? 1 : -1;
            resultMantissa = Math.Abs(resultMantissa);

            // Normalization
            int resultExponent = exponent1;
            while (resultMantissa >= 2)
            {
                resultMantissa /= 2;
                resultExponent++;
            }
            while (resultMantissa < 1 && resultMantissa != 0)
            {
                resultMantissa *= 2;
                resultExponent--;
            }

            float result = resultSign * resultMantissa * (float)Math.Pow(2, resultExponent); // final result
            Console.WriteLine($"\nResult of addition: {result}");
            Console.WriteLine($"\nThat resultant binary value is: {obj.FloatToBinary(result)}");
        }
    }
}








*/


























/*
 * using System;
namespace AdditionOfTwoFloats
{
   public class FloatAddition
    {



        public string FloatToBinary(float value)
        {
            //Determine the sign (0 = positive, 1 = negative)
            int signBit = value < 0 ? 1 : 0;            // determining the sign 0=+ve,1=-ve
            float absoluteValue = Math.Abs(value);

            //  Handle special case for zero
            if (absoluteValue == 0)
            {

                return new string('0', 32);                 // 32-bit zero
            }

            int exponent = 0;                         //  Normalize the float to get exponent and fractional part


            while (absoluteValue >= 2.0f)                    // Bring the number into range [1.0, 2.0)
            {
                absoluteValue /= 2.0f;
                exponent++;
            }

            while (absoluteValue < 1.0f)
            {
                absoluteValue *= 2.0f;
                exponent--;
            }


            int biasedExponent = exponent + 127;            // // Apply IEEE 754 bias for single-precision (127)


            absoluteValue -= 1.0f;              //   Build mantissa (fractional part after removing leading 1)
                                                // Remove the implicit leading 1

            string mantissaBits = "";
            for (int index = 0; index < 23; index++)
            {
                absoluteValue *= 2;

                if (absoluteValue >= 1.0f)
                {
                    mantissaBits += "1";
                    absoluteValue -= 1.0f;
                }
                else
                {
                    mantissaBits += "0";
                }
            }

            //   Convert exponent to binary string (8 bits)
            string exponentBits = Convert.ToString(biasedExponent, 2).PadLeft(8, '0');

            // Combine everything into a 32-bit IEEE 754 string
            string finalBinaryString = signBit.ToString() + exponentBits + mantissaBits;

            return finalBinaryString;
        }


        // Extract exponent, mantissa, and sign
        public void ExtractExponentMantisa(string binary, out int exponent, out float mantissa, out int sign)
        {
            sign = binary[0] == '1' ? -1 : 1;

            string exponentBits = binary.Substring(1, 8);
            exponent = Convert.ToInt32(exponentBits, 2) - 127;

            string mantissaBits = binary.Substring(9, 23);
            mantissa = 1; // implicit 1   
            for (int index = 0; index < mantissaBits.Length; index++)
                if (mantissaBits[index] == '1')
                    mantissa += (float)Math.Pow(2, -(index + 1));
        }



        public static void Main()
        {

            Console.Write("Enter float number 1: ");
            float x = float.Parse(Console.ReadLine());
            string binary1 = FloatToBinary(x);
            ExtractExponentMantisa(binary1, out int exponent1, out float mantissa1, out int sign1);
            Console.WriteLine($"1st Binary value: {binary1}  Exponent: {exponent1}  Mantissa: {mantissa1}  Sign: {sign1}");
         
            
            Console.Write("Enter float number 2: ");
            float y = float.Parse(Console.ReadLine());
            string binary2 = FloatToBinary(y);
            ExtractExponentMantisa(binary2, out int exponent2, out float mantissa2, out int sign2);
            Console.WriteLine($"2nd Binary value: {binary2}  Exponent: {exponent2}  Mantissa: {mantissa2}  Sign: {sign2}");


            if (exponent1 > exponent2)      // exponents should be equal
            {
                int diff = exponent1 - exponent2;
                mantissa2 /= (float)Math.Pow(2, diff);
                exponent2 = exponent1;
            }
            else if (exponent2 > exponent1)
            {
                int diff = exponent2 - exponent1;
                mantissa1 /= (float)Math.Pow(2, diff);
                exponent1 = exponent2;
            }
            float resultMantissa = sign1 * mantissa1 + sign2 * mantissa2;       // finding resultmantissa like adding 2 manitssas

            int resultSign = resultMantissa >= 0 ? 1 : -1;              // finding sign of resultmantissa
            resultMantissa = Math.Abs(resultMantissa);

            int resultExponent = exponent1;                             // normalize resultmantissa because >=2 and <1
            while (resultMantissa >= 2)                                 // mantissa range [1,2)
            {
                resultMantissa /= 2;
                resultExponent++;
            }
            while (resultMantissa < 1 && resultMantissa != 0)
            {
                resultMantissa *= 2;
                resultExponent--;
            }

            float result = resultSign * resultMantissa * (float)Math.Pow(2, resultExponent);            // findingfinal result

            Console.WriteLine($"\nResult of addition: {result}");

            Console.WriteLine($"\n THat resultant binary value is: {FloatToBinary(result)}");



        }

      /*  static string FloatToBinary(float number)
        {

              byte[] bytes = BitConverter.GetBytes(number);
                  Array.Reverse(bytes); // MSB first

                  string binary = "";
                  foreach (byte b in bytes)
                      binary += Convert.ToString(b, 2).PadLeft(8, '0');
                  return binary;
        } 
        

        

       
    }
}
*/
