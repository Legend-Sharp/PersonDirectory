using MediatR;
using PersonDirectory.Application.Services;

namespace PersonDirectory.Application.Features.Persons.Commands.UpdatePerson;

public sealed class UpdatePersonCommandHandler(IPersonService service) : IRequestHandler<UpdatePersonCommand>
{
    public async Task Handle(UpdatePersonCommand request, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(request.Id, request.Dto, cancellationToken);
    }
}