using OpenQiraa.Domain.Common;
using OpenQiraa.Domain.Vocabulary;

namespace OpenQiraa.Domain.Entities;

public sealed class Lemma : BaseEntity
{
    public string ArabicText { get; private set; }
    public string Definition { get; private set; }
    public Guid? RootId { get; private set; }

    public Root? Root { get; private set; }

    private Lemma() { }

    public Lemma(string arabicText, string definition, Guid? rootId)
    {
        if (string.IsNullOrWhiteSpace(arabicText))
        {
            throw new DomainException("A text is required.");
        }
        var arabicTextTrimmed = arabicText.Trim();

        if (!arabicTextTrimmed.All(ArabicAlphabet.IsLetterOrHaraka))
        {
            throw new DomainException(
                "A Lemma" + " should consist of Arabic letters or harakats only."
            );
        }
        if (rootId == Guid.Empty)
        {
            throw new DomainException("RootId cannot be empty.");
        }

        ArabicText = arabicTextTrimmed;

        ChangeDefinition(definition);
        RootId = rootId;
    }

    public void ChangeDefinition(string definition)
    {
        if (string.IsNullOrWhiteSpace(definition))
        {
            throw new DomainException("A definition is required.");
        }
        var definitionTrimmed = definition.Trim();

        Definition = definitionTrimmed;
    }
}
