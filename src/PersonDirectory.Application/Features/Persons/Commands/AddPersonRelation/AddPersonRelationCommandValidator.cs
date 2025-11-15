using FluentValidation;

namespace PersonDirectory.Application.Features.Persons.Commands.AddPersonRelation;

public sealed class AddPersonRelationCommandValidator : AbstractValidator<AddPersonRelationCommand>
{
    public AddPersonRelationCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Dto.RelatedPersonId)
            .GreaterThan(0)
            .NotEqual(x => x.Id);
    }
}