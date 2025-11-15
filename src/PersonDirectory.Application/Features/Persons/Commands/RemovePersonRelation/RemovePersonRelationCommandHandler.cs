using MediatR;
using PersonDirectory.Application.Services;

namespace PersonDirectory.Application.Features.Persons.Commands;

public sealed class RemovePersonRelationCommandHandler(IPersonService service) : IRequestHandler<RemovePersonRelationCommand>
{
    public async Task Handle(RemovePersonRelationCommand request, CancellationToken cancellationToken)
    {
        await service.RemoveRelationAsync(request.Id, request.Dto, cancellationToken);
    }
}