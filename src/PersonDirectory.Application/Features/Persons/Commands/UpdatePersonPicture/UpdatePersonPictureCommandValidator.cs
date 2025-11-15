using FluentValidation;

namespace PersonDirectory.Application.Features.Persons.Commands.UpdatePersonPicture;

public class UpdatePersonPictureCommandValidator : AbstractValidator<UpdatePersonPictureCommand>
{
    public UpdatePersonPictureCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.RelativePath)
            .NotEmpty()
            .MaximumLength(260);
    }
}