using MediatR;
using PersonDirectory.Application.DTOs;

namespace PersonDirectory.Application.Features.Persons.Commands.CreatePerson;

public sealed record CreatePersonCommand(PersonCreateDto Dto) : IRequest<int>;