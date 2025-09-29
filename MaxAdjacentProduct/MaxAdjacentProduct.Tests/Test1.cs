using Microsoft.VisualStudio.TestTools.UnitTesting;
using MaxAdjacentProduct;
using System;
namespace MaxAdjacentProduct.Tests
{
    [TestClass]
    public class MaximumAdjacentTests
    {
        [TestMethod]    //Correct Output Case
        public void MaxProduct_ValidInput_CorrectResult()
        {
            MaximumAdjacent obj = new MaximumAdjacent();
            int result = obj.FindMaxProduct("123457889");
            Assert.AreEqual(4032, result);

        }

        [TestMethod]            //BoundaryCases  :string with exactly 4 digits
        public void MaxProduct_ExactlyFourDigits()
        {
            MaximumAdjacent obj = new MaximumAdjacent();
            int result = obj.FindMaxProduct("1234");
            Assert.AreEqual(24, result);
        }

        [TestMethod]            //Edge Case: all are zeroes

        public void MaxProduct_AllZeroes()
        {
            MaximumAdjacent obj = new MaximumAdjacent();
            int result = obj.FindMaxProduct("00000");
            Assert.AreEqual(0, result);
        }

        [TestMethod]        // Edge Case: zeroes and nonZeroes

        public void MaxProduct_ZeroesAndNonZeroes()
        {
            MaximumAdjacent obj = new MaximumAdjacent();
            int result = obj.FindMaxProduct("12003456");
            Assert.AreEqual(360, result);   // 3*4*5*6
        }

        [TestMethod]            // Negative Case: if Input has non digits
        [ExpectedException(typeof(ArgumentException))]

        public void MaxProduct_InputWithCharacters()
        {
            MaximumAdjacent obj = new MaximumAdjacent();
            obj.FindMaxProduct("786juytu6#o0");
        }



        [TestMethod]        // Negative Case: input less than 4
        [ExpectedException(typeof(ArgumentException))]
        public void MaxProduct_InputLessThanFour_ThrowsException()
        {
            MaximumAdjacent obj = new MaximumAdjacent();
            obj.FindMaxProduct("523");
        }

        [TestMethod]            // Negative Case: if Input Empty
        [ExpectedException(typeof(ArgumentException))]

        public void MaxProduct_EmptyString_ThrowsException()
        {
            MaximumAdjacent obj = new MaximumAdjacent();
            obj.FindMaxProduct("");

        }

        [TestMethod]            // Negative Case: if input has spaces
        [ExpectedException(typeof(ArgumentException))]
        public void MaxProduct_InputHasSpaces_ThrowsException()
        {
            MaximumAdjacent obj = new MaximumAdjacent();
            obj.FindMaxProduct("23 45 78 899 ");
        }
    }
}


