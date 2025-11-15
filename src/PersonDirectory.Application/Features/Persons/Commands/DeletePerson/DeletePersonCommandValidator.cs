using FluentValidation;

namespace PersonDirectory.Application.Features.Persons.Commands.DeletePerson;

public sealed class DeletePersonCommandValidator : AbstractValidator<DeletePersonCommand>
{
    public DeletePersonCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}