using FluentValidation;
using PersonDirectory.Application.DTOs;

namespace PersonDirectory.Application.Features.Persons.Commands.CreatePerson;

public sealed class CreatePersonCommandValidator : AbstractValidator<CreatePersonCommand>
{
    public CreatePersonCommandValidator()
    {
        RuleFor(x => x.Dto.FirstName)
            .NotEmpty().MinimumLength(2).MaximumLength(50);

        RuleFor(x => x.Dto.LastName)
            .NotEmpty().MinimumLength(2).MaximumLength(50);

        RuleFor(x => x.Dto.PersonalNumber)
            .NotEmpty()
            .Length(11)
            .Matches(@"^\d+$");

        RuleFor(x => x.Dto.BirthDate)
            .NotEmpty()
            .Must(d => d <= DateTime.Today.AddYears(-18));

        RuleForEach(x => x.Dto.Phones).SetValidator(new PhoneDtoValidator());
    }
}

public sealed class PhoneDtoValidator : AbstractValidator<PhoneDto>
{
    public PhoneDtoValidator()
    {
        RuleFor(x => x.Number)
            .NotEmpty()
            .MinimumLength(4)
            .MaximumLength(50);
    }
}