using OpenQiraa.Domain.Common;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Domain.Tests.Vocabulary;

public class LemmaTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithNullOrEmptyArabicText_ThrowsDomainException(string? arabicText)
    {
        Action act = () => new Lemma(arabicText!, "to sit", Guid.NewGuid());

        Should.Throw<DomainException>(act);
    }

    [Theory]
    [InlineData(" كتب ", "كتب")] // spaces both sides
    [InlineData("كتب   ", "كتب")] // trailing spaces
    [InlineData("\tكَتَبَ\n", "كَتَبَ")] // tab + newline, with harakat
    public void Constructor_WithSurroundingSpace_StoresTrimmedArabicText(
        string? input,
        string? expected
    )
    {
        Lemma newLemma = new Lemma(input!, "to eat", Guid.NewGuid());

        newLemma.ArabicText.ShouldBe(expected);
    }

    [Theory]
    [InlineData("hello")] // latin
    [InlineData("كَتَبَ1")] // kataba + digit
    [InlineData("كـتب")] // tatweel inside
    [InlineData("كتب!")] // punctuation
    public void Constructor_WithNonArabicLettersOrHarakats_ThrowsDomainException(string? arabicText)
    {
        Action act = () => new Lemma(arabicText!, "to sit", Guid.NewGuid());

        Should.Throw<DomainException>(act);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithoutDefinition_ThrowsDomainException(string? definition)
    {
        Action act = () => new Lemma("كتب", definition!, Guid.NewGuid());

        Should.Throw<DomainException>(act);
    }

    [Theory]
    [InlineData(" to write ", "to write")] // spaces both sides
    [InlineData("knowledge   ", "knowledge")] // trailing spaces
    [InlineData("\tto write\n", "to write")] // tab + newline
    public void Constructor_WithSurroundingSpace_StoresTrimmedDefinition(
        string? input,
        string? expected
    )
    {
        Lemma newLemma = new Lemma("عِلْم", input!, Guid.NewGuid());

        newLemma.Definition.ShouldBe(expected);
    }

    [Fact]
    public void Constructor_WithoutRootId_ThrowsDomainException()
    {
        Action act = () => new Lemma("كتب", "to write", Guid.Empty);

        Should.Throw<DomainException>(act);
    }

    [Theory]
    [InlineData("كَتَبَ", "to write")] // kataba, fatha
    [InlineData("عِلْم", "knowledge")] // ilm, kasra + sukun
    [InlineData("مُحَمَّد", "praised")] // muhammad, damma + shadda
    [InlineData("كتب", "to write")] // without harakat
    public void Constructor_WithValidParameters_CreatesLemma(string arabicText, string definition)
    {
        Guid rootId = Guid.NewGuid();
        Lemma newLemma = new Lemma(arabicText, definition, rootId);

        newLemma.ArabicText.ShouldBe(arabicText);
        newLemma.Definition.ShouldBe(definition);
        newLemma.RootId.ShouldBe(rootId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\n")] // whitespace only
    public void ChangeDefinition_WithNullOrWhitespace_ThrowsDomainException(string? definition)
    {
        Lemma lemma = new("كتب", "to write", Guid.NewGuid());

        DomainException exception = Should.Throw<DomainException>(
            () => lemma.ChangeDefinition(definition!)
        );

        exception.Message.ShouldBe("A definition is required.");
    }

    [Fact]
    public void ChangeDefinition_WithInvalidDefinition_LeavesDefinitionUnchanged()
    {
        Lemma lemma = new("كتب", "to write", Guid.NewGuid());

        Should.Throw<DomainException>(() => lemma.ChangeDefinition(" "));

        lemma.Definition.ShouldBe("to write");
    }

    [Theory]
    [InlineData(" to compose ", "to compose")] // spaces both sides
    [InlineData("to compose   ", "to compose")] // trailing spaces
    [InlineData("\tto compose\n", "to compose")] // tab + newline
    public void ChangeDefinition_WithSurroundingSpace_StoresTrimmedDefinition(
        string input,
        string expected
    )
    {
        Lemma lemma = new("كتب", "to write", Guid.NewGuid());

        lemma.ChangeDefinition(input);

        lemma.Definition.ShouldBe(expected);
    }

    [Fact]
    public void ChangeDefinition_WithValidDefinition_UpdatesDefinition()
    {
        Lemma lemma = new("كتب", "to write", Guid.NewGuid());

        lemma.ChangeDefinition("to compose, to write a book");

        lemma.Definition.ShouldBe("to compose, to write a book");
    }
}
