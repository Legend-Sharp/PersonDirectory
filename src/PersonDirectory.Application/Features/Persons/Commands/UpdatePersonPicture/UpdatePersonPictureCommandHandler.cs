using MediatR;
using PersonDirectory.Application.Services;

namespace PersonDirectory.Application.Features.Persons.Commands.UpdatePersonPicture;

public sealed class UpdatePersonPictureCommandHandler(IPersonService service) : IRequestHandler<UpdatePersonPictureCommand>
{
    public async Task Handle(UpdatePersonPictureCommand request, CancellationToken cancellationToken)
    {
        await service.UpdatePictureAsync(request.Id, request.RelativePath, cancellationToken);
    }
}