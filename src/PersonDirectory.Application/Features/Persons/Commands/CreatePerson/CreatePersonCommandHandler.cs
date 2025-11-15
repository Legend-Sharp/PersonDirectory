using MediatR;
using PersonDirectory.Application.Services;

namespace PersonDirectory.Application.Features.Persons.Commands.CreatePerson;

public sealed class CreatePersonCommandHandler(IPersonService service) : IRequestHandler<CreatePersonCommand, int>
{
    public Task<int> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
        => service.CreateAsync(request.Dto, cancellationToken);
}