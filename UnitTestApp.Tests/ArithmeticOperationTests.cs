namespace UnitTestApp.Tests;

public class ArithmeticOperationTests
{
    [Trait("Catagory", "IntegerSum")]
    [Theory]
    [InlineData(1,2, 3)]
    [InlineData(0,0, 0)]
    [InlineData(-1,2, 1)]
    [InlineData(10,2, 12)]
    [InlineData(100,25, 125)]
    public void Add_AddTwoIntegers_ExpectedToReturnSumOfTwoNumbers(int number1, int number2, int expectedResult)
    {
        // Arrange
        ArithmeticOperation arithmeticOperation = new();

        // Act
        var result = arithmeticOperation.Add(number1, number2);

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Trait("Catagory", "DoubleSum")]
    [Theory]
    [InlineData(1.0, 2.0, 3.0)]
    public void Add_AddTwoDoubles_ExpectedToReturnSumOfTwoNumbers(double number1, double number2, double expectedResult)
    {
        // Arrange
        ArithmeticOperation arithmeticOperation = new();

        // Act
        var result = arithmeticOperation.Add(number1, number2);

        // Assert
        Assert.Equal(expectedResult, result);
    }
}
