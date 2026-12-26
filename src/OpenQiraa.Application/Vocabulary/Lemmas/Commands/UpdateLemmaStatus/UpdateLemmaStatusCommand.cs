using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Application.Vocabulary.Lemmas.Commands.UpdateLemmaStatus;

public sealed record UpdateLemmaStatusCommand(Guid LemmaId, LemmaStatus Status);
