using Microsoft.VisualStudio.TestTools.UnitTesting;
using IndexCountOfASubString;
using System;
namespace IndexCountOfASubString
{
    [TestClass]
    public class CheckSubStringOrNotTest
    {
        [DataTestMethod]
        [DataRow("abcdabcabd", "ab", 3)]      // positive method having multiple occurances
        [DataRow("abracadabqaa", "cada", 1)]  // positive test 
        [DataRow("abcdef", "za", 0)]          // Positive test:No occurance
        [DataRow("hello", "hello", 1)]
        [DataRow("aaaa", "aa", 3)]            //Positive test: Overlapping occurances
        [DataRow("hello", "Hello", 0)]        // Case sensitivity
        [DataRow("$$##$$##@@^", "$$", 2)]     //Special Characters

        public void checkSubstringIndexPositionsTests(string input1,string input2,int expectedCount)
        {
            //Arrange
            CheckSubStringOrNot obj= new CheckSubStringOrNot();
            int count = 0;

            //Act
            int actualCount = obj.checkSubstringIndexPositions(input1, input2, count);     // we will get the actual output from program class file

            // Assert
            Assert.AreEqual(expectedCount, actualCount);


        }


        // Test case exception cases
        [DataTestMethod]
        [DataRow(null,"abc")]       //if Input1 is null
        [DataRow("iueyiry",null)]   //if Input2 is null
        [DataRow("abcderfgru","")]     // if Input2 is empty string

        public void checkSubstring_ExceptionCases(string input1,string input2)
        {

            CheckSubStringOrNot obj = new CheckSubStringOrNot();

            //Act and Assert
            Assert.ThrowsException<ArgumentException>(() => { obj.checkSubstringIndexPositions(input1, input2, 0); });


        }

        [TestMethod]
        public void BothStringsEmptyException()
        {
            CheckSubStringOrNot obj = new CheckSubStringOrNot();

            Assert.ThrowsException<ArgumentException>(() =>
            {
                obj.checkSubstringIndexPositions("", "", 0);
            });
        }
    }
    
}
