using MediatR;
using PersonDirectory.Application.DTOs;

namespace PersonDirectory.Application.Features.Persons.Commands.UpdatePerson;

public sealed record UpdatePersonCommand(int Id, PersonUpdateDto Dto) : IRequest;