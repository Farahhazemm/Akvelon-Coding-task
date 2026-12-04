using FizzBuzz;
using Xunit;

public class FizzBuzzDetectorTests
{
    private readonly FizzBuzzDetector _detector = new();

    [Fact]
    public void ThirdWordShouldBeReplacedWithFizz()
    {
        var result = _detector.getOverlappings("One Two Three");

        Assert.Equal("One Two Fizz", result._Result);
        Assert.Equal(1, result._Count);
    }

    [Fact]
    public void FifWordShouldBeReplacedWithBuzz()
    {
        var result = _detector.getOverlappings("One Two Three Four Five");

        Assert.Equal("One Two Fizz Four Buzz", result._Result);
        Assert.Equal(2, result._Count);
    }

    [Fact]
    public void FifteenthWordShouldBeReplacedWithFizzBuzz()
    {
        var result = _detector.getOverlappings("1 2 3 4 5 6 7 8 9 10 11 12 13 14 15");

        Assert.Equal("1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz",result._Result);

        Assert.Equal(7, result._Count);
    }

    [Fact]
    public void Punctuation_ShouldBePreserved()
    {
        var result = _detector.getOverlappings("One, two! three?");

        Assert.Equal("ONe, two! Fizz?", result._Result);
        Assert.Equal(1, result._Count);
    }
}