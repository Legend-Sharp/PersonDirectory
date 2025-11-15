using FluentValidation;

namespace PersonDirectory.Application.Features.Persons.Commands.RemovePersonRelation;

public class RemovePersonRelationCommandValidator : AbstractValidator<RemovePersonRelationCommand>
{
    public RemovePersonRelationCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Dto.RelatedPersonId)
            .GreaterThan(0);

        RuleFor(x => x.Dto.RelatedPersonId)
            .NotEqual(x => x.Id);
    }
}