using FluentValidation;

namespace PersonDirectory.Application.Features.Persons.Commands.UpdatePerson;

public sealed class UpdatePersonCommandValidator : AbstractValidator<UpdatePersonCommand>
{
    public UpdatePersonCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Dto.FirstName)
            .NotEmpty().MinimumLength(2).MaximumLength(50);

        RuleFor(x => x.Dto.LastName)
            .NotEmpty().MinimumLength(2).MaximumLength(50);

        RuleFor(x => x.Dto.PersonalNumber)
            .NotEmpty().Length(11);

        RuleForEach(x => x.Dto.Phones)
            .ChildRules(phone =>
            {
                phone.RuleFor(x => x.Number)
                    .MinimumLength(4).MaximumLength(50);
            });
    }
}