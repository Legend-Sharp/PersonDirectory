using MediatR;

namespace PersonDirectory.Application.Features.Persons.Commands.DeletePerson;

public sealed record DeletePersonCommand(int Id) : IRequest;