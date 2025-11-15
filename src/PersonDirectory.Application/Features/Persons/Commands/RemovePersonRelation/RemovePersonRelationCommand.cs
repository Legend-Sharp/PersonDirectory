using MediatR;
using PersonDirectory.Application.DTOs;

namespace PersonDirectory.Application.Features.Persons.Commands;

public sealed record RemovePersonRelationCommand(int Id, AddRelationDto Dto) : IRequest;