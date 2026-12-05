namespace OpenQiraa.Application.Vocabulary.Lemmas.Queries;

public sealed record LemmaDetailsDto(
    Guid Id,
    string ArabicText,
    string Definition,
    string RootLetters
);
