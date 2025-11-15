using MediatR;
using PersonDirectory.Application.Services;

namespace PersonDirectory.Application.Features.Persons.Commands.AddPersonRelation;

public sealed class AddPersonRelationCommandHandler(IPersonService service) : IRequestHandler<AddPersonRelationCommand>
{
    public async Task Handle(AddPersonRelationCommand request, CancellationToken cancellationToken)
    {
        await service.AddRelationAsync(request.Id, request.Dto, cancellationToken);
    }
}