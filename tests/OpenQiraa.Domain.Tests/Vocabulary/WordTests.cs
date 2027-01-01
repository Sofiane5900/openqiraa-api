using OpenQiraa.Domain.Common;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Domain.Tests.Vocabulary;

public class WordTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\n")] // whitespace only
    public void Constructor_WithNullOrWhiteSpaceArabicText_ThrowsDomainException(string? arabicText)
    {
        Action act = () => new Word(arabicText!, Guid.NewGuid());

        Should.Throw<DomainException>(act);
    }

    [Theory]
    [InlineData(" كتاب ", "كتاب")] // kitab, spaces both sides
    [InlineData("يكتب   ", "يكتب")] // yaktub, trailing spaces
    [InlineData("\tيَكْتُبُ\n", "يَكْتُبُ")] // yaktubu with harakat, tab + newline
    public void Constructor_WithSurroundingSpace_StoresTrimmedArabicText(
        string input,
        string expected
    )
    {
        Word word = new Word(input, Guid.NewGuid());

        word.ArabicText.ShouldBe(expected);
    }

    [Theory]
    [InlineData("book")] // latin
    [InlineData("كتاب2")] // kitab + digit
    [InlineData("كـتاب")] // tatweel inside
    [InlineData("كتاب?")] // punctuation
    [InlineData("كت اب")] // space in the middle
    public void Constructor_WithNonArabicLettersOrHarakats_ThrowsDomainException(string? arabicText)
    {
        Action act = () => new Word(arabicText!, Guid.NewGuid());

        Should.Throw<DomainException>(act);
    }

    [Fact]
    public void Constructor_WithoutLemmaId_ThrowsDomainException()
    {
        Action act = () => new Word("كتاب", Guid.Empty);

        DomainException exception = Should.Throw<DomainException>(act);

        exception.Message.ShouldBe("A lemma id is required.");
    }

    [Theory]
    [InlineData("كتاب")] // kitab, without harakat
    [InlineData("يَكْتُبُ")] // yaktubu, with harakat
    public void Constructor_WithValidParameters_CreatesWord(string arabicText)
    {
        Guid lemmaId = Guid.NewGuid();

        Word word = new(arabicText, lemmaId);

        word.ArabicText.ShouldBe(arabicText);
        word.LemmaId.ShouldBe(lemmaId);
    }
}
