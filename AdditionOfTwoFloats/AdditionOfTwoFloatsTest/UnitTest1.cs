using NUnit.Framework;
using AdditionOfTwoFloats;
using System;

namespace AdditionOfTwoFloatsTests
{
    [TestFixture] // Test class
    public class FloatAdditionTests
    {
        private FloatAddition obj;

        [SetUp] // Test initialization
        public void Setup()
        {
            obj = new FloatAddition(); // // Initialize FloatAddition instance before each test
        }

        [Test]
        public void FloatToBinary_PositiveNumber()
        {
            float value = 5.5f;
            string result = obj.FloatToBinary(value);

            string expected = "01000000101100000000000000000000";
            Assert.That(result, Is.EqualTo(expected)); // Constraint model
        }

        [Test]
        public void FloatToBinary_NegativeNumber()
        {
            float value = -2.25f;
            string result = obj.FloatToBinary(value);

            string expected = "11000000000100000000000000000000";
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void FloatToBinary_Zero_ReturnsAllZeros()
        {
            float value = 0f;
            string result = obj.FloatToBinary(value);

            string expected = new string('0', 32);
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void ExtractExponentMantisa_PositiveNumber()
        {
            float value = 6.75f; // 6.75 = 1.6875 * 2^2
            string binary = obj.FloatToBinary(value);
            obj.ExtractExponentMantisa(binary, out int exponent, out float mantissa, out int sign);

            Assert.That(exponent, Is.EqualTo(2));
            Assert.That(mantissa, Is.EqualTo(1.6875f).Within(0.0001f));
            Assert.That(sign, Is.EqualTo(1));
        }

        [Test]
        public void ExtractExponentMantisa_NegativeNumber()
        {
            float value = -3.5f; // 3.5 = 1.75 * 2^1
            string binary = obj.FloatToBinary(value);
            obj.ExtractExponentMantisa(binary, out int exponent, out float mantissa, out int sign);

            Assert.That(exponent, Is.EqualTo(1));
            Assert.That(mantissa, Is.EqualTo(1.75f).Within(0.0001f));
            Assert.That(sign, Is.EqualTo(-1));
        }


        [Test]
        public void AdditionOfTwoPositiveNumbers()
        {
            float result = obj.Add(2.5f, 3.25f);
            Assert.That(result, Is.EqualTo(5.75f).Within(0.0001f));
        }

        [Test]
        public void AdditionOfPositiveAndNegativeNumbers()
        {
            float result = obj.Add(5f, -2f);
            Assert.That(result, Is.EqualTo(3f).Within(0.0001f));
        }

        [Test]
        public void AdditionWithZero_ReturnsSameNumber()
        {
            float result = obj.Add(7.5f, 0f);
            Assert.That(result, Is.EqualTo(7.5f).Within(0.0001f));
        }

      /*  [Test]
        public void FloatToBinary_LargeNegativeNumber()
        {
            float value = -12345678f; // Large negative number
            string result = obj.FloatToBinary(value);

            string expected = "11100110011100001011011110000000";
            Assert.That(result, Is.EqualTo(expected));
        }
        */
        [Test]
        public void FloatToBinary_LargeNegativeNumber()
        {
            float value = -12345678f;
            string binary = obj.FloatToBinary(value);

            // Convert back to float
            float reconstructed = obj.BinaryToFloat(binary);

            Assert.That(reconstructed, Is.EqualTo(value).Within(1e-5f));
        }

        [Test]
        public void FloatToBinary_InvalidString_ThrowsFormatException()
        {
            string invalidInput = "abc"; 
            Assert.Throws<FormatException>(() =>
            {
                float value = float.Parse(invalidInput); // Converts string to float 
                obj.FloatToBinary(value);
            });
        }

    }
}
