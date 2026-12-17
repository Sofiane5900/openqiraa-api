using OpenQiraa.Domain.Common;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Domain.Tests.Vocabulary;

public class RootTests
{
    [Theory]
    [InlineData("كتب ", "كتب")]
    [InlineData(" زلزل ", "زلزل")]
    [InlineData("كتب    ", "كتب")]
    public void Constructor_WithSurroundingSpace_StoresTrimmedLetters(
        string? input,
        string? expected
    )
    {
        Root root = new Root(input);

        root.ArabicLetters.ShouldBe(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    [InlineData("")]
    public void Constructor_WithNullOrEmptyString_ThrowsDomainException(string? letters)
    {
        Action act = () => new Root(letters);

        Should.Throw<DomainException>(act);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("كت1")]
    [InlineData("Arbre")]
    public void Constructor_WithNonArabicLetters_ThrowsDomainException(string letters)
    {
        Action act = () => new Root(letters);

        Should.Throw<DomainException>(act);
    }

    [Theory]
    [InlineData("ت")]
    [InlineData("كت")]
    [InlineData("غضنفرغ")]
    public void Constructor_WithInvalidLength_ThrowsDomainException(string letters)
    {
        Action act = () => new Root(letters);

        Should.Throw<DomainException>(act);
    }

    [Theory]
    [InlineData("كتب")]
    [InlineData("زلزل")]
    [InlineData("سفرجل")]
    public void Constructor_WithValidLetters_CreatesRoot(string letters)
    {
        Root root = new(letters);

        root.ArabicLetters.ShouldBe(letters);
    }
}
