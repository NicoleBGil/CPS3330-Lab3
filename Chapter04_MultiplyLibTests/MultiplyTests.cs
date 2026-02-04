using Xunit;
using Chapter04_MultiplyLib;

namespace Chapter04_MultiplyLibTests
{
    public class MultiplyTests
    {
        [Fact]
        public void TestMultiplyTwoNumbers()
        {
            // arrange
            var m = new Multiply();

            // act
            double result = m.Mult(2, 3);

            // assert
            Assert.Equal(6, result);
        }

        [Fact]
        public void TestMultiplyThreeNumbers()
        {
            // arrange
            var m = new Multiply();

            // act
            double result = m.Mult(2, 3, 4);

            // assert
            Assert.Equal(24, result);
        }
    }
}
