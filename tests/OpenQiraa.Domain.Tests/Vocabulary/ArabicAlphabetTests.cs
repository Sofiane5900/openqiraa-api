using OpenQiraa.Domain.Vocabulary;

namespace OpenQiraa.Domain.Tests.Vocabulary;

public class ArabicAlphabetTests
{
    [Theory]
    [InlineData('ء')] // hamza, first letter
    [InlineData('ك')] // kaf, middle of range
    [InlineData('ي')] // ya, last letter
    public void IsLetter_WithLetter_ReturnsTrue(char c)
    {
        ArabicAlphabet.IsLetter(c).ShouldBeTrue();
    }

    [Theory]
    [InlineData('ؠ')] // just before hamza
    [InlineData('ً')] // just after ya (fathatan, first haraka)
    [InlineData('َ')] // fatha
    [InlineData('ـ')] // tatweel, in range but excluded
    [InlineData('a')] // latin
    public void IsLetter_WithNonLetter_ReturnsFalse(char c)
    {
        ArabicAlphabet.IsLetter(c).ShouldBeFalse();
    }

    [Theory]
    [InlineData('ً')] // tanwin fatha
    [InlineData('َ')] // fatha
    [InlineData('ّ')] // chadda
    [InlineData('ْ')] // soukoun
    public void IsHaraka_WithHaraka_ReturnsTrue(char c)
    {
        ArabicAlphabet.IsHaraka(c).ShouldBeTrue();
    }

    [Theory]
    [InlineData('ي')] // ي ,ya
    [InlineData('ٓ')] // soukoun
    [InlineData('a')]
    public void IsHaraka_WithNonHaraka_ReturnsFalse(char c)
    {
        ArabicAlphabet.IsHaraka(c).ShouldBeFalse();
    }

    [Theory]
    [InlineData('ك')] // ك, letter
    [InlineData('ء')] // ء, first letter
    [InlineData('َ')] // fatha, haraka
    [InlineData('ْ')] // soukoun, last haraka
    public void IsLetterOrHaraka_WithLetterOrHaraka_ReturnsTrue(char c)
    {
        ArabicAlphabet.IsLetterOrHaraka(c).ShouldBeTrue();
    }

    [Theory]
    [InlineData('a')] // latin
    [InlineData('1')] // number
    [InlineData('ـ')] // tatweel
    [InlineData(' ')] // space
    public void IsLetterOrHaraka_WithOtherCharacter_ReturnsFalse(char c)
    {
        ArabicAlphabet.IsLetterOrHaraka(c).ShouldBeFalse();
    }
}
